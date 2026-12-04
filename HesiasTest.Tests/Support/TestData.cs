using HesiasTest.Data;
using HesiasTest.Entities;

namespace HesiasTest.Tests.Support;

public static class TestData
{
    public const long ModeratorId = 1;
    public const long GamerAliceId = 10;
    public const long GamerBobId = 11;
    public const long ZeldaId = 100;
    public const long DoomId = 101;
    public const long ZeldaReviewByAliceId = 1000;
    public const long ZeldaPendingReviewByBobId = 1001;

    public static readonly DateTime SeedDate = new(2025, 1, 15, 12, 0, 0, DateTimeKind.Utc);

    public static void Seed(AppDbContext db)
    {
        var adventure = new Genre { Id = 1, Name = "Aventure", Slug = "aventure" };
        var fps = new Genre { Id = 2, Name = "FPS", Slug = "fps" };
        var nintendo = new Publisher { Id = 1, Name = "Nintendo", Slug = "nintendo" };
        var pegi12 = new Classification { Id = 1, Name = "PEGI 12", Slug = "pegi-12" };
        var payToPlay = new BusinessModel { Id = 1, Name = "Pay-to-Play", Slug = "pay-to-play" };
        var pc = new Platform { Id = 1, Name = "PC", Slug = "pc" };
        var switchPlatform = new Platform { Id = 2, Name = "Switch", Slug = "switch" };

        var moderator = new Moderator
        {
            Id = ModeratorId, Email = "modo@test.fr", Nickname = "modo", Password = "x", PhoneNumber = "0600000000",
        };
        var alice = new Gamer
        {
            Id = GamerAliceId, Email = "alice@test.fr", Nickname = "alice", Password = "x", BirthAt = new DateOnly(1995, 5, 1),
        };
        var bob = new Gamer
        {
            Id = GamerBobId, Email = "bob@test.fr", Nickname = "bob", Password = "x",
        };

        var zelda = new Game
        {
            Id = ZeldaId, Name = "Zelda", Slug = "zelda", Description = "Un jeu d'aventure", Image = "zelda.png",
            PublishedAt = new DateOnly(2017, 3, 3), Genre = adventure, Publisher = nintendo,
            Classification = pegi12, BusinessModel = payToPlay, Moderator = moderator,
            Platforms = { switchPlatform },
        };
        var doom = new Game
        {
            Id = DoomId, Name = "Doom", Slug = "doom", Description = "Un FPS nerveux", Image = "doom.png",
            PublishedAt = new DateOnly(2016, 5, 13), Genre = fps, Publisher = nintendo,
            Classification = pegi12, BusinessModel = payToPlay, Moderator = moderator,
            Platforms = { pc, switchPlatform },
        };

        db.AddRange(moderator, alice, bob, zelda, doom);
        db.Reviews.AddRange(
            new Review
            {
                Id = ZeldaReviewByAliceId, Game = zelda, Gamer = alice, Rating = 18, Description = "Chef d'oeuvre",
                CreatedAt = SeedDate, ModeratedAt = SeedDate, Moderator = moderator,
            },
            new Review
            {
                Id = ZeldaPendingReviewByBobId, Game = zelda, Gamer = bob, Rating = 4, Description = "Pas mon style",
                CreatedAt = SeedDate,
            });

        db.SaveChanges();
        db.ChangeTracker.Clear();
    }
}
