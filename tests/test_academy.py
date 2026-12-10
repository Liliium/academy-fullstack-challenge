"""Aceptación del módulo con peticiones HTTP y una base SQLite temporal por caso."""

from concurrent.futures import ThreadPoolExecutor
from contextlib import closing
from datetime import datetime
import sqlite3
from threading import Barrier
import unittest

from servidor import ServidorApi


BASE = "/api/academy/v1"
CURSO = "/courses/1"


def examen(opciones):
    return {"answers": [{"questionId": pregunta, "selectedOptionId": opcion}
                        for pregunta, opcion in zip((3, 4, 5), opciones, strict=True)]}


class Academia(unittest.TestCase):
    def setUp(self):
        self.api = self.enterContext(ServidorApi())

    def pedir(self, metodo, ruta, usuario=4, datos=None):
        return self.api.solicitar(metodo, BASE + ruta, usuario, datos, "academy")

    def completar_curso(self, usuario=4):
        for leccion in (1, 2, 3):
            self.assertEqual(204, self.pedir("PUT", f"{CURSO}/lessons/{leccion}/complete", usuario)[0])

    def test_cabecera_exclusiva_de_academy(self):
        for valor in (None, "otro"):
            self.assertEqual(400, self.api.solicitar("GET", BASE + "/courses", 4, modulo=valor)[0])
        self.assertEqual(200, self.api.solicitar("GET", "/api/quizzes")[0])
        self.assertEqual(401, self.pedir("GET", "/courses", None)[0])
        codigo, catalogo = self.pedir("GET", "/courses")
        self.assertEqual(200, codigo)
        self.assertEqual(0, catalogo[0]["progressPercent"])

    def test_orden_progreso_persistente_y_examen_sin_clave(self):
        self.assertIn(self.pedir("PUT", CURSO + "/lessons/2/complete")[0], (403, 422))
        self.assertIn(self.pedir("POST", CURSO + "/attempts", datos=examen([7, 9, 13]))[0], (403, 422))
        for _ in range(2):
            self.assertEqual(204, self.pedir("PUT", CURSO + "/lessons/1/complete")[0])
        _, detalle = self.pedir("GET", CURSO)
        self.assertEqual(1, detalle["completedLessons"])
        self.assertEqual([False, False, True], [l["locked"] for l in detalle["lessons"]])
        self.completar_curso()
        codigo, preguntas = self.pedir("GET", CURSO + "/exam")
        self.assertEqual(200, codigo)
        self.assertEqual(3, len(preguntas["questions"]))
        for pregunta in preguntas["questions"]:
            for opcion in pregunta["options"]:
                self.assertNotIn("isCorrect", opcion)
        self.assertEqual(422, self.pedir("POST", CURSO + "/attempts", datos={"answers": []})[0])
        self.assertEqual(3, self.pedir("GET", CURSO)[1]["attemptsRemaining"])

    def test_envios_simultaneos_al_tercer_intento_emiten_una_constancia(self):
        self.completar_curso()
        for restantes in (2, 1):
            codigo, resultado = self.pedir("POST", CURSO + "/attempts", datos=examen([6, 10, 12]))
            self.assertIn(codigo, (200, 201))
            self.assertEqual((0, False, restantes), (resultado["score"], resultado["passed"], resultado["attemptsRemaining"]))

        segunda_instancia = self.enterContext(ServidorApi(self.api.base_datos))
        instancias = [self.api, segunda_instancia] * 2
        inicio = Barrier(len(instancias))

        def enviar(instancia):
            inicio.wait(timeout=10)
            return instancia.solicitar("POST", BASE + CURSO + "/attempts", 4, examen([7, 9, 13]), "academy")

        with ThreadPoolExecutor(max_workers=len(instancias)) as clientes:
            respuestas = list(clientes.map(enviar, instancias))
        self.assertEqual(3, sum(codigo == 409 for codigo, _ in respuestas), respuestas)
        aprobado, = [cuerpo for codigo, cuerpo in respuestas if codigo in (200, 201)]
        self.assertEqual((100, True, 0), (aprobado["score"], aprobado["passed"], aprobado["attemptsRemaining"]))
        certificado = aprobado["certificate"]
        self.assertTrue(certificado["folio"])
        self.assertIsNotNone(datetime.fromisoformat(certificado["issuedAt"]).tzinfo)
        cambio = {"prompt": "¿Cómo documentar la recepción?", "options": [
            {"id": 6, "optionText": "Protocolo revisado", "isCorrect": True},
            {"id": 7, "optionText": "Protocolo anterior", "isCorrect": False},
        ]}
        self.assertEqual(200, self.api.solicitar("PUT", "/api/quizzes/2/questions/3", 1, cambio)[0])
        _, detalle = self.pedir("GET", CURSO)
        self.assertEqual((100, certificado), (detalle["lastScore"], detalle["certificate"]))
        with closing(sqlite3.connect(self.api.base_datos)) as db:
            self.assertEqual(3, db.execute("SELECT COUNT(*) FROM CourseAttempts").fetchone()[0])
            self.assertEqual(1, db.execute("SELECT COUNT(*) FROM Certificates").fetchone()[0])
            self.assertEqual(5, db.execute("SELECT COUNT(*) FROM QuizSubmissions").fetchone()[0])

    def test_cumplimiento_filtra_filas_e_indicadores_y_distingue_los_estados(self):
        self.completar_curso(4)
        self.pedir("POST", CURSO + "/attempts", 4, examen([7, 9, 13]))
        self.completar_curso(5)
        for _ in range(3):
            self.pedir("POST", CURSO + "/attempts", 5, examen([6, 10, 12]))
        self.assertEqual(409, self.pedir("POST", CURSO + "/attempts", 5, examen([7, 9, 13]))[0])
        self.assertEqual(403, self.pedir("GET", "/compliance", 4)[0])
        self.assertEqual(403, self.pedir("GET", "/compliance?branchId=2", 2)[0])
        codigo, norte = self.pedir("GET", "/compliance", 2)
        self.assertEqual(200, codigo)
        self.assertEqual((2, 50, 100), (norte["totalEmployees"], norte["completionPercent"], norte["averageScore"]))
        self.assertEqual({4: "Aprobado", 6: "Pendiente"}, {r["userId"]: r["status"] for r in norte["rows"]})
        self.pedir("PUT", CURSO + "/lessons/1/complete", 6)
        _, todo = self.pedir("GET", "/compliance", 1)
        self.assertEqual((3, 50), (todo["totalEmployees"], todo["averageScore"]))
        self.assertEqual({4: "Aprobado", 5: "Reprobado", 6: "En progreso"}, {r["userId"]: r["status"] for r in todo["rows"]})
        _, sur = self.pedir("GET", "/compliance?branchId=2", 1)
        self.assertEqual((1, 0, 0), (sur["totalEmployees"], sur["completionPercent"], sur["averageScore"]))
        self.assertEqual([5], [fila["userId"] for fila in sur["rows"]])
