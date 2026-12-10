using QuizBuilder.Api.Data;
using QuizBuilder.Api.Models;
using QuizBuilder.Api.Security;

namespace QuizBuilder.Api.Academy;

public static class AcademyRegistration
{
    public static IServiceCollection AddAcademy(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<AcademyAccess>();
        services.AddScoped<AcademyWrites>();
        services.AddScoped<CourseService>();
        services.AddScoped<ExamService>();
        services.AddScoped<ComplianceService>();
        return services;
    }
}

public sealed class AcademyAccess(IHttpContextAccessor accessor, AppDbContext db)
{
    public async Task<User> CurrentAsync() =>
        await IntranetUser.CurrentAsync(accessor.HttpContext!, db)
        ?? throw new AcademyFailure(401, "Selecciona un usuario válido de la intranet.");

    public async Task<int> EmployeeIdAsync()
    {
        var user = await CurrentAsync();
        if (user.Role != "Colaborador")
            throw new AcademyFailure(403, "El curso está disponible para colaboradores.");
        return user.Id;
    }
}
