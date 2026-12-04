namespace HesiasTest.Entities;

public abstract class NamedEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public ICollection<Game> Games { get; set; } = new List<Game>();
}
