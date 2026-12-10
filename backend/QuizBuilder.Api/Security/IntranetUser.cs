using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Security;

public static class IntranetUser
{
    public static async Task<User?> CurrentAsync(HttpContext context, AppDbContext db)
    {
        var id = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (context.User.Identity?.IsAuthenticated != true)
        {
            var environment = context.RequestServices.GetRequiredService<IHostEnvironment>();
            if (!environment.IsDevelopment()) return null;

            var header = context.Request.Headers["X-User-Id"];
            id = header.Count == 1 ? header[0] : null;
        }

        if (!int.TryParse(id, out var userId) || userId < 1) return null;
        return await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == userId);
    }
}
