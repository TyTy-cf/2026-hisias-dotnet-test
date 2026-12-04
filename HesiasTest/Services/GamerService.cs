using HesiasTest.Data;
using HesiasTest.Dtos;
using HesiasTest.Entities;
using HesiasTest.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HesiasTest.Services;

public class GamerService(AppDbContext db, IPasswordHasher passwordHasher, TimeProvider timeProvider) : IGamerService
{
    private DateOnly Today => DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

    public async Task<PagedResult<GamerSummaryDto>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var query = db.Gamers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(g => g.Nickname.ToLower().Contains(term) || g.Email.ToLower().Contains(term));
        }

        return await query
            .OrderBy(g => g.Nickname)
            .Select(g => new GamerSummaryDto(g.Id, g.Nickname, g.Email))
            .ToPagedResultAsync(page, pageSize, ct);
    }

    public async Task<GamerDetailDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var gamer = await db.Gamers.AsNoTracking()
            .Where(g => g.Id == id)
            .Select(g => new
            {
                g.Id,
                g.Nickname,
                g.Email,
                g.BirthAt,
                ReviewCount = g.Reviews.Count,
                Average = g.Reviews.Average(r => (double?)r.Rating),
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException($"Le joueur {id} n'existe pas.");

        return new GamerDetailDto(
            gamer.Id,
            gamer.Nickname,
            gamer.Email,
            gamer.BirthAt,
            gamer.BirthAt is { } birth ? AgeCalculator.AgeAt(birth, Today) : null,
            gamer.ReviewCount,
            gamer.Average is { } avg ? Math.Round(avg, 1, MidpointRounding.AwayFromZero) : null);
    }

    public async Task<GamerDetailDto> RegisterAsync(RegisterGamerRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var nickname = request.Nickname.Trim();

        if (request.BirthAt is { } birthAt)
        {
            if (birthAt > Today)
            {
                throw new BusinessRuleException("La date de naissance ne peut pas être dans le futur.");
            }

            if (AgeCalculator.AgeAt(birthAt, Today) < AgeCalculator.MinimumAge)
            {
                throw new BusinessRuleException($"Il faut avoir au moins {AgeCalculator.MinimumAge} ans pour s'inscrire.");
            }
        }

        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            throw new ConflictException("Cette adresse email est déjà utilisée.");
        }

        if (await db.Users.AnyAsync(u => u.Nickname == nickname, ct))
        {
            throw new ConflictException("Ce pseudo est déjà utilisé.");
        }

        var gamer = new Gamer
        {
            Email = email,
            Nickname = nickname,
            Password = passwordHasher.Hash(request.Password),
            Uuid = Guid.NewGuid().ToString(),
            BirthAt = request.BirthAt,
        };

        db.Gamers.Add(gamer);
        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(gamer.Id, ct);
    }
}
