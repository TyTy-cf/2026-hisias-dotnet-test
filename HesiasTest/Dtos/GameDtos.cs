using System.ComponentModel.DataAnnotations;

namespace HesiasTest.Dtos;


public record GameSummaryDto(long Id, string Name, string? Slug, string Genre, DateOnly PublishedAt);

public record GameDetailDto(
    long Id,
    string Name,
    string? Slug,
    string Description,
    string Image,
    DateOnly PublishedAt,
    string Genre,
    string Publisher,
    string Classification,
    string BusinessModel,
    IReadOnlyList<string> Platforms,
    double? AverageRating,
    int ReviewCount);

public record GameWriteRequest(
    [Required, MaxLength(255)] string Name,
    [Required] string Description,
    [Required, MaxLength(255)] string Image,
    DateOnly PublishedAt,
    long GenreId,
    long PublisherId,
    long ClassificationId,
    long BusinessModelId,
    long ModeratorId,
    [Required] IReadOnlyList<long> PlatformIds);
