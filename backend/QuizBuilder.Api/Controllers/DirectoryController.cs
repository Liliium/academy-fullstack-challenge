using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Security;

namespace QuizBuilder.Api.Controllers;

[ApiController]
[Route("api/directory")]
public class DirectoryController(AppDbContext db, IHostEnvironment environment) : ControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var directory = db.Users.AsNoTracking();
        if (!environment.IsDevelopment())
        {
            var current = await IntranetUser.CurrentAsync(HttpContext, db);
            if (current is null) return Unauthorized();
            directory = directory.Where(u => u.Id == current.Id);
        }
        var users = await directory.OrderBy(u => u.Id)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.Role,
                u.BranchId,
                BranchName = u.Branch != null ? u.Branch.Name : string.Empty
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("branches")]
    public async Task<IActionResult> GetBranches()
    {
        var directory = db.Branches.AsNoTracking().Where(b => b.IsActive);
        if (!environment.IsDevelopment())
        {
            var current = await IntranetUser.CurrentAsync(HttpContext, db);
            if (current is null) return Unauthorized();
            if (current.Role != "AdminCorporativo") directory = directory.Where(b => b.Id == current.BranchId);
        }
        var branches = await directory.OrderBy(b => b.Id)
            .ToListAsync();

        return Ok(branches);
    }
}
