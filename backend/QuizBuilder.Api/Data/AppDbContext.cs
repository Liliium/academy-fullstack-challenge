using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Academy;
using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Option> Options => Set<Option>();
    public DbSet<QuizSubmission> QuizSubmissions => Set<QuizSubmission>();
    public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        AcademyModel.Configure(modelBuilder);

        modelBuilder.Entity<Branch>().HasData(
            new Branch { Id = 1, Code = "SUC-NTE", Name = "Sucursal Norte", IsActive = true },
            new Branch { Id = 2, Code = "SUC-SUR", Name = "Sucursal Sur", IsActive = true },
            new Branch { Id = 3, Code = "SUC-CTR", Name = "Sucursal Centro", IsActive = true }
        );

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Laura Méndez (Corp)", Email = "laura.mendez@Intranet Corporativa.mx", Role = "AdminCorporativo", BranchId = 1 },
            new User { Id = 2, FullName = "Carlos Ortega (Gerente Norte)", Email = "carlos.ortega@Intranet Corporativa.mx", Role = "GerenteSucursal", BranchId = 1 },
            new User { Id = 3, FullName = "Diana Salazar (Gerente Sur)", Email = "diana.salazar@Intranet Corporativa.mx", Role = "GerenteSucursal", BranchId = 2 },
            new User { Id = 4, FullName = "Sofía Ramírez (Colab Norte)", Email = "sofia.ramirez@Intranet Corporativa.mx", Role = "Colaborador", BranchId = 1 },
            new User { Id = 5, FullName = "Miguel Ángel Torres (Colab Sur)", Email = "miguel.torres@Intranet Corporativa.mx", Role = "Colaborador", BranchId = 2 },
            new User { Id = 6, FullName = "Elena Castro (Colab Norte)", Email = "elena.castro@Intranet Corporativa.mx", Role = "Colaborador", BranchId = 1 }
        );

        modelBuilder.Entity<Quiz>().HasData(
            new Quiz
            {
                Id = 1,
                Title = "Encuesta de Clima Operativo Q4",
                Description = "Encuesta interna de satisfacción y operación en sucursales.",
                QuizType = "Survey",
                IsActive = true,
                CreatedAt = new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc)
            },
            new Quiz
            {
                Id = 2,
                Title = "Evaluación: Protocolo de Prendas Delicadas",
                Description = "Cuestionario técnico base para capacitación en tintorería.",
                QuizType = "Exam",
                IsActive = true,
                CreatedAt = new DateTime(2026, 11, 5, 12, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<Question>().HasData(
            new Question { Id = 1, QuizId = 1, Prompt = "¿Cómo calificas el abasto de insumos esta semana?", SortOrder = 1 },
            new Question { Id = 2, QuizId = 1, Prompt = "¿Los equipos de planchado operan sin incidencias?", SortOrder = 2 },
            new Question { Id = 3, QuizId = 2, Prompt = "¿Qué acción se realiza primero al recibir una prenda de seda con mancha de vino?", SortOrder = 1 },
            new Question { Id = 4, QuizId = 2, Prompt = "¿Cuál es la temperatura máxima recomendada para secado de lana fina?", SortOrder = 2 },
            new Question { Id = 5, QuizId = 2, Prompt = "¿Cuándo debe registrarse una incidencia en el ticket de recepción?", SortOrder = 3 }
        );

        modelBuilder.Entity<Option>().HasData(
            new Option { Id = 1, QuestionId = 1, OptionText = "Excelente", IsCorrect = true },
            new Option { Id = 2, QuestionId = 1, OptionText = "Regular", IsCorrect = true },
            new Option { Id = 3, QuestionId = 1, OptionText = "Deficiente", IsCorrect = true },
            new Option { Id = 4, QuestionId = 2, OptionText = "Sí, al 100%", IsCorrect = true },
            new Option { Id = 5, QuestionId = 2, OptionText = "Presentan fallas menores", IsCorrect = true },
            new Option { Id = 6, QuestionId = 3, OptionText = "Aplicar cloro diluido directamente", IsCorrect = false },
            new Option { Id = 7, QuestionId = 3, OptionText = "Inspeccionar etiqueta, documentar daño y aplicar desmanchador neutro en prueba oculta", IsCorrect = true },
            new Option { Id = 8, QuestionId = 3, OptionText = "Lavar con agua caliente a 60 grados", IsCorrect = false },
            new Option { Id = 9, QuestionId = 4, OptionText = "Secado en plano a temperatura ambiente o ciclo en frío", IsCorrect = true },
            new Option { Id = 10, QuestionId = 4, OptionText = "Secado industrial a alta temperatura", IsCorrect = false },
            new Option { Id = 11, QuestionId = 4, OptionText = "Planchado con vapor directo sin paño", IsCorrect = false },
            new Option { Id = 12, QuestionId = 5, OptionText = "Al entregar la prenda al cliente", IsCorrect = false },
            new Option { Id = 13, QuestionId = 5, OptionText = "Antes de aceptar la prenda, frente al cliente y con evidencia fotográfica", IsCorrect = true },
            new Option { Id = 14, QuestionId = 5, OptionText = "Solo si el cliente reclama después", IsCorrect = false }
        );

        modelBuilder.Entity<QuizSubmission>().HasData(
            new QuizSubmission { Id = 1, QuizId = 2, UserId = 4, CorrectAnswers = 3, TotalQuestions = 3, SubmittedAt = new DateTime(2026, 11, 15, 15, 30, 0, DateTimeKind.Utc) },
            new QuizSubmission { Id = 2, QuizId = 2, UserId = 5, CorrectAnswers = 1, TotalQuestions = 3, SubmittedAt = new DateTime(2026, 11, 16, 10, 15, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<QuizAnswer>().HasData(
            new QuizAnswer { Id = 1, SubmissionId = 1, QuestionId = 3, SelectedOptionId = 7 },
            new QuizAnswer { Id = 2, SubmissionId = 1, QuestionId = 4, SelectedOptionId = 9 },
            new QuizAnswer { Id = 3, SubmissionId = 1, QuestionId = 5, SelectedOptionId = 13 },
            new QuizAnswer { Id = 4, SubmissionId = 2, QuestionId = 3, SelectedOptionId = 6 },
            new QuizAnswer { Id = 5, SubmissionId = 2, QuestionId = 4, SelectedOptionId = 9 },
            new QuizAnswer { Id = 6, SubmissionId = 2, QuestionId = 5, SelectedOptionId = 12 }
        );
    }
}

