using HesiasTest.Data;
using HesiasTest.Dtos;
using HesiasTest.Entities;
using HesiasTest.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HesiasTest.Services;

public class GameService(AppDbContext db) : IGameService
{
    public async Task<IReadOnlyList<GameSummaryDto>> GetAllAsync(string? genreSlug, CancellationToken ct = default)
    {
        var query = db.Games.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(genreSlug))
        {
            query = query.Where(g => g.Genre.Slug == genreSlug);
        }

        return await query
            .OrderBy(g => g.Name)
            .Select(g => new GameSummaryDto(g.Id, g.Name, g.Slug, g.Genre.Name, g.PublishedAt))
            .ToListAsync(ct);
    }

    public async Task<GameDetailDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var game = await db.Games
            .AsNoTracking()
            .Include(g => g.Genre)
            .Include(g => g.Publisher)
            .Include(g => g.Classification)
            .Include(g => g.BusinessModel)
            .Include(g => g.Platforms)
            .Include(g => g.Reviews)
            .AsSplitQuery()
            .FirstOrDefaultAsync(g => g.Id == id, ct)
            ?? throw new NotFoundException($"Le jeu {id} n'existe pas.");

        return new GameDetailDto(
            game.Id,
            game.Name,
            game.Slug,
            game.Description,
            game.Image,
            game.PublishedAt,
            game.Genre.Name,
            game.Publisher.Name,
            game.Classification.Name,
            game.BusinessModel.Name,
            game.Platforms.Select(p => p.Name).OrderBy(n => n).ToList(),
            RatingCalculator.AverageOfModerated(game.Reviews),
            game.Reviews.Count);
    }

    public async Task<GameDetailDto> CreateAsync(GameWriteRequest request, CancellationToken ct = default)
    {
        var game = new Game { Name = string.Empty, Description = string.Empty, Image = string.Empty };
        await ApplyAsync(game, request, ct);

        db.Games.Add(game);
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(game.Id, ct);
    }

    public async Task<GameDetailDto> UpdateAsync(long id, GameWriteRequest request, CancellationToken ct = default)
    {
        var game = await db.Games.Include(g => g.Platforms).FirstOrDefaultAsync(g => g.Id == id, ct)
            ?? throw new NotFoundException($"Le jeu {id} n'existe pas.");

        await ApplyAsync(game, request, ct);
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var game = await db.Games.Include(g => g.Platforms).FirstOrDefaultAsync(g => g.Id == id, ct)
            ?? throw new NotFoundException($"Le jeu {id} n'existe pas.");

        var reviewCount = await db.Reviews.CountAsync(r => r.GameId == id, ct);
        if (reviewCount > 0)
        {
            throw new ConflictException($"Impossible de supprimer un jeu qui a {reviewCount} avis.");
        }

        game.Platforms.Clear();
        db.Games.Remove(game);
        await db.SaveChangesAsync(ct);
    }

    private async Task ApplyAsync(Game game, GameWriteRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        var slug = SlugHelper.Slugify(name);

        if (slug.Length == 0)
        {
            throw new BusinessRuleException("Le nom doit contenir au moins une lettre ou un chiffre.");
        }

        var platforms = await ValidateReferencesAsync(request, ct);

        if (await db.Games.AnyAsync(g => g.Slug == slug && g.Id != game.Id, ct))
        {
            throw new ConflictException($"Un jeu avec le slug '{slug}' existe déjà.");
        }

        game.Name = name;
        game.Slug = slug;
        game.Description = request.Description.Trim();
        game.Image = request.Image.Trim();
        game.PublishedAt = request.PublishedAt;
        game.GenreId = request.GenreId;
        game.PublisherId = request.PublisherId;
        game.ClassificationId = request.ClassificationId;
        game.BusinessModelId = request.BusinessModelId;
        game.ModeratorId = request.ModeratorId;

        game.Platforms.Clear();
        foreach (var platform in platforms)
        {
            game.Platforms.Add(platform);
        }
    }

    private async Task<List<Platform>> ValidateReferencesAsync(GameWriteRequest request, CancellationToken ct)
    {
        var errors = new List<string>();

        if (!await db.Genres.AnyAsync(e => e.Id == request.GenreId, ct))
        {
            errors.Add($"Genre {request.GenreId} introuvable.");
        }

        if (!await db.Publishers.AnyAsync(e => e.Id == request.PublisherId, ct))
        {
            errors.Add($"Éditeur {request.PublisherId} introuvable.");
        }

        if (!await db.Classifications.AnyAsync(e => e.Id == request.ClassificationId, ct))
        {
            errors.Add($"Classification {request.ClassificationId} introuvable.");
        }

        if (!await db.BusinessModels.AnyAsync(e => e.Id == request.BusinessModelId, ct))
        {
            errors.Add($"Modèle économique {request.BusinessModelId} introuvable.");
        }

        if (!await db.Moderators.AnyAsync(e => e.Id == request.ModeratorId, ct))
        {
            errors.Add($"Modérateur {request.ModeratorId} introuvable.");
        }

        var platformIds = request.PlatformIds.Distinct().ToList();
        var platforms = await db.Platforms.Where(p => platformIds.Contains(p.Id)).ToListAsync(ct);

        if (platformIds.Count == 0)
        {
            errors.Add("Au moins une plateforme est requise.");
        }

        var missingPlatforms = platformIds.Except(platforms.Select(p => p.Id)).ToList();
        if (missingPlatforms.Count > 0)
        {
            errors.Add($"Plateforme(s) introuvable(s) : {string.Join(", ", missingPlatforms)}.");
        }

        if (errors.Count > 0)
        {
            throw new BusinessRuleException(string.Join(" ", errors));
        }

        return platforms;
    }
}
