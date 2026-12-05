using Mechanic.Shared.Contracts;
using MechanicAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MechanicAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientController(IClientService clientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ClientDto>>> GetAll() =>
        Ok(await clientService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        var client = await clientService.GetByIdAsync(id);
        return client is null ? NotFound() : Ok(client);
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(UpsertClientRequest request)
    {
        var created = await clientService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpsertClientRequest request)
    {
        await clientService.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await clientService.DeleteAsync(id);
        return NoContent();
    }
}