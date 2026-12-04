using HesiasTest.Dtos;
using HesiasTest.Exceptions;
using HesiasTest.Services;
using HesiasTest.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace HesiasTest.Tests.Unit;

public sealed class ReviewServiceTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 6, 1, 10, 30, 0, TimeSpan.Zero);

    private readonly SqliteTestDatabase _database = new();
    private readonly FakeTimeProvider _clock = new(Now);
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    private ReviewService CreateService() => new(_database.CreateContext(), _clock);

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task CreateAsync_SavesReviewWithCurrentDate()
    {
        var request = new CreateReviewRequest(TestData.GamerBobId, 12, "Pas mal du tout");

        var result = await CreateService().CreateAsync(TestData.DoomId, request, _ct);

        Assert.Equal("bob", result.GamerNickname);
        Assert.Equal(Now.UtcDateTime, result.CreatedAt);
        Assert.False(result.IsModerated);

        await using var db = _database.CreateContext();
        var saved = await db.Reviews.SingleAsync(r => r.Id == result.Id, _ct);
        Assert.Equal(12, saved.Rating);
        Assert.Equal(TestData.DoomId, saved.GameId);
    }

    [Theory]
    [InlineData(-1f)]
    [InlineData(21f)]
    public async Task CreateAsync_Throws_WhenRatingIsOutOfRange(float rating)
    {
        var request = new CreateReviewRequest(TestData.GamerBobId, rating, "Note invalide");

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => CreateService().CreateAsync(TestData.DoomId, request, _ct));
    }

    [Fact]
    public async Task CreateAsync_Throws_WhenGameDoesNotExist()
    {
        var request = new CreateReviewRequest(TestData.GamerBobId, 10, "Jeu inconnu");

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().CreateAsync(gameId: 999, request, _ct));

        Assert.Contains("999", exception.Message);
    }

    [Fact]
    public async Task CreateAsync_Throws_WhenUserIsAModeratorAndNotAGamer()
    {
        var request = new CreateReviewRequest(TestData.ModeratorId, 10, "Je suis modérateur");

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().CreateAsync(TestData.DoomId, request, _ct));
    }

    [Fact]
    public async Task CreateAsync_Throws_WhenGamerAlreadyReviewedTheGame()
    {
        var request = new CreateReviewRequest(TestData.GamerAliceId, 10, "Deuxième avis");

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => CreateService().CreateAsync(TestData.ZeldaId, request, _ct));
    }

    [Fact]
    public async Task ModerateAsync_SetsModeratorAndDate()
    {
        var result = await CreateService().ModerateAsync(TestData.ZeldaPendingReviewByBobId, TestData.ModeratorId, _ct);

        Assert.True(result.IsModerated);

        await using var db = _database.CreateContext();
        var saved = await db.Reviews.SingleAsync(r => r.Id == TestData.ZeldaPendingReviewByBobId, _ct);
        Assert.Equal(TestData.ModeratorId, saved.ModeratorId);
        Assert.Equal(Now.UtcDateTime, saved.ModeratedAt);
    }

    [Fact]
    public async Task ModerateAsync_Throws_WhenReviewIsAlreadyModerated()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => CreateService().ModerateAsync(TestData.ZeldaReviewByAliceId, TestData.ModeratorId, _ct));
    }

    [Fact]
    public async Task GetForGameAsync_CanFilterOnlyModeratedReviews()
    {
        var all = await CreateService().GetForGameAsync(TestData.ZeldaId, onlyModerated: false, _ct);
        var moderated = await CreateService().GetForGameAsync(TestData.ZeldaId, onlyModerated: true, _ct);

        Assert.Equal(2, all.Count);
        var single = Assert.Single(moderated);
        Assert.Equal("alice", single.GamerNickname);
    }
}
