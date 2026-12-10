using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Controllers;

[ApiController]
[Route("api/quizzes")]
public class QuizzesController : ControllerBase
{
    private readonly AppDbContext _context;

    public QuizzesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var quizzes = await _context.Quizzes
            .Where(q => q.IsActive)
            .Select(q => new
            {
                q.Id,
                q.Title,
                q.Description,
                q.QuizType,
                QuestionCount = q.Questions.Count
            })
            .ToListAsync();

        return Ok(quizzes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Questions.OrderBy(qn => qn.SortOrder))
            .ThenInclude(qn => qn.Options)
            .FirstOrDefaultAsync(q => q.Id == id && q.IsActive);

        if (quiz == null)
        {
            return NotFound(new { message = "Cuestionario no encontrado." });
        }

        return Ok(quiz);
    }

    [HttpPost("{id:int}/submit")]
    public async Task<IActionResult> Submit(int id, [FromBody] SubmitQuizRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new { message = "Header X-User-Id requerido." });
        }

        var quiz = await _context.Quizzes.FindAsync(id);
        if (quiz == null)
        {
            return NotFound(new { message = "Cuestionario no encontrado." });
        }

        var submission = new QuizSubmission
        {
            QuizId = id,
            UserId = userId.Value,
            SubmittedAt = DateTime.UtcNow,
            Answers = request.Answers.Select(a => new QuizAnswer
            {
                QuestionId = a.QuestionId,
                SelectedOptionId = a.SelectedOptionId
            }).ToList()
        };

        _context.QuizSubmissions.Add(submission);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            submission.Id,
            submission.QuizId,
            submission.SubmittedAt,
            message = "Respuestas registradas."
        });
    }

    [HttpPut("{quizId:int}/questions/{questionId:int}")]
    public async Task<IActionResult> UpdateQuestion(int quizId, int questionId, [FromBody] UpdateQuestionRequest request)
    {
        var question = await _context.Questions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == questionId && q.QuizId == quizId);

        if (question == null)
        {
            return NotFound(new { message = "Pregunta no encontrada." });
        }

        question.Prompt = request.Prompt;

        foreach (var opt in question.Options)
        {
            var incoming = request.Options.FirstOrDefault(o => o.Id == opt.Id);
            if (incoming != null)
            {
                opt.OptionText = incoming.OptionText;
                opt.IsCorrect = incoming.IsCorrect;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Pregunta actualizada correctamente." });
    }

    [HttpGet("{id:int}/results")]
    public async Task<IActionResult> GetResults(int id, [FromQuery] int? branchId)
    {
        var submissions = await _context.QuizSubmissions
            .Where(s => s.QuizId == id)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync();

        var totalQuestions = await _context.Questions.CountAsync(q => q.QuizId == id);
        var resultList = new List<object>();

        foreach (var sub in submissions)
        {
            var user = await _context.Users.FindAsync(sub.UserId);
            if (user == null) continue;

            if (branchId.HasValue && user.BranchId != branchId.Value)
            {
                continue;
            }

            var branch = await _context.Branches.FindAsync(user.BranchId);
            var answers = await _context.QuizAnswers
                .Where(a => a.SubmissionId == sub.Id)
                .ToListAsync();

            int correctCount = 0;
            foreach (var ans in answers)
            {
                var option = await _context.Options.FindAsync(ans.SelectedOptionId);
                if (option != null && option.IsCorrect)
                {
                    correctCount++;
                }
            }

            double score = totalQuestions > 0
                ? Math.Round((double)correctCount / totalQuestions * 100, 2)
                : 0;

            resultList.Add(new
            {
                SubmissionId = sub.Id,
                UserId = user.Id,
                UserName = user.FullName,
                BranchId = user.BranchId,
                BranchName = branch?.Name ?? "N/A",
                SubmittedAt = sub.SubmittedAt,
                CorrectAnswers = correctCount,
                TotalQuestions = totalQuestions,
                Score = score
            });
        }

        return Ok(resultList);
    }

    private int? GetCurrentUserId()
    {
        if (Request.Headers.TryGetValue("X-User-Id", out var headerVal) &&
            int.TryParse(headerVal.FirstOrDefault(), out var userId))
        {
            return userId;
        }
        return null;
    }
}

public record SubmitQuizRequest(List<AnswerItemDto> Answers);
public record AnswerItemDto(int QuestionId, int SelectedOptionId);
public record UpdateQuestionRequest(string Prompt, List<UpdateOptionDto> Options);
public record UpdateOptionDto(int Id, string OptionText, bool IsCorrect);
