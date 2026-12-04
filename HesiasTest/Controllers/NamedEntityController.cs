using HesiasTest.Dtos;
using HesiasTest.Entities;
using HesiasTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace HesiasTest.Controllers;

[ApiController]
public abstract class NamedEntityController<T>(INamedEntityService<T> service) : ControllerBase where T : NamedEntity
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NamedEntityDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await service.GetAllAsync(ct));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<NamedEntityDto>> GetById(long id, CancellationToken ct)
    {
        return Ok(await service.GetByIdAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<NamedEntityDto>> Create(NamedEntityRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<NamedEntityDto>> Update(long id, NamedEntityRequest request, CancellationToken ct)
    {
        return Ok(await service.UpdateAsync(id, request, ct));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
