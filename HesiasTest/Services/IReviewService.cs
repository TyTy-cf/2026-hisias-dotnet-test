using HesiasTest.Dtos;

namespace HesiasTest.Services;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetForGameAsync(long gameId, bool onlyModerated, CancellationToken ct = default);
    Task<ReviewDto> CreateAsync(long gameId, CreateReviewRequest request, CancellationToken ct = default);
    Task<ReviewDto> ModerateAsync(long reviewId, long moderatorId, CancellationToken ct = default);
    Task<IReadOnlyList<ReviewDto>> GetForGamerAsync(long gamerId, CancellationToken ct = default);
    Task<PagedResult<ReviewDto>> GetPendingAsync(int page, int pageSize, CancellationToken ct = default);
    Task DeleteAsync(long reviewId, CancellationToken ct = default);
}
