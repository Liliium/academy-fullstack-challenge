using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Academy;

public sealed class Course
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public int QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public decimal PassingScore { get; set; }
    public List<Lesson> Lessons { get; set; } = [];
}

public sealed class Lesson
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int Order { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public List<LessonCompletion> Completions { get; set; } = [];
}

public sealed class LessonCompletion
{
    public int UserId { get; set; }
    public int LessonId { get; set; }
    public DateTime CompletedAt { get; set; }
}

public sealed class CourseAttempt
{
    public const int Limit = 3;
    public int CourseId { get; set; }
    public int UserId { get; set; }
    public int Number { get; set; }
    public int SubmissionId { get; set; }
    public QuizSubmission Submission { get; set; } = null!;
}

public sealed class Certificate
{
    public int CourseId { get; set; }
    public int UserId { get; set; }
    public int AttemptNumber { get; set; }
    public required string Folio { get; set; }
    public DateTime IssuedAt { get; set; }
}
