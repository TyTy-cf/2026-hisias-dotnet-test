using HesiasTest.Dtos;
using HesiasTest.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HesiasTest.Services;

public static class Pagination
{
    public const int MaxPageSize = 100;

    public static void Validate(int page, int pageSize)
    {
        if (page < 1)
        {
            throw new BusinessRuleException("Le numéro de page doit être supérieur ou égal à 1.");
        }

        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new BusinessRuleException($"La taille de page doit être comprise entre 1 et {MaxPageSize}.");
        }
    }

    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IQueryable<T> query, int page, int pageSize, CancellationToken ct)
    {
        Validate(page, pageSize);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<T>(items, page, pageSize, total);
    }
}
