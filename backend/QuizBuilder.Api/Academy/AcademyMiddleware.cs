using QuizBuilder.Api.Quizzes;

namespace QuizBuilder.Api.Academy;

public sealed class AcademyFailure(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
    public static AcademyFailure CourseMissing() => new(404, "Curso no encontrado.");
    public static AcademyFailure ProgressRequired() => new(422, "Completa las lecciones anteriores para continuar.");
    public static AcademyFailure AttemptClosed() => new(409, "El curso ya está aprobado o se agotaron los intentos.");
}

public sealed class AcademyMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api/academy/v1"))
        {
            await next(context);
            return;
        }

        var module = context.Request.Headers["X-Intranet-Module"];
        if (module.Count != 1 || module[0] != "academy")
        {
            await WriteError(context, 400, "Se requiere el encabezado X-Intranet-Module con el valor academy.");
            return;
        }

        try
        {
            await next(context);
        }
        catch (AcademyFailure error)
        {
            await WriteError(context, error.Status, error.Message);
        }
        catch (QuizValidationException error)
        {
            await WriteError(context, 422, error.Message);
        }
    }

    private static Task WriteError(HttpContext context, int status, string message)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { message });
    }
}
