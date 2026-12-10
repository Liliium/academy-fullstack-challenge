"""Comprueba la actualización de una base SQLite real del esquema inicial."""

from contextlib import closing
from pathlib import Path
import sqlite3
from tempfile import TemporaryDirectory
import unittest

from servidor import ServidorApi


ESQUEMA = Path(__file__).parent / "fixtures" / "quizbuilder_ensurecreated.sql"
PREGUNTA_LOCAL = "¿Qué protocolo aprobó la sucursal el viernes?"


def preparar_base_anterior(ruta):
    with closing(sqlite3.connect(ruta)) as db:
        db.executescript(ESQUEMA.read_text(encoding="utf-8"))
        db.executescript("""
            PRAGMA foreign_keys = ON;
            INSERT INTO Branches (Id, Code, Name, IsActive) VALUES (1, 'LOCAL', 'Sucursal local', 1);
            INSERT INTO Users (Id, BranchId, FullName, Email, Role)
            VALUES (1, 1, 'Administración', 'admin@example.test', 'AdminCorporativo');
            INSERT INTO Quizzes (Id, Title, QuizType, IsActive, CreatedAt)
            VALUES (2, 'Examen local', 'Exam', 1, '2026-09-01 10:00:00');
        """)
        db.execute("INSERT INTO Questions (Id, QuizId, Prompt, SortOrder) VALUES (3, 2, ?, 1)", (PREGUNTA_LOCAL,))
        db.executescript("""
            INSERT INTO Options (Id, QuestionId, OptionText, IsCorrect)
            VALUES (7, 3, 'Respuesta original', 1), (8, 3, 'Respuesta alternativa', 0);
            INSERT INTO QuizSubmissions (Id, QuizId, UserId, SubmittedAt) VALUES (58, 2, 1, '2026-09-01 13:15:00');
            INSERT INTO QuizAnswers (Id, SubmissionId, QuestionId, SelectedOptionId) VALUES (85, 58, 3, 7);
        """)


class ActualizacionDesdeEnsureCreated(unittest.TestCase):
    def test_una_instalacion_solo_con_encuestas_se_actualiza(self):
        with TemporaryDirectory() as carpeta:
            ruta = Path(carpeta) / "encuestas.db"
            with closing(sqlite3.connect(ruta)) as db:
                db.executescript(ESQUEMA.read_text(encoding="utf-8"))
                db.execute("""INSERT INTO Quizzes (Id, Title, QuizType, IsActive, CreatedAt)
                              VALUES (9, 'Encuesta de la sucursal', 'Survey', 1, '2026-09-01')""")
                db.commit()
            with ServidorApi(ruta) as api:
                codigo, encuestas = api.solicitar("GET", "/api/quizzes")
                self.assertEqual(200, codigo)
                self.assertEqual([9], [fila["id"] for fila in encuestas])
            with closing(sqlite3.connect(ruta)) as db:
                self.assertEqual(0, db.execute("SELECT count(*) FROM Courses").fetchone()[0])

    def test_conserva_envio_y_texto_personalizados_tras_dos_arranques(self):
        with TemporaryDirectory() as carpeta:
            ruta = Path(carpeta) / "legado.db"
            preparar_base_anterior(ruta)
            for inicio in (1, 2):
                with self.subTest(inicio=inicio), ServidorApi(ruta) as api:
                    codigo, detalle = api.solicitar("GET", "/api/quizzes/2")
                    self.assertEqual(200, codigo)
                    self.assertEqual(PREGUNTA_LOCAL, detalle["questions"][0]["prompt"])
                    codigo, filas = api.solicitar("GET", "/api/quizzes/2/results", 1)
                    self.assertEqual(200, codigo)
                    self.assertEqual([(58, 1, 1, 100)], [
                        (r["submissionId"], r["correctAnswers"], r["totalQuestions"], r["score"]) for r in filas])
                    if inicio == 1:
                        cambio = {"prompt": PREGUNTA_LOCAL, "options": [
                            {"id": 7, "optionText": "Respuesta anterior", "isCorrect": False},
                            {"id": 8, "optionText": "Nueva respuesta", "isCorrect": True}]}
                        self.assertEqual(200, api.solicitar("PUT", "/api/quizzes/2/questions/3", 1, cambio)[0])


if __name__ == "__main__":
    unittest.main()
