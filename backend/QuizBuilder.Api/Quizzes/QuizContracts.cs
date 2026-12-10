using System.ComponentModel.DataAnnotations;

namespace QuizBuilder.Api.Quizzes;

public record QuizSummaryDto(int Id, string Title, string? Description, string QuizType, int QuestionCount);
public record QuizDetailDto(int Id, string Title, string? Description, string QuizType,
    bool IsActive, DateTime CreatedAt, List<QuizQuestionDto> Questions);
public record QuizQuestionDto(int Id, int QuizId, string Prompt, int SortOrder, List<QuizOptionDto> Options);
public record QuizOptionDto(int Id, int QuestionId, string OptionText);
public readonly record struct AnswerItemDto(int QuestionId, int SelectedOptionId);
public record SubmitQuizRequest(List<AnswerItemDto> Answers);
public record UpdateQuestionRequest([Required, StringLength(500)] string Prompt, List<UpdateOptionDto> Options);
public readonly record struct UpdateOptionDto(int Id, [Required, StringLength(300)] string OptionText, bool IsCorrect);

public record QuizResultDto(int SubmissionId, int UserId, string UserName, int BranchId,
    string BranchName, DateTime SubmittedAt, int CorrectAnswers, int TotalQuestions)
{
    public double Score => QuizEngine.Percentage(CorrectAnswers, TotalQuestions);
}

public sealed class QuizValidationException(string message) : Exception(message) { }
