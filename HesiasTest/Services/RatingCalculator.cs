using HesiasTest.Entities;

namespace HesiasTest.Services;

public static class RatingCalculator
{
    public static double? AverageOfModerated(IEnumerable<Review> reviews)
    {
        var ratings = reviews.Where(r => r.IsModerated).Select(r => (double)r.Rating).ToList();
        if (ratings.Count == 0)
        {
            return null;
        }

        return Math.Round(ratings.Average(), 1, MidpointRounding.AwayFromZero);
    }

    public static bool IsValidRating(float rating) =>
        rating is >= Review.MinRating and <= Review.MaxRating;
}
