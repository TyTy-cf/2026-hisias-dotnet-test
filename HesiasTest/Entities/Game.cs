namespace HesiasTest.Entities;

public class Game
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Image { get; set; }
    public DateOnly PublishedAt { get; set; }
    public string? Slug { get; set; }

    public long BusinessModelId { get; set; }
    public BusinessModel BusinessModel { get; set; } = null!;

    public long ClassificationId { get; set; }
    public Classification Classification { get; set; } = null!;

    public long GenreId { get; set; }
    public Genre Genre { get; set; } = null!;

    public long PublisherId { get; set; }
    public Publisher Publisher { get; set; } = null!;

    public long ModeratorId { get; set; }
    public Moderator Moderator { get; set; } = null!;

    public ICollection<Platform> Platforms { get; set; } = new List<Platform>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
