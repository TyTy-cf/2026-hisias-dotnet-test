using HesiasTest.Dtos;

namespace HesiasTest.Services;

public interface IGamerService
{
    Task<PagedResult<GamerSummaryDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct = default);
    Task<GamerDetailDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<GamerDetailDto> RegisterAsync(RegisterGamerRequest request, CancellationToken ct = default);
}
