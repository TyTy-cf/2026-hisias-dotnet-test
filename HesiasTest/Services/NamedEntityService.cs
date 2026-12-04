using HesiasTest.Data;
using HesiasTest.Dtos;
using HesiasTest.Entities;
using HesiasTest.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HesiasTest.Services;

public class NamedEntityService<T>(AppDbContext db) : INamedEntityService<T> where T : NamedEntity, new()
{
    private DbSet<T> Set => db.Set<T>();

    public async Task<IReadOnlyList<NamedEntityDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await Set.AsNoTracking()
            .OrderBy(e => e.Name)
            .Select(e => new NamedEntityDto(e.Id, e.Name, e.Slug, e.Games.Count))
            .ToListAsync(ct);
    }

    public async Task<NamedEntityDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        return await Set.AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new NamedEntityDto(e.Id, e.Name, e.Slug, e.Games.Count))
            .FirstOrDefaultAsync(ct)
            ?? throw NotFound(id);
    }

    public async Task<NamedEntityDto> CreateAsync(NamedEntityRequest request, CancellationToken ct = default)
    {
        var entity = new T();
        await ApplyAsync(entity, request, ct);

        Set.Add(entity);
        await db.SaveChangesAsync(ct);

        return new NamedEntityDto(entity.Id, entity.Name, entity.Slug, 0);
    }

    public async Task<NamedEntityDto> UpdateAsync(long id, NamedEntityRequest request, CancellationToken ct = default)
    {
        var entity = await Set.FirstOrDefaultAsync(e => e.Id == id, ct) ?? throw NotFound(id);
        await ApplyAsync(entity, request, ct);

        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var usage = await Set.Where(e => e.Id == id)
            .Select(e => new { e.Id, GameCount = e.Games.Count })
            .FirstOrDefaultAsync(ct)
            ?? throw NotFound(id);

        if (usage.GameCount > 0)
        {
            throw new ConflictException($"Impossible de supprimer : {usage.GameCount} jeu(x) y font référence.");
        }

        await Set.Where(e => e.Id == id).ExecuteDeleteAsync(ct);
    }

    private async Task ApplyAsync(T entity, NamedEntityRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var slug = SlugHelper.Slugify(name);

        if (slug.Length == 0)
        {
            throw new BusinessRuleException("Le nom doit contenir au moins une lettre ou un chiffre.");
        }

        if (await Set.AnyAsync(e => e.Slug == slug && e.Id != entity.Id, ct))
        {
            throw new ConflictException($"Le slug '{slug}' est déjà utilisé.");
        }

        entity.Name = name;
        entity.Slug = slug;
    }

    private static NotFoundException NotFound(long id) =>
        new($"{typeof(T).Name} {id} n'existe pas.");
}
