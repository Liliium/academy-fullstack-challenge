using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;

namespace QuizBuilder.Api.Controllers;

[ApiController]
[Route("api/directory")]
public class DirectoryController : ControllerBase
{
    private readonly AppDbContext _context;

    public DirectoryController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Include(u => u.Branch)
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
        var branches = await _context.Branches
            .Where(b => b.IsActive)
            .ToListAsync();

        return Ok(branches);
    }
}
