using HesiasTest.Entities;
using HesiasTest.Services;

namespace HesiasTest.Tests.Unit;

public class RatingCalculatorTests
{
    private static Review MakeReview(float rating, bool moderated) => new()
    {
        Description = "test",
        Rating = rating,
        ModeratedAt = moderated ? DateTime.UtcNow : null,
    };

    [Fact]
    public void AverageOfModerated_ReturnsNull_WhenNoReviews()
    {
        var result = RatingCalculator.AverageOfModerated([]);

        Assert.Null(result);
    }

    [Fact]
    public void AverageOfModerated_IgnoresReviewsThatAreNotModerated()
    {
        var reviews = new[]
        {
            MakeReview(10, moderated: true),
            MakeReview(20, moderated: true),
            MakeReview(0, moderated: false),
        };

        var result = RatingCalculator.AverageOfModerated(reviews);

        Assert.Equal(15, result);
    }

    [Fact]
    public void AverageOfModerated_RoundsToOneDecimal()
    {
        var reviews = new[]
        {
            MakeReview(10, moderated: true),
            MakeReview(10, moderated: true),
            MakeReview(11, moderated: true),
        };

        var result = RatingCalculator.AverageOfModerated(reviews);

        Assert.Equal(10.3, result);
    }

    [Theory]
    [InlineData(0f, true)]
    [InlineData(12.5f, true)]
    [InlineData(20f, true)]
    [InlineData(-0.1f, false)]
    [InlineData(20.1f, false)]
    public void IsValidRating_ChecksBounds(float rating, bool expected)
    {
        Assert.Equal(expected, RatingCalculator.IsValidRating(rating));
    }
}
