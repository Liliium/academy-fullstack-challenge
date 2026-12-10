using Microsoft.AspNetCore.Mvc;
using QuizBuilder.Api.Academy;
using QuizBuilder.Api.Quizzes;

namespace QuizBuilder.Api.Controllers;

[ApiController]
[Route("api/academy/v1")]
public sealed class AcademyController(AcademyAccess access, CourseService courses, ExamService exams, ComplianceService compliance)
    : ControllerBase
{
    [HttpGet("courses")]
    public async Task<List<CourseSummary>> Catalog() => await courses.CatalogAsync(await access.EmployeeIdAsync());

    [HttpGet("courses/{courseId:int}")]
    public async Task<CourseDetail> Course(int courseId) =>
        await courses.DetailAsync(courseId, await access.EmployeeIdAsync());

    [HttpPut("courses/{courseId:int}/lessons/{lessonId:int}/complete")]
    public async Task<IActionResult> Complete(int courseId, int lessonId)
    {
        await courses.CompleteAsync(courseId, lessonId, await access.EmployeeIdAsync());
        return NoContent();
    }

    [HttpGet("courses/{courseId:int}/exam")]
    public async Task<QuizDetailDto> Exam(int courseId) => await exams.ExamAsync(courseId, await access.EmployeeIdAsync());

    [HttpPost("courses/{courseId:int}/attempts")]
    public async Task<AttemptResult> Submit(int courseId, [FromBody] SubmitQuizRequest request) =>
        await exams.SubmitAsync(courseId, await access.EmployeeIdAsync(), request.Answers);

    [HttpGet("compliance")]
    public async Task<ComplianceReport> Compliance([FromQuery] int? branchId) =>
        await compliance.ReportAsync(await access.CurrentAsync(), branchId);
}
