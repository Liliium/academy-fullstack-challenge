using Microsoft.EntityFrameworkCore;
using QuizBuilder.Api.Data;
using QuizBuilder.Api.Models;

namespace QuizBuilder.Api.Academy;

public sealed class ComplianceService(AppDbContext db, CourseService courses)
{
    public async Task<ComplianceReport> ReportAsync(User viewer, int? branchId)
    {
        var employees = VisibleEmployees(viewer, branchId);
        var employeeCount = await employees.CountAsync();
        var assignments =
            from employee in employees
            from course in courses.AvailableCourses
            select new
            {
                UserId = employee.Id, employee.FullName, employee.BranchId, BranchName = employee.Branch!.Name,
                CourseId = course.Id, course.Title,
                Passed = db.Certificates.Any(c => c.CourseId == course.Id && c.UserId == employee.Id),
                Started = course.Lessons.Any(l => l.Completions.Any(p => p.UserId == employee.Id)),
                AttemptCount = db.CourseAttempts.Count(a => a.CourseId == course.Id && a.UserId == employee.Id),
                Score = db.CourseAttempts.Where(a => a.CourseId == course.Id && a.UserId == employee.Id)
                    .OrderByDescending(a => a.Number)
                    .Select(a => (double?)(100.0 * a.Submission.CorrectAnswers / a.Submission.TotalQuestions)).FirstOrDefault()
            };
        var data = await assignments.OrderBy(r => r.FullName).ThenBy(r => r.Title).ThenBy(r => r.CourseId).ToListAsync();
        var rows = data.Select(r => new ComplianceRow(r.UserId, r.FullName, r.BranchId, r.BranchName, r.CourseId,
            r.Title, Status(r.Passed, r.AttemptCount, r.Started), Round(r.Score))).ToList();
        var completion = rows.Count == 0 ? 0 : Math.Round(100d * data.Count(r => r.Passed) / rows.Count, 2);
        return new ComplianceReport(employeeCount, completion, Round(rows.Average(r => r.Score)), rows);
    }

    private IQueryable<User> VisibleEmployees(User viewer, int? branchId)
    {
        if (viewer.Role == "GerenteSucursal")
        {
            if (branchId.HasValue && branchId != viewer.BranchId)
                throw new AcademyFailure(403, "Solo puedes consultar tu sucursal.");
            branchId = viewer.BranchId;
        }
        else if (viewer.Role != "AdminCorporativo")
            throw new AcademyFailure(403, "El panel requiere permisos gerenciales.");

        var employees = db.Users.AsNoTracking().Where(u => u.Role == "Colaborador");
        return branchId.HasValue ? employees.Where(u => u.BranchId == branchId.Value) : employees;
    }

    private static string Status(bool passed, int attempts, bool started)
    {
        if (passed) return "Aprobado";
        if (attempts >= CourseAttempt.Limit) return "Reprobado";
        return started || attempts > 0 ? "En progreso" : "Pendiente";
    }

    private static double? Round(double? value) => value.HasValue ? Math.Round(value.Value, 2) : null;
}
