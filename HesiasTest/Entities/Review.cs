namespace HesiasTest.Entities;

public class Review
{
    public const float MinRating = 0f;
    public const float MaxRating = 20f;

    public long Id { get; set; }
    public required string Description { get; set; }
    public float Rating { get; set; }
    public DateTime? CreatedAt { get; set; }

    public DateTime? ModeratedAt { get; set; }

    public long GameId { get; set; }
    public Game Game { get; set; } = null!;

    public long GamerId { get; set; }
    public Gamer Gamer { get; set; } = null!;

    public long? ModeratorId { get; set; }
    public Moderator? Moderator { get; set; }

    public bool IsModerated => ModeratedAt is not null;
}
