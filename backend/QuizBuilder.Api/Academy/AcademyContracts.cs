namespace QuizBuilder.Api.Academy;

public record CourseSummary(int Id, string Title, string Description, int LessonCount, int CompletedLessons)
{
    public double ProgressPercent => LessonCount == 0 ? 0 : Math.Round(100d * CompletedLessons / LessonCount, 2);
}

public sealed record CourseDetail(int Id, string Title, string Description, int LessonCount, int CompletedLessons,
    decimal PassingScore, int AttemptsRemaining, double? LastScore, CertificateDto? Certificate, List<LessonDto> Lessons)
    : CourseSummary(Id, Title, Description, LessonCount, CompletedLessons);

public sealed record LessonDto(int Id, string Title, string Content, int Order, bool Completed, bool Locked);
public sealed record CertificateDto(string Folio, DateTime IssuedAt);
public sealed record AttemptResult(double Score, bool Passed, int AttemptsRemaining, CertificateDto? Certificate);
public sealed record ComplianceRow(int UserId, string UserName, int BranchId, string BranchName, int CourseId,
    string CourseTitle, string Status, double? Score);
public sealed record ComplianceReport(int TotalEmployees, double CompletionPercent, double? AverageScore, List<ComplianceRow> Rows);
