using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuizBuilder.Api.Migrations
{
    /// <inheritdoc />
    public partial class IncorporarAcademia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    QuizId = table.Column<int>(type: "INTEGER", nullable: false),
                    PassingScore = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.CheckConstraint("CK_Courses_PassingScore", "CAST([PassingScore] AS DECIMAL(5,2)) BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_Courses_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseAttempts",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    Number = table.Column<int>(type: "INTEGER", nullable: false),
                    SubmissionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseAttempts", x => new { x.CourseId, x.UserId, x.Number });
                    table.CheckConstraint("CK_CourseAttempts_Number", "[Number] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_CourseAttempts_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseAttempts_QuizSubmissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "QuizSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseAttempts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lessons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CourseId = table.Column<int>(type: "INTEGER", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lessons", x => x.Id);
                    table.CheckConstraint("CK_Lessons_Order", "[Order] > 0");
                    table.ForeignKey(
                        name: "FK_Lessons_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Certificates",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    AttemptNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    Folio = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    IssuedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certificates", x => new { x.CourseId, x.UserId });
                    table.ForeignKey(
                        name: "FK_Certificates_CourseAttempts_CourseId_UserId_AttemptNumber",
                        columns: x => new { x.CourseId, x.UserId, x.AttemptNumber },
                        principalTable: "CourseAttempts",
                        principalColumns: new[] { "CourseId", "UserId", "Number" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LessonProgress",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    LessonId = table.Column<int>(type: "INTEGER", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonProgress", x => new { x.UserId, x.LessonId });
                    table.ForeignKey(
                        name: "FK_LessonProgress_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LessonProgress_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql("""
                INSERT INTO Courses (Id, Title, Description, QuizId, PassingScore)
                SELECT 1, 'Manejo de prendas delicadas', 'Del ingreso de la prenda al registro de incidencias.', Id, 80
                FROM Quizzes WHERE Id = 2 AND QuizType = 'Exam' AND IsActive;

                WITH temario (numero, titulo, contenido) AS (VALUES
                    (1, 'Recepción e inspección', 'Revisa la etiqueta con el cliente. Registra las manchas y los daños visibles antes de aceptar la prenda.'),
                    (2, 'Tratamiento y secado', 'Prueba el producto neutro en una zona oculta. Seca la lana fina en plano a temperatura ambiente o con un ciclo en frío.'),
                    (3, 'Registro de incidencias', 'Fotografía la incidencia frente al cliente y vincula la evidencia al ticket de recepción antes de aceptar la prenda.')
                )
                INSERT INTO Lessons (Id, CourseId, [Order], Title, Content)
                SELECT numero, Courses.Id, numero, titulo, contenido FROM temario CROSS JOIN Courses WHERE Courses.Id = 1;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_CourseId_UserId_AttemptNumber",
                table: "Certificates",
                columns: new[] { "CourseId", "UserId", "AttemptNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_Folio",
                table: "Certificates",
                column: "Folio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseAttempts_SubmissionId",
                table: "CourseAttempts",
                column: "SubmissionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseAttempts_UserId",
                table: "CourseAttempts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_QuizId",
                table: "Courses",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_LessonProgress_LessonId",
                table: "LessonProgress",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_CourseId_Order",
                table: "Lessons",
                columns: new[] { "CourseId", "Order" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Certificates");

            migrationBuilder.DropTable(
                name: "LessonProgress");

            migrationBuilder.DropTable(
                name: "CourseAttempts");

            migrationBuilder.DropTable(
                name: "Lessons");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
