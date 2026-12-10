using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Quizzes;

namespace QuizBuilder.Api.Academy;

public sealed class CourseService(AppDbContext db, AcademyWrites writes)
{
    internal IQueryable<Course> AvailableCourses => db.Courses.AsNoTracking()
        .Where(c => c.Quiz.IsActive && c.Quiz.QuizType == "Exam");

    internal async Task<Course> FindAsync(int courseId) =>
        await AvailableCourses.SingleOrDefaultAsync(c => c.Id == courseId)
        ?? throw AcademyFailure.CourseMissing();

    internal IQueryable<CourseAttempt> Attempts(int courseId, int userId) =>
        db.CourseAttempts.AsNoTracking().Where(a => a.CourseId == courseId && a.UserId == userId);

    public Task<List<CourseSummary>> CatalogAsync(int userId) => AvailableCourses.OrderBy(c => c.Title)
        .ThenBy(c => c.Id).Select(c => new CourseSummary(c.Id, c.Title, c.Description, c.Lessons.Count,
            c.Lessons.Count(l => l.Completions.Any(p => p.UserId == userId)))).ToListAsync();

    public async Task<CourseDetail> DetailAsync(int courseId, int userId)
    {
        var course = await FindAsync(courseId);
        var lessons = await LessonsAsync(courseId, userId);
        var firstPending = lessons.FindIndex(l => !l.Completed);
        for (var index = firstPending + 1; firstPending >= 0 && index < lessons.Count; index++)
            lessons[index] = lessons[index] with { Locked = true, Content = "" };

        var scores = await Attempts(courseId, userId).OrderByDescending(a => a.Number)
            .Select(a => new { a.Submission.CorrectAnswers, a.Submission.TotalQuestions }).ToListAsync();
        var latest = scores.FirstOrDefault();
        var certificate = await db.Certificates.AsNoTracking().Where(c => c.CourseId == courseId && c.UserId == userId)
            .Select(c => new CertificateDto(c.Folio, c.IssuedAt)).SingleOrDefaultAsync();
        return new CourseDetail(course.Id, course.Title, course.Description, lessons.Count, lessons.Count(l => l.Completed),
            course.PassingScore, CourseAttempt.Limit - scores.Count,
            latest == null ? null : QuizEngine.Percentage(latest.CorrectAnswers, latest.TotalQuestions), certificate, lessons);
    }

    public Task CompleteAsync(int courseId, int lessonId, int userId) => writes.ExecuteAsync(async () =>
    {
        await FindAsync(courseId);
        var lessons = await LessonsAsync(courseId, userId);
        var lesson = lessons.Find(l => l.Id == lessonId)
            ?? throw new AcademyFailure(404, "Lección no encontrada en el curso.");
        if (lesson.Completed) return lesson.Id;
        if (lessons.Any(l => l.Order < lesson.Order && !l.Completed)) throw AcademyFailure.ProgressRequired();
        db.LessonProgress.Add(new LessonCompletion { UserId = userId, LessonId = lesson.Id, CompletedAt = DateTime.UtcNow });
        return lesson.Id;
    });

    internal async Task RequireCompletedAsync(int courseId, int userId)
    {
        var progress = await db.Lessons.Where(l => l.CourseId == courseId)
            .Select(l => l.Completions.Any(p => p.UserId == userId)).ToListAsync();
        if (progress.Count == 0 || progress.Contains(false)) throw AcademyFailure.ProgressRequired();
    }

    private Task<List<LessonDto>> LessonsAsync(int courseId, int userId) => db.Lessons.AsNoTracking()
        .Where(l => l.CourseId == courseId).OrderBy(l => l.Order)
        .Select(l => new LessonDto(l.Id, l.Title, l.Content, l.Order, l.Completions.Any(p => p.UserId == userId), false))
        .ToListAsync();
}
