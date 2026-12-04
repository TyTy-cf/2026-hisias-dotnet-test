using System.ComponentModel.DataAnnotations;

namespace HesiasTest.Dtos;

public record ReviewDto(
    long Id,
    long GameId,
    string GamerNickname,
    float Rating,
    string Description,
    DateTime? CreatedAt,
    bool IsModerated);

public record CreateReviewRequest(
    [Required] long GamerId,
    [Range(0, 20)] float Rating,
    [Required, MinLength(10)] string Description);

public record ModerateReviewRequest([Required] long ModeratorId);
