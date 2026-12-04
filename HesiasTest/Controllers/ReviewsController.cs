using HesiasTest.Dtos;
using HesiasTest.Services;
using Microsoft.AspNetCore.Mvc;

namespace HesiasTest.Controllers;

[ApiController]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    [HttpGet("api/games/{gameId:long}/reviews")]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetForGame(long gameId, [FromQuery] bool onlyModerated, CancellationToken ct)
    {
        return Ok(await reviewService.GetForGameAsync(gameId, onlyModerated, ct));
    }

    [HttpPost("api/games/{gameId:long}/reviews")]
    public async Task<ActionResult<ReviewDto>> Create(long gameId, CreateReviewRequest request, CancellationToken ct)
    {
        var review = await reviewService.CreateAsync(gameId, request, ct);
        return CreatedAtAction(nameof(GetForGame), new { gameId }, review);
    }

    [HttpPost("api/reviews/{reviewId:long}/moderate")]
    public async Task<ActionResult<ReviewDto>> Moderate(long reviewId, ModerateReviewRequest request, CancellationToken ct)
    {
        return Ok(await reviewService.ModerateAsync(reviewId, request.ModeratorId, ct));
    }

    [HttpGet("api/reviews/pending")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetPending(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await reviewService.GetPendingAsync(page, pageSize, ct));
    }

    [HttpDelete("api/reviews/{reviewId:long}")]
    public async Task<IActionResult> Delete(long reviewId, CancellationToken ct)
    {
        await reviewService.DeleteAsync(reviewId, ct);
        return NoContent();
    }
}
