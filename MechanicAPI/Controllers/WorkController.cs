using Mechanic.Shared.Contracts;
using MechanicAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MechanicAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class WorkController(IWorkService workService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<WorkDto>>> GetAll() =>
        Ok(await workService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkDto>> GetById(int id)
    {
        var work = await workService.GetByIdAsync(id);
        return work is null ? NotFound() : Ok(work);
    }

    [HttpPost]
    public async Task<ActionResult<WorkDto>> Create(CreateWorkRequest request)
    {
        var created = await workService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateWorkRequest request)
    {
        await workService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await workService.DeleteAsync(id);
        return NoContent();
    }
}