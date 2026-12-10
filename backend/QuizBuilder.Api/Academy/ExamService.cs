using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Quizzes;

namespace QuizBuilder.Api.Academy;

public sealed class ExamService(AppDbContext db, CourseService courses, QuizEngine quizzes, AcademyWrites writes)
{
    public async Task<QuizDetailDto> ExamAsync(int courseId, int userId)
    {
        var course = await courses.FindAsync(courseId);
        await courses.RequireCompletedAsync(courseId, userId);
        await NextAttemptAsync(courseId, userId);
        return await quizzes.DetailAsync(course.QuizId) ?? throw AcademyFailure.CourseMissing();
    }

    public Task<AttemptResult> SubmitAsync(int courseId, int userId, IReadOnlyList<AnswerItemDto> answers) =>
        writes.ExecuteAsync(async () =>
        {
            var course = await courses.FindAsync(courseId);
            await courses.RequireCompletedAsync(courseId, userId);
            var number = await NextAttemptAsync(courseId, userId);
            var submission = await quizzes.GradeAsync(course.QuizId, userId, answers, "Exam") ?? throw AcademyFailure.CourseMissing();
            db.CourseAttempts.Add(new CourseAttempt { CourseId = courseId, UserId = userId, Number = number, Submission = submission });
            var score = QuizEngine.Percentage(submission.CorrectAnswers, submission.TotalQuestions);
            var passed = (decimal)score >= course.PassingScore;
            var certificate = passed ? AwardCertificate(courseId, userId, number) : null;
            return new AttemptResult(score, passed, CourseAttempt.Limit - number, certificate);
        });

    private async Task<int> NextAttemptAsync(int courseId, int userId)
    {
        var count = await courses.Attempts(courseId, userId).CountAsync();
        if (count >= CourseAttempt.Limit ||
            await db.Certificates.AnyAsync(c => c.CourseId == courseId && c.UserId == userId))
            throw AcademyFailure.AttemptClosed();
        return count + 1;
    }

    private CertificateDto AwardCertificate(int courseId, int userId, int number)
    {
        var certificate = new Certificate
        {
            CourseId = courseId, UserId = userId, AttemptNumber = number,
            Folio = $"ACA-{Guid.NewGuid():N}", IssuedAt = DateTime.UtcNow
        };
        db.Certificates.Add(certificate);
        return new CertificateDto(certificate.Folio, certificate.IssuedAt);
    }
}
