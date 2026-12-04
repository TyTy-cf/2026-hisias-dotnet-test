using HesiasTest.Dtos;
using HesiasTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace HesiasTest.Controllers;

[ApiController]
[Route("api/gamers")]
public class GamersController(IGamerService gamerService, IReviewService reviewService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GamerSummaryDto>>> Search(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await gamerService.SearchAsync(search, page, pageSize, ct));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<GamerDetailDto>> GetById(long id, CancellationToken ct)
    {
        return Ok(await gamerService.GetByIdAsync(id, ct));
    }

    [HttpGet("{id:long}/reviews")]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetReviews(long id, CancellationToken ct)
    {
        return Ok(await reviewService.GetForGamerAsync(id, ct));
    }

    [HttpPost]
    public async Task<ActionResult<GamerDetailDto>> Register(RegisterGamerRequest request, CancellationToken ct)
    {
        var gamer = await gamerService.RegisterAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = gamer.Id }, gamer);
    }
}
