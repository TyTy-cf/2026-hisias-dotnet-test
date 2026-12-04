using HesiasTest.Dtos;
using HesiasTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace HesiasTest.Controllers;

[ApiController]
[Route("api/moderators")]
public class ModeratorsController(IModeratorService moderatorService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ModeratorDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await moderatorService.GetAllAsync(ct));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ModeratorDto>> GetById(long id, CancellationToken ct)
    {
        return Ok(await moderatorService.GetByIdAsync(id, ct));
    }
}
