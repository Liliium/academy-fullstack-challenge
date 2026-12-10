"""Regresiones de contrato de las encuestas y del historial de QuizBuilder."""

from datetime import datetime, timezone
import unittest

from servidor import ServidorApi


class ContratoQuizBuilder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.api = cls.enterClassContext(ServidorApi())

    def test_encuesta_desde_el_catalogo_hasta_el_historial(self):
        codigo, catalogo = self.api.solicitar("GET", "/api/quizzes")
        self.assertEqual(200, codigo)
        encuesta = next(fila for fila in catalogo if fila["quizType"] == "Survey")
        ruta = f"/api/quizzes/{encuesta['id']}"
        codigo, detalle = self.api.solicitar("GET", ruta)
        self.assertEqual(200, codigo)
        respuestas = [{"questionId": pregunta["id"], "selectedOptionId": pregunta["options"][0]["id"]}
                      for pregunta in detalle["questions"]]
        codigo, recibo = self.api.solicitar("POST", ruta + "/submit", 6, {"answers": respuestas})
        self.assertEqual(200, codigo)
        self.assertEqual(encuesta["id"], recibo["quizId"])
        codigo, historial = self.api.solicitar("GET", ruta + "/results", 6)
        self.assertEqual(200, codigo)
        fila = next(fila for fila in historial if fila["submissionId"] == recibo["id"])
        self.assertEqual((6, len(respuestas), 100), (fila["userId"], fila["totalQuestions"], fila["score"]))
        instante = datetime.fromisoformat(fila["submittedAt"])
        self.assertEqual(timezone.utc, instante.tzinfo)
        self.assertEqual(datetime.fromisoformat(recibo["submittedAt"]), instante)

    def test_examen_se_entrega_sin_claves(self):
        codigo, examen = self.api.solicitar("GET", "/api/quizzes/2")
        self.assertEqual(200, codigo)
        for pregunta in examen["questions"]:
            for opcion in pregunta["options"]:
                self.assertNotIn("isCorrect", opcion)

    def test_envio_del_examen_corresponde_a_academy(self):
        respuestas = [{"questionId": p, "selectedOptionId": o} for p, o in [(3, 7), (4, 9), (5, 13)]]
        codigo, _ = self.api.solicitar("POST", "/api/quizzes/2/submit", 4, {"answers": respuestas})
        self.assertEqual(422, codigo)

    def test_rechaza_datos_nulos_en_el_limite_http(self):
        for datos in ({"answers": None}, {"answers": [None]}):
            with self.subTest(datos=datos):
                codigo, _ = self.api.solicitar("POST", "/api/quizzes/1/submit", 4, datos)
                self.assertEqual(400, codigo)

    def test_visibilidad_del_historial_segun_perfil(self):
        for usuario, esperados in ((1, {4, 5}), (2, {4}), (3, {5}), (4, {4}), (6, set())):
            with self.subTest(usuario=usuario):
                codigo, filas = self.api.solicitar("GET", "/api/quizzes/2/results", usuario)
                self.assertEqual(200, codigo)
                self.assertEqual(esperados, {fila["userId"] for fila in filas})
        codigo, filas = self.api.solicitar("GET", "/api/quizzes/2/results?branchId=2", 1)
        self.assertEqual(200, codigo)
        self.assertEqual([5], [fila["userId"] for fila in filas])

    def test_cambiar_la_clave_conserva_las_notas_emitidas(self):
        cambio = {"prompt": "¿Qué acción debe realizarse primero?", "options": [
            {"id": 6, "optionText": "Respuesta correcta revisada", "isCorrect": True},
            {"id": 7, "optionText": "Respuesta reemplazada", "isCorrect": False},
        ]}
        codigo, _ = self.api.solicitar("PUT", "/api/quizzes/2/questions/3", 1, cambio)
        self.assertEqual(200, codigo)
        codigo, filas = self.api.solicitar("GET", "/api/quizzes/2/results", 1)
        self.assertEqual(200, codigo)
        self.assertEqual({4: 100, 5: 33.33}, {fila["userId"]: fila["score"] for fila in filas})

    def test_rechaza_respuestas_duplicadas_o_ajenas_sin_guardar(self):
        ruta = "/api/quizzes/1"
        _, antes = self.api.solicitar("GET", ruta + "/results", 4)
        for elecciones in ([(1, 1), (1, 2)], [(1, 4), (2, 1)]):
            with self.subTest(elecciones=elecciones):
                respuestas = [{"questionId": p, "selectedOptionId": o} for p, o in elecciones]
                codigo, _ = self.api.solicitar("POST", ruta + "/submit", 4, {"answers": respuestas})
                self.assertEqual(422, codigo)
        codigo, despues = self.api.solicitar("GET", ruta + "/results", 4)
        self.assertEqual(200, codigo)
        self.assertEqual(antes, despues)

    def test_requiere_identidad_y_reserva_ediciones_al_administrador(self):
        for usuario in (None, 9999):
            codigo, _ = self.api.solicitar("GET", "/api/quizzes/2/results", usuario)
            self.assertEqual(401, codigo)
        codigo, _ = self.api.solicitar("PUT", "/api/quizzes/2/questions/3", 4,
                                       {"prompt": "Una edición", "options": []})
        self.assertEqual(403, codigo)


class IdentidadDeProduccion(unittest.TestCase):
    def test_el_selector_de_desarrollo_no_acredita_identidad_en_produccion(self):
        with ServidorApi(entorno="Production") as api:
            for ruta in ("/api/directory/users", "/api/directory/branches", "/api/quizzes/2/results",
                         "/api/academy/v1/compliance"):
                with self.subTest(ruta=ruta):
                    codigo, _ = api.solicitar("GET", ruta, 1, modulo="academy")
                    self.assertEqual(401, codigo)


if __name__ == "__main__":
    unittest.main()
