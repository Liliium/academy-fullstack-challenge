using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuizBuilder.Api.Migrations
{
    /// <inheritdoc />
    public partial class ConservarCalificaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CorrectAnswers",
                table: "QuizSubmissions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalQuestions",
                table: "QuizSubmissions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                UPDATE QuizSubmissions AS s
                SET CorrectAnswers = (
                    SELECT COUNT(*) FROM QuizAnswers a
                    JOIN Options o ON o.Id = a.SelectedOptionId
                    WHERE a.SubmissionId = s.Id AND o.IsCorrect = 1
                ), TotalQuestions = (
                    SELECT COUNT(*) FROM Questions q WHERE q.QuizId = s.QuizId
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorrectAnswers",
                table: "QuizSubmissions");

            migrationBuilder.DropColumn(
                name: "TotalQuestions",
                table: "QuizSubmissions");
        }
    }
}
