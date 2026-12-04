using System.Net;
using System.Net.Http.Json;
using HesiasTest.Dtos;
using HesiasTest.Tests.Support;

namespace HesiasTest.Tests.Functional;

public class GamesApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    public GamesApiTests(ApiFactory factory)
    {
        factory.ResetDatabase();
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetGames_ReturnsAllGamesSortedByName()
    {
        var games = await _client.GetFromJsonAsync<List<GameSummaryDto>>("/api/games", _ct);

        Assert.NotNull(games);
        Assert.Equal(["Doom", "Zelda"], games.Select(g => g.Name));
    }

    [Fact]
    public async Task GetGames_FiltersByGenreSlug()
    {
        var games = await _client.GetFromJsonAsync<List<GameSummaryDto>>("/api/games?genre=fps", _ct);

        var game = Assert.Single(games!);
        Assert.Equal("Doom", game.Name);
    }

    [Fact]
    public async Task GetGame_ReturnsDetailWithAverageOfModeratedReviews()
    {
        var game = await _client.GetFromJsonAsync<GameDetailDto>($"/api/games/{TestData.ZeldaId}", _ct);

        Assert.NotNull(game);
        Assert.Equal("Zelda", game.Name);
        Assert.Equal("Nintendo", game.Publisher);
        Assert.Equal(["Switch"], game.Platforms);
        Assert.Equal(2, game.ReviewCount);
        Assert.Equal(18, game.AverageRating);
    }

    [Fact]
    public async Task GetGame_Returns404_WhenGameDoesNotExist()
    {
        var response = await _client.GetAsync("/api/games/999", _ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var body = await _client.GetStringAsync("/health", _ct);

        Assert.Equal("Healthy", body);
    }
}
