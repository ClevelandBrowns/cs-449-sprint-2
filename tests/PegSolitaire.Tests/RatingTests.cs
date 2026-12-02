using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Sprint 3: the rating depends on the number of pegs left when play ends.
/// </summary>
public class RatingTests
{
    [Theory]
    [InlineData(1, Rating.Outstanding)]
    [InlineData(2, Rating.VeryGood)]
    [InlineData(3, Rating.Good)]
    [InlineData(4, Rating.Average)]
    [InlineData(10, Rating.Average)]
    public void FromPegsLeft_ReturnsExpectedRating(int pegsLeft, Rating expected)
    {
        Assert.Equal(expected, RatingExtensions.FromPegsLeft(pegsLeft));
    }

    [Theory]
    [InlineData(Rating.Outstanding, "Outstanding")]
    [InlineData(Rating.VeryGood, "Very Good")]
    [InlineData(Rating.Good, "Good")]
    [InlineData(Rating.Average, "Average")]
    public void ToDisplayString_ReturnsReadableName(Rating rating, string expected)
    {
        Assert.Equal(expected, rating.ToDisplayString());
    }

    [Fact]
    public void GameEndingWithTwoIsolatedPegs_IsRatedVeryGood()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.Diamond, 7));
        BoardSetup.PlacePegsOnly(game.Board, (0, 3), (6, 3));

        Assert.True(game.IsGameOver);
        Assert.Equal(Rating.VeryGood, game.Rating);
    }

    [Fact]
    public void GameEndingWithFourIsolatedPegs_IsRatedAverage()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.Hexagon, 7));
        BoardSetup.PlacePegsOnly(game.Board, (0, 3), (0, 6), (6, 0), (6, 3));

        Assert.True(game.IsGameOver);
        Assert.Equal(Rating.Average, game.Rating);
    }
}
