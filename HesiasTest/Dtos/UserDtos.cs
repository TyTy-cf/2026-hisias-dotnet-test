using System.ComponentModel.DataAnnotations;

namespace HesiasTest.Dtos;

public record GamerSummaryDto(long Id, string Nickname, string Email);

public record GamerDetailDto(
    long Id,
    string Nickname,
    string Email,
    DateOnly? BirthAt,
    int? Age,
    int ReviewCount,
    double? AverageRatingGiven);

public record RegisterGamerRequest(
    [Required, EmailAddress, MaxLength(255)] string Email,
    [Required, MinLength(3), MaxLength(30)] string Nickname,
    [Required, MinLength(8), MaxLength(100)] string Password,
    DateOnly? BirthAt);

public record ModeratorDto(long Id, string Nickname, string Email, string? PhoneNumber, int ModeratedReviewCount);
