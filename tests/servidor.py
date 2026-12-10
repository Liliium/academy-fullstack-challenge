"""Arranca una instancia local de la API con una base SQLite de uso exclusivo."""

import json
import os
from pathlib import Path
import shutil
import socket
import subprocess
import tempfile
import time
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen


PROYECTO = Path(__file__).resolve().parents[1] / "backend" / "QuizBuilder.Api"
DLL = PROYECTO / "bin" / "Debug" / "net10.0" / "QuizBuilder.Api.dll"


class ServidorApi:
    def __init__(self, base_datos=None, entorno="Development"):
        self.base_existente = base_datos
        self.entorno = entorno

    def __enter__(self):
        if not DLL.is_file():
            raise RuntimeError("Compila primero backend/QuizBuilder.Api con dotnet build.")
        self.directorio = tempfile.TemporaryDirectory(prefix="prueba-academia-")
        self.base_datos = self.base_existente or Path(self.directorio.name) / "intranet.db"
        with socket.socket() as reserva:
            reserva.bind(("127.0.0.1", 0))
            self.url = f"http://127.0.0.1:{reserva.getsockname()[1]}"
        entorno = dict(os.environ,
                       ASPNETCORE_ENVIRONMENT=self.entorno,
                       DOTNET_ENVIRONMENT=self.entorno,
                       ASPNETCORE_URLS=self.url,
                       ConnectionStrings__DefaultConnection=f"Data Source={self.base_datos}")
        self.registro = tempfile.TemporaryFile()
        dotnet = entorno.get("DOTNET_HOST_PATH") or shutil.which("dotnet") or "dotnet"
        try:
            self.proceso = subprocess.Popen(
                [dotnet, DLL], cwd=PROYECTO, env=entorno,
                stdout=self.registro, stderr=subprocess.STDOUT)
            self.esperar_inicio()
        except BaseException:
            self.__exit__(None, None, None)
            raise
        return self

    def esperar_inicio(self):
        limite = time.monotonic() + 35
        while time.monotonic() < limite and self.proceso.poll() is None:
            try:
                if self.solicitar("GET", "/api/quizzes")[0] == 200:
                    return
            except (URLError, TimeoutError):
                pass
            time.sleep(0.1)
        self.registro.seek(0)
        raise RuntimeError("La API no arrancó.\n" + self.registro.read().decode(errors="replace")[-5000:])

    def solicitar(self, metodo, ruta, usuario=None, datos=None, modulo=None):
        cabeceras = {"Accept": "application/json"}
        cuerpo = None
        if usuario is not None:
            cabeceras["X-User-Id"] = str(usuario)
        if modulo is not None:
            cabeceras["X-Intranet-Module"] = modulo
        if datos is not None:
            cabeceras["Content-Type"] = "application/json"
            cuerpo = json.dumps(datos).encode()
        peticion = Request(self.url + ruta, method=metodo, headers=cabeceras, data=cuerpo)
        try:
            respuesta = urlopen(peticion, timeout=35)
        except HTTPError as error:
            respuesta = error
        with respuesta:
            contenido = respuesta.read()
            if "json" in respuesta.headers.get("Content-Type", "") and contenido:
                return respuesta.status, json.loads(contenido)
            return respuesta.status, contenido.decode(errors="replace")

    def __exit__(self, *_):
        proceso = getattr(self, "proceso", None)
        if proceso and proceso.poll() is None:
            proceso.terminate()
            try:
                proceso.wait(timeout=8)
            except subprocess.TimeoutExpired:
                proceso.kill()
                proceso.wait()
        self.registro.close()
        self.directorio.cleanup()
