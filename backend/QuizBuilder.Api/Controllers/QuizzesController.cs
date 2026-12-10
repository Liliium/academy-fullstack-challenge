using Microsoft.AspNetCore.Mvc;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Quizzes;
using QuizBuilder.Api.Security;

namespace QuizBuilder.Api.Controllers;

[ApiController]
[Route("api/quizzes")]
public sealed class QuizzesController(AppDbContext db, QuizEngine engine, LegacyQuizService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await engine.ListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var quiz = await engine.DetailAsync(id);
        return quiz is null ? MissingQuiz() : Ok(quiz);
    }

    [HttpPost("{id:int}/submit")]
    public async Task<IActionResult> Submit(int id, SubmitQuizRequest request)
    {
        var user = await IntranetUser.CurrentAsync(HttpContext, db);
        if (user is null) return MissingUser();
        try
        {
            var submission = await service.SubmitSurveyAsync(id, user, request);
            if (submission is null) return MissingQuiz();
            return Ok(new { submission.Id, submission.QuizId, submission.SubmittedAt, message = "Respuestas registradas." });
        }
        catch (QuizValidationException error)
        {
            return UnprocessableEntity(new { message = error.Message });
        }
    }

    [HttpPut("{quizId:int}/questions/{questionId:int}")]
    public async Task<IActionResult> UpdateQuestion(int quizId, int questionId, UpdateQuestionRequest request)
    {
        var user = await IntranetUser.CurrentAsync(HttpContext, db);
        if (user is null) return MissingUser();
        if (user.Role != "AdminCorporativo")
            return StatusCode(403, new { message = "Solo el administrador corporativo puede editar preguntas." });
        try
        {
            if (!await service.UpdateQuestionAsync(quizId, questionId, request))
                return NotFound(new { message = "Pregunta no encontrada." });
            return Ok(new { message = "Pregunta actualizada correctamente." });
        }
        catch (QuizValidationException error)
        {
            return UnprocessableEntity(new { message = error.Message });
        }
    }

    [HttpGet("{id:int}/results")]
    public async Task<IActionResult> GetResults(int id, [FromQuery] int? branchId)
    {
        var user = await IntranetUser.CurrentAsync(HttpContext, db);
        if (user is null) return MissingUser();
        return Ok(await service.ResultsAsync(id, user, branchId));
    }

    private NotFoundObjectResult MissingQuiz() => NotFound(new { message = "Cuestionario no encontrado." });
    private UnauthorizedObjectResult MissingUser() => Unauthorized(new { message = "Se requiere un usuario válido." });
}
