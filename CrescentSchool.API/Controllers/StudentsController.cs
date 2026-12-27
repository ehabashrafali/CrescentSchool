using CrescentSchool.BLL.Interfaces;
using CrescentSchool.DAL.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CrescentSchool.API.Controllers;

[ApiController]
[Route("api/students")]
//[Authorize(Roles = nameof(Roles.Admin) + "," + nameof(Roles.Student) + "," + nameof(Roles.Instructor))]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> GetStudentsByIds([FromBody] List<Guid> studentIds, CancellationToken cancellationToken)
    {
        var result = await studentService.GetStudentsAsync(studentIds, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:guid}")]
    public async Task<IActionResult> CreateMonthlyReport([FromRoute] Guid id, [FromBody] CreateMonthlyReportDto studentMonthlyReportDto)
    {
        await studentService.AddMonthlyReport(id, studentMonthlyReportDto);
        return Ok();
    }

    [HttpPut("edit-report/{id:guid}")]
    public async Task<IActionResult> UpdateMonthlyReport([FromRoute] Guid id,
        [FromBody] MonthlyReportViewDto updateReportDto, CancellationToken cancellationToken)
    {
        updateReportDto.StudentId = id;
        var result = await studentService.UpdateReportAsync(updateReportDto, cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMonthlyReports([FromQuery] Guid id, CancellationToken cancellationToken)
    {
        var result = await studentService.GetMonthlyReportsAsync(id, cancellationToken);
        return Ok(result);
    }


    [HttpGet("monthly-report")]
    public async Task<IActionResult> GetCurrentMonthReports(CancellationToken cancellationToken = default)
    {
        var result = await studentService.GetCurrentMonthReports(cancellationToken);
        return Ok(result);
    }

    [HttpGet("monthly-report/{id:guid}")]
    public async Task<IActionResult> GetCurrentMonthReport([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var result = await studentService.GetCurrentMonthReport(id, cancellationToken);
        return Ok(result);
    }

    [HttpPut("deactivate/{id:guid}")]
    public async Task<IActionResult> Deactivate([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await studentService.DeactivateStudentAsync(id, cancellationToken);
        return Ok();
    }

    [HttpPut("activate/{id:guid}")]
    public async Task<IActionResult> Activate([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await studentService.ActivateStudentAsync(id, cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStudent([FromRoute] Guid id, [FromBody] UpdateStudentDto updateStudentDto, CancellationToken cancellationToken)
    {
        await studentService.UpdateStudentAsync(id, updateStudentDto, cancellationToken);
        return Ok();
    }
    [HttpGet("GetStudent/{id:guid}")]
    public async Task<IActionResult> GetStudentById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await studentService.GetStudentByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpGet("parent/{parentId:guid}")]
    public async Task<IActionResult> GetStudentsByParentId([FromRoute] Guid parentId, CancellationToken cancellationToken)
    {
        var result = await studentService.GetStudentsByParentIdAsync(parentId, cancellationToken);
        return Ok(result);
    }

    [HttpPost("create-student")]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto createStudentDto, CancellationToken cancellationToken)
    {
        var result = await studentService.CreateStudentAsync(createStudentDto, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("delete-student/{id:guid}")]
    public async Task<IActionResult> DeleteStudent(Guid id, CancellationToken cancellationToken)
    {
        await studentService.DeleteStudentAsync(id, cancellationToken);
        return Ok();
    }
}
