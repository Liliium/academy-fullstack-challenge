using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Academy;

public static class AcademyModel
{
    public static void Configure(ModelBuilder model)
    {
        var courses = model.Entity<Course>();
        courses.ToTable("Courses", table => table.HasCheckConstraint("CK_Courses_PassingScore", "CAST([PassingScore] AS DECIMAL(5,2)) BETWEEN 0 AND 100"));
        courses.Property(c => c.Title).HasMaxLength(200);
        courses.Property(c => c.Description).HasMaxLength(500);
        courses.Property(c => c.PassingScore).HasPrecision(5, 2);
        courses.HasOne(c => c.Quiz).WithMany().HasForeignKey(c => c.QuizId).OnDelete(DeleteBehavior.Restrict);

        var lessons = model.Entity<Lesson>();
        lessons.ToTable("Lessons", table => table.HasCheckConstraint("CK_Lessons_Order", "[Order] > 0"));
        lessons.Property(l => l.Title).HasMaxLength(200);
        lessons.HasIndex(l => new { l.CourseId, l.Order }).IsUnique();
        lessons.HasOne<Course>().WithMany(c => c.Lessons).HasForeignKey(l => l.CourseId).OnDelete(DeleteBehavior.Restrict);

        var progress = model.Entity<LessonCompletion>();
        progress.ToTable("LessonProgress");
        progress.HasKey(p => new { p.UserId, p.LessonId });
        progress.HasOne<Lesson>().WithMany(l => l.Completions).HasForeignKey(p => p.LessonId).OnDelete(DeleteBehavior.Restrict);
        progress.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
        progress.Property(p => p.CompletedAt).HasConversion(d => d, d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

        ConfigureAttempts(model);
        SeedCourse(model);
    }

    private static void ConfigureAttempts(ModelBuilder model)
    {
        var attempts = model.Entity<CourseAttempt>();
        attempts.ToTable("CourseAttempts", table => table.HasCheckConstraint("CK_CourseAttempts_Number", $"[Number] BETWEEN 1 AND {CourseAttempt.Limit}"));
        attempts.HasKey(a => new { a.CourseId, a.UserId, a.Number });
        attempts.HasIndex(a => a.SubmissionId).IsUnique();
        attempts.HasOne<Course>().WithMany().HasForeignKey(a => a.CourseId).OnDelete(DeleteBehavior.Restrict);
        attempts.HasOne<User>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        attempts.HasOne(a => a.Submission).WithMany().HasForeignKey(a => a.SubmissionId).OnDelete(DeleteBehavior.Restrict);

        var certificates = model.Entity<Certificate>();
        certificates.ToTable("Certificates");
        certificates.HasKey(c => new { c.CourseId, c.UserId });
        certificates.Property(c => c.Folio).HasMaxLength(40);
        certificates.HasIndex(c => c.Folio).IsUnique();
        certificates.HasOne<CourseAttempt>().WithMany()
            .HasForeignKey(c => new { c.CourseId, c.UserId, c.AttemptNumber }).OnDelete(DeleteBehavior.Restrict);
        certificates.Property(c => c.IssuedAt).HasConversion(d => d, d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
    }

    private static void SeedCourse(ModelBuilder model)
    {
        model.Entity<Course>().HasData(new Course
        {
            Id = 1, Title = "Manejo de prendas delicadas", Description = "Del ingreso de la prenda al registro de incidencias.",
            QuizId = 2, PassingScore = 80m
        });
        model.Entity<Lesson>().HasData(
            new Lesson { Id = 1, CourseId = 1, Order = 1, Title = "Recepción e inspección", Content = "Revisa la etiqueta con el cliente. Registra las manchas y los daños visibles antes de aceptar la prenda." },
            new Lesson { Id = 2, CourseId = 1, Order = 2, Title = "Tratamiento y secado", Content = "Prueba el producto neutro en una zona oculta. Seca la lana fina en plano a temperatura ambiente o con un ciclo en frío." },
            new Lesson { Id = 3, CourseId = 1, Order = 3, Title = "Registro de incidencias", Content = "Fotografía la incidencia frente al cliente y vincula la evidencia al ticket de recepción antes de aceptar la prenda." });
    }
}
