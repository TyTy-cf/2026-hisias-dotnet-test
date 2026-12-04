using System.Net;
using System.Net.Http.Json;
using HesiasTest.Dtos;
using HesiasTest.Tests.Support;
using Microsoft.AspNetCore.Mvc;

namespace HesiasTest.Tests.Functional;

public class ReviewsApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    public ReviewsApiTests(ApiFactory factory)
    {
        factory.ResetDatabase();
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostReview_Returns201_AndReviewIsListedAfterwards()
    {
        var request = new CreateReviewRequest(TestData.GamerBobId, 16, "Très bon FPS, je recommande");

        var response = await _client.PostAsJsonAsync($"/api/games/{TestData.DoomId}/reviews", request, _ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ReviewDto>(_ct);
        Assert.Equal("bob", created!.GamerNickname);

        var reviews = await _client.GetFromJsonAsync<List<ReviewDto>>($"/api/games/{TestData.DoomId}/reviews", _ct);
        Assert.Contains(reviews!, r => r.Id == created.Id);
    }

    [Fact]
    public async Task PostReview_Returns400WithValidationErrors_WhenBodyIsInvalid()
    {
        var request = new CreateReviewRequest(TestData.GamerBobId, 42, "court");

        var response = await _client.PostAsJsonAsync($"/api/games/{TestData.DoomId}/reviews", request, _ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(_ct);
        Assert.Contains("Rating", problem!.Errors.Keys);
        Assert.Contains("Description", problem.Errors.Keys);
    }

    [Fact]
    public async Task PostReview_Returns400_WhenGamerAlreadyReviewedTheGame()
    {
        var request = new CreateReviewRequest(TestData.GamerAliceId, 10, "J'ai changé d'avis");

        var response = await _client.PostAsJsonAsync($"/api/games/{TestData.ZeldaId}/reviews", request, _ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(_ct);
        Assert.Equal("Ce joueur a déjà laissé un avis sur ce jeu.", problem!.Detail);
    }

    [Fact]
    public async Task ModerateReview_ChangesAverageRatingOfTheGame()
    {
        var before = await _client.GetFromJsonAsync<GameDetailDto>($"/api/games/{TestData.ZeldaId}", _ct);

        var response = await _client.PostAsJsonAsync(
            $"/api/reviews/{TestData.ZeldaPendingReviewByBobId}/moderate",
            new ModerateReviewRequest(TestData.ModeratorId),
            _ct);

        response.EnsureSuccessStatusCode();
        var after = await _client.GetFromJsonAsync<GameDetailDto>($"/api/games/{TestData.ZeldaId}", _ct);
        Assert.Equal(18, before!.AverageRating);
        Assert.Equal(11, after!.AverageRating);
    }
}
