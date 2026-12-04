using HesiasTest.Dtos;
using HesiasTest.Entities;

namespace HesiasTest.Services;

public interface INamedEntityService<T> where T : NamedEntity
{
    Task<IReadOnlyList<NamedEntityDto>> GetAllAsync(CancellationToken ct = default);
    Task<NamedEntityDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<NamedEntityDto> CreateAsync(NamedEntityRequest request, CancellationToken ct = default);
    Task<NamedEntityDto> UpdateAsync(long id, NamedEntityRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}
