using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Quizzes;

public sealed class LegacyQuizService(AppDbContext db, QuizEngine engine)
{
    public async Task<QuizSubmission?> SubmitSurveyAsync(int quizId, User user, SubmitQuizRequest request)
    {
        var submission = await engine.GradeAsync(quizId, user.Id, request.Answers, "Survey");
        if (submission is null) return null;
        db.QuizSubmissions.Add(submission);
        await db.SaveChangesAsync();
        return submission;
    }

    public async Task<bool> UpdateQuestionAsync(int quizId, int questionId, UpdateQuestionRequest request)
    {
        var question = await db.Questions.Include(question => question.Options)
            .SingleOrDefaultAsync(question => question.QuizId == quizId && question.Id == questionId);
        if (question is null) return false;

        var options = question.Options.ToDictionary(option => option.Id);
        foreach (var update in request.Options)
        {
            if (!options.Remove(update.Id, out var option))
                throw new QuizValidationException("La opción está repetida o no pertenece a la pregunta.");
            option.OptionText = update.OptionText;
            option.IsCorrect = update.IsCorrect;
        }

        question.Prompt = request.Prompt;
        await db.SaveChangesAsync();
        return true;
    }

    public Task<List<QuizResultDto>> ResultsAsync(int quizId, User user, int? branchId)
    {
        var submissions = db.QuizSubmissions.AsNoTracking().Where(submission => submission.QuizId == quizId);
        var visible = user.Role switch
        {
            "AdminCorporativo" => submissions,
            "GerenteSucursal" => submissions.Where(submission => submission.User!.BranchId == user.BranchId),
            "Colaborador" => submissions.Where(submission => submission.UserId == user.Id),
            _ => submissions.Where(submission => false)
        };
        if (branchId.HasValue)
            visible = visible.Where(submission => submission.User!.BranchId == branchId.Value);

        return visible.OrderByDescending(submission => submission.SubmittedAt).ThenByDescending(submission => submission.Id)
            .Select(submission => new QuizResultDto(submission.Id, submission.UserId, submission.User!.FullName,
                submission.User.BranchId, submission.User.Branch!.Name, DateTime.SpecifyKind(submission.SubmittedAt, DateTimeKind.Utc),
                submission.CorrectAnswers, submission.TotalQuestions))
            .ToListAsync();
    }
}
