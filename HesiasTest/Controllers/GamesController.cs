using HesiasTest.Dtos;
using HesiasTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace HesiasTest.Controllers;

[ApiController]
[Route("api/games")]
public class GamesController(IGameService gameService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameSummaryDto>>> GetAll([FromQuery] string? genre, CancellationToken ct)
    {
        return Ok(await gameService.GetAllAsync(genre, ct));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<GameDetailDto>> GetById(long id, CancellationToken ct)
    {
        return Ok(await gameService.GetByIdAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<GameDetailDto>> Create(GameWriteRequest request, CancellationToken ct)
    {
        var game = await gameService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = game.Id }, game);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<GameDetailDto>> Update(long id, GameWriteRequest request, CancellationToken ct)
    {
        return Ok(await gameService.UpdateAsync(id, request, ct));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await gameService.DeleteAsync(id, ct);
        return NoContent();
    }
}
