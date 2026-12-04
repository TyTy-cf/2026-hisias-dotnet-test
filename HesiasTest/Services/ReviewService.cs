using HesiasTest.Data;
using HesiasTest.Dtos;
using HesiasTest.Entities;
using HesiasTest.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HesiasTest.Services;

public class ReviewService(AppDbContext db, TimeProvider timeProvider) : IReviewService
{
    public async Task<IReadOnlyList<ReviewDto>> GetForGameAsync(long gameId, bool onlyModerated, CancellationToken ct = default)
    {
        if (!await db.Games.AnyAsync(g => g.Id == gameId, ct))
        {
            throw new NotFoundException($"Le jeu {gameId} n'existe pas.");
        }

        var query = db.Reviews.AsNoTracking().Where(r => r.GameId == gameId);
        if (onlyModerated)
        {
            query = query.Where(r => r.ModeratedAt != null);
        }

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Id, r.GameId, r.Gamer.Nickname, r.Rating, r.Description, r.CreatedAt, r.ModeratedAt != null))
            .ToListAsync(ct);
    }

    public async Task<ReviewDto> CreateAsync(long gameId, CreateReviewRequest request, CancellationToken ct = default)
    {
        if (!RatingCalculator.IsValidRating(request.Rating))
        {
            throw new BusinessRuleException($"La note doit être comprise entre {Review.MinRating} et {Review.MaxRating}.");
        }

        if (!await db.Games.AnyAsync(g => g.Id == gameId, ct))
        {
            throw new NotFoundException($"Le jeu {gameId} n'existe pas.");
        }

        var gamer = await db.Gamers.FirstOrDefaultAsync(g => g.Id == request.GamerId, ct)
            ?? throw new NotFoundException($"Le joueur {request.GamerId} n'existe pas.");

        if (await db.Reviews.AnyAsync(r => r.GameId == gameId && r.GamerId == gamer.Id, ct))
        {
            throw new BusinessRuleException("Ce joueur a déjà laissé un avis sur ce jeu.");
        }

        var review = new Review
        {
            GameId = gameId,
            GamerId = gamer.Id,
            Rating = request.Rating,
            Description = request.Description.Trim(),
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime,
        };

        db.Reviews.Add(review);
        await db.SaveChangesAsync(ct);

        return ToDto(review, gamer.Nickname);
    }

    public async Task<ReviewDto> ModerateAsync(long reviewId, long moderatorId, CancellationToken ct = default)
    {
        var review = await db.Reviews.Include(r => r.Gamer).FirstOrDefaultAsync(r => r.Id == reviewId, ct)
            ?? throw new NotFoundException($"L'avis {reviewId} n'existe pas.");

        if (!await db.Moderators.AnyAsync(m => m.Id == moderatorId, ct))
        {
            throw new NotFoundException($"Le modérateur {moderatorId} n'existe pas.");
        }

        if (review.IsModerated)
        {
            throw new BusinessRuleException("Cet avis a déjà été modéré.");
        }

        review.ModeratorId = moderatorId;
        review.ModeratedAt = timeProvider.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(ct);

        return ToDto(review, review.Gamer.Nickname);
    }

    public async Task<IReadOnlyList<ReviewDto>> GetForGamerAsync(long gamerId, CancellationToken ct = default)
    {
        if (!await db.Gamers.AnyAsync(g => g.Id == gamerId, ct))
        {
            throw new NotFoundException($"Le joueur {gamerId} n'existe pas.");
        }

        return await db.Reviews.AsNoTracking()
            .Where(r => r.GamerId == gamerId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto(r.Id, r.GameId, r.Gamer.Nickname, r.Rating, r.Description, r.CreatedAt, r.ModeratedAt != null))
            .ToListAsync(ct);
    }

    public async Task<PagedResult<ReviewDto>> GetPendingAsync(int page, int pageSize, CancellationToken ct = default)
    {
        return await db.Reviews.AsNoTracking()
            .Where(r => r.ModeratedAt == null)
            .OrderBy(r => r.CreatedAt)
            .ThenBy(r => r.Id)
            .Select(r => new ReviewDto(r.Id, r.GameId, r.Gamer.Nickname, r.Rating, r.Description, r.CreatedAt, false))
            .ToPagedResultAsync(page, pageSize, ct);
    }

    public async Task DeleteAsync(long reviewId, CancellationToken ct = default)
    {
        var deleted = await db.Reviews.Where(r => r.Id == reviewId).ExecuteDeleteAsync(ct);
        if (deleted == 0)
        {
            throw new NotFoundException($"L'avis {reviewId} n'existe pas.");
        }
    }

    private static ReviewDto ToDto(Review r, string nickname) =>
        new(r.Id, r.GameId, nickname, r.Rating, r.Description, r.CreatedAt, r.IsModerated);
}
