using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuizBuilder.Api.Migrations
{
    /// <inheritdoc />
    public partial class QuizBuilderInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quizzes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    QuizType = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    BranchId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuizId = table.Column<int>(type: "INTEGER", nullable: false),
                    Prompt = table.Column<string>(type: "TEXT", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuizSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuizId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuizSubmissions_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuizSubmissions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Options",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false),
                    OptionText = table.Column<string>(type: "TEXT", nullable: false),
                    IsCorrect = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Options", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Options_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuizAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SubmissionId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuestionId = table.Column<int>(type: "INTEGER", nullable: false),
                    SelectedOptionId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuizAnswers_QuizSubmissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "QuizSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "SUC-NTE", true, "Sucursal Norte" },
                    { 2, "SUC-SUR", true, "Sucursal Sur" },
                    { 3, "SUC-CTR", true, "Sucursal Centro" }
                });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "Id", "CreatedAt", "Description", "IsActive", "QuizType", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), "Encuesta interna de satisfacciÃ³n y operaciÃ³n en sucursales.", true, "Survey", "Encuesta de Clima Operativo Q4" },
                    { 2, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), "Cuestionario tÃ©cnico base para capacitaciÃ³n en tintorerÃ­a.", true, "Exam", "EvaluaciÃ³n: Protocolo de Prendas Delicadas" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Prompt", "QuizId", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Â¿CÃ³mo calificas el abasto de insumos esta semana?", 1, 1 },
                    { 2, "Â¿Los equipos de planchado operan sin incidencias?", 1, 2 },
                    { 3, "Â¿QuÃ© acciÃ³n se realiza primero al recibir una prenda de seda con mancha de vino?", 2, 1 },
                    { 4, "Â¿CuÃ¡l es la temperatura mÃ¡xima recomendada para secado de lana fina?", 2, 2 },
                    { 5, "Â¿CuÃ¡ndo debe registrarse una incidencia en el ticket de recepciÃ³n?", 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "BranchId", "Email", "FullName", "Role" },
                values: new object[,]
                {
                    { 1, 1, "laura.mendez@Intranet Corporativa.mx", "Laura MÃ©ndez (Corp)", "AdminCorporativo" },
                    { 2, 1, "carlos.ortega@Intranet Corporativa.mx", "Carlos Ortega (Gerente Norte)", "GerenteSucursal" },
                    { 3, 2, "diana.salazar@Intranet Corporativa.mx", "Diana Salazar (Gerente Sur)", "GerenteSucursal" },
                    { 4, 1, "sofia.ramirez@Intranet Corporativa.mx", "SofÃ­a RamÃ­rez (Colab Norte)", "Colaborador" },
                    { 5, 2, "miguel.torres@Intranet Corporativa.mx", "Miguel Ãngel Torres (Colab Sur)", "Colaborador" },
                    { 6, 1, "elena.castro@Intranet Corporativa.mx", "Elena Castro (Colab Norte)", "Colaborador" }
                });

            migrationBuilder.InsertData(
                table: "Options",
                columns: new[] { "Id", "IsCorrect", "OptionText", "QuestionId" },
                values: new object[,]
                {
                    { 1, true, "Excelente", 1 },
                    { 2, true, "Regular", 1 },
                    { 3, true, "Deficiente", 1 },
                    { 4, true, "SÃ­, al 100%", 2 },
                    { 5, true, "Presentan fallas menores", 2 },
                    { 6, false, "Aplicar cloro diluido directamente", 3 },
                    { 7, true, "Inspeccionar etiqueta, documentar daÃ±o y aplicar desmanchador neutro en prueba oculta", 3 },
                    { 8, false, "Lavar con agua caliente a 60 grados", 3 },
                    { 9, true, "Secado en plano a temperatura ambiente o ciclo en frÃ­o", 4 },
                    { 10, false, "Secado industrial a alta temperatura", 4 },
                    { 11, false, "Planchado con vapor directo sin paÃ±o", 4 },
                    { 12, false, "Al entregar la prenda al cliente", 5 },
                    { 13, true, "Antes de aceptar la prenda, frente al cliente y con evidencia fotogrÃ¡fica", 5 },
                    { 14, false, "Solo si el cliente reclama despuÃ©s", 5 }
                });

            migrationBuilder.InsertData(
                table: "QuizSubmissions",
                columns: new[] { "Id", "QuizId", "SubmittedAt", "UserId" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 11, 15, 15, 30, 0, 0, DateTimeKind.Utc), 4 },
                    { 2, 2, new DateTime(2026, 11, 16, 10, 15, 0, 0, DateTimeKind.Utc), 5 }
                });

            migrationBuilder.InsertData(
                table: "QuizAnswers",
                columns: new[] { "Id", "QuestionId", "SelectedOptionId", "SubmissionId" },
                values: new object[,]
                {
                    { 1, 3, 7, 1 },
                    { 2, 4, 9, 1 },
                    { 3, 5, 13, 1 },
                    { 4, 3, 6, 2 },
                    { 5, 4, 9, 2 },
                    { 6, 5, 12, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Options_QuestionId",
                table: "Options",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_QuizId",
                table: "Questions",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAnswers_SubmissionId",
                table: "QuizAnswers",
                column: "SubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizSubmissions_QuizId",
                table: "QuizSubmissions",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizSubmissions_UserId",
                table: "QuizSubmissions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_BranchId",
                table: "Users",
                column: "BranchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Options");

            migrationBuilder.DropTable(
                name: "QuizAnswers");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "QuizSubmissions");

            migrationBuilder.DropTable(
                name: "Quizzes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Branches");
        }
    }
}
