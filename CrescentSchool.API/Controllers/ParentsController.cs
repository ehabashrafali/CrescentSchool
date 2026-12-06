using CrescentSchool.BLL.Interfaces;
using CrescentSchool.DAL.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace CrescentSchool.API.Controllers;

[ApiController]
[Route("api/parents")]
public class ParentsController(IParentService parentService) : ControllerBase
{
    [HttpDelete("delete-parent/{id:guid}")]
    public async Task<IActionResult> DeleteParent(Guid id, CancellationToken cancellationToken)
    {
        await parentService.DeleteParentAsync(id, cancellationToken);
        return Ok();
    }

    [HttpPost("create-parent")]
    public async Task<IActionResult> CreateParent([FromBody] CreateParentDto createParentDto, CancellationToken cancellationToken)
    {
        var result = await parentService.CreateParentAsync(createParentDto, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetParentById(Guid id, CancellationToken cancellationToken)
    {
        var result = await parentService.GetParentByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateParent(Guid id, [FromBody] UpdateParentDto updateParentDto, CancellationToken cancellationToken)
    {
        var result = await parentService.UpdateParentAsync(id, updateParentDto, cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetParents(CancellationToken cancellationToken)
    {
        var result = await parentService.GetParentsAsync(cancellationToken);
        return Ok(result);
    }
}
