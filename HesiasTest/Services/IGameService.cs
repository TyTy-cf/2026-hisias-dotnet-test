using HesiasTest.Dtos;

namespace HesiasTest.Services;

public interface IGameService
{
    Task<IReadOnlyList<GameSummaryDto>> GetAllAsync(string? genreSlug, CancellationToken ct = default);
    Task<GameDetailDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<GameDetailDto> CreateAsync(GameWriteRequest request, CancellationToken ct = default);
    Task<GameDetailDto> UpdateAsync(long id, GameWriteRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}
