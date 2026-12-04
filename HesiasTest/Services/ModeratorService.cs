using HesiasTest.Data;
using HesiasTest.Dtos;
using HesiasTest.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HesiasTest.Services;

public class ModeratorService(AppDbContext db) : IModeratorService
{
    public async Task<IReadOnlyList<ModeratorDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await Project(db.Moderators.AsNoTracking().OrderBy(m => m.Nickname)).ToListAsync(ct);
    }

    public async Task<ModeratorDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        return await Project(db.Moderators.AsNoTracking().Where(m => m.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Le modérateur {id} n'existe pas.");
    }

    private IQueryable<ModeratorDto> Project(IQueryable<Entities.Moderator> query) =>
        query.Select(m => new ModeratorDto(
            m.Id,
            m.Nickname,
            m.Email,
            m.PhoneNumber,
            db.Reviews.Count(r => r.ModeratorId == m.Id)));
}
