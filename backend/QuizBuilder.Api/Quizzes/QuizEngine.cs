using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Quizzes;

public sealed class QuizEngine(AppDbContext db)
{
    private IQueryable<Quiz> ActiveQuizzes => db.Quizzes.AsNoTracking().Where(quiz => quiz.IsActive);

    public Task<List<QuizSummaryDto>> ListAsync() =>
        ActiveQuizzes.OrderBy(quiz => quiz.Id)
            .Select(quiz => new QuizSummaryDto(quiz.Id, quiz.Title, quiz.Description,
                quiz.QuizType, quiz.Questions.Count))
            .ToListAsync();

    public Task<QuizDetailDto?> DetailAsync(int quizId) =>
        ActiveQuizzes.Where(quiz => quiz.Id == quizId)
            .Select(quiz => new QuizDetailDto(quiz.Id, quiz.Title, quiz.Description, quiz.QuizType,
                quiz.IsActive, quiz.CreatedAt, quiz.Questions
                    .OrderBy(question => question.SortOrder).ThenBy(question => question.Id)
                    .Select(question => new QuizQuestionDto(question.Id, question.QuizId, question.Prompt,
                        question.SortOrder, question.Options.OrderBy(option => option.Id)
                            .Select(option => new QuizOptionDto(option.Id, option.QuestionId, option.OptionText))
                            .ToList())).ToList()))
            .SingleOrDefaultAsync();

    public async Task<QuizSubmission?> GradeAsync(int quizId, int userId,
        IReadOnlyList<AnswerItemDto> answers, string? requiredType = null)
    {
        var quiz = await ActiveQuizzes.Include(quiz => quiz.Questions)
            .ThenInclude(question => question.Options).SingleOrDefaultAsync(quiz => quiz.Id == quizId);
        if (quiz is null) return null;
        if (requiredType is not null && quiz.QuizType != requiredType)
            throw new QuizValidationException("El cuestionario no admite envíos por esta vía.");

        var correctAnswers = CountCorrectAnswers(quiz, answers);
        return new QuizSubmission
        {
            QuizId = quiz.Id,
            UserId = userId,
            CorrectAnswers = correctAnswers,
            TotalQuestions = quiz.Questions.Count,
            Answers = answers.Select(answer => new QuizAnswer
            {
                QuestionId = answer.QuestionId,
                SelectedOptionId = answer.SelectedOptionId
            }).ToList()
        };
    }

    private static int CountCorrectAnswers(Quiz quiz, IReadOnlyList<AnswerItemDto> answers)
    {
        var questions = quiz.Questions.ToDictionary(question => question.Id);
        if (answers.Count == 0 || (quiz.QuizType == "Exam" && answers.Count != questions.Count))
            throw new QuizValidationException("Las respuestas están incompletas.");

        int correct = 0;
        foreach (var answer in answers)
        {
            if (!questions.Remove(answer.QuestionId, out var question))
                throw new QuizValidationException("La pregunta está repetida o no pertenece al cuestionario.");
            var option = question.Options.Find(option => option.Id == answer.SelectedOptionId)
                ?? throw new QuizValidationException("La opción seleccionada no pertenece a la pregunta.");
            if (option.IsCorrect) correct++;
        }
        return correct;
    }

    public static double Percentage(int correct, int total) =>
        total == 0 ? 0 : Math.Round(100.0 * correct / total, 2);
}
