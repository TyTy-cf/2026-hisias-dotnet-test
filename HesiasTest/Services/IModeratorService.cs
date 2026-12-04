using HesiasTest.Dtos;

namespace HesiasTest.Services;

public interface IModeratorService
{
    Task<IReadOnlyList<ModeratorDto>> GetAllAsync(CancellationToken ct = default);
    Task<ModeratorDto> GetByIdAsync(long id, CancellationToken ct = default);
}
