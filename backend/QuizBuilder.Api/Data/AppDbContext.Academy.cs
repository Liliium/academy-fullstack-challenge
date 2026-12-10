using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Academy;

namespace QuizBuilder.Api.Data;

public partial class AppDbContext
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonCompletion> LessonProgress => Set<LessonCompletion>();
    public DbSet<CourseAttempt> CourseAttempts => Set<CourseAttempt>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
}
