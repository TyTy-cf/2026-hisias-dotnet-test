namespace HesiasTest.Entities;

public abstract class User
{
    public long Id { get; set; }
    public required string Email { get; set; }
    public required string Nickname { get; set; }
    public required string Password { get; set; }
    public string? Uuid { get; set; }
}

public class Gamer : User
{
    public DateOnly? BirthAt { get; set; }
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

public class Moderator : User
{
    public string? PhoneNumber { get; set; }
}
