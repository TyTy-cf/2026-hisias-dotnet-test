using HesiasTest.Controllers;
using HesiasTest.Dtos;
using HesiasTest.Services;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace HesiasTest.Tests.Unit;

public class GamesControllerTests
{
    private readonly IGameService _gameService = Substitute.For<IGameService>();
    private readonly CancellationToken _ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetAll_ReturnsOkWithGamesFromService()
    {
        IReadOnlyList<GameSummaryDto> games =
        [
            new(1, "Doom", "doom", "FPS", new DateOnly(2016, 5, 13)),
        ];
        _gameService.GetAllAsync("fps", Arg.Any<CancellationToken>()).Returns(games);
        var controller = new GamesController(_gameService);

        var response = await controller.GetAll("fps", _ct);

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Same(games, ok.Value);
    }

    [Fact]
    public async Task GetAll_PassesGenreFilterToService()
    {
        _gameService.GetAllAsync(Arg.Any<string?>(), Arg.Any<CancellationToken>()).Returns([]);
        var controller = new GamesController(_gameService);

        await controller.GetAll("rpg", _ct);

        await _gameService.Received(1).GetAllAsync("rpg", Arg.Any<CancellationToken>());
    }
}
