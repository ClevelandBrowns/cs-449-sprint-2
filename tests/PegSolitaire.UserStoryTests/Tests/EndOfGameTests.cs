using PegSolitaire.Core;

namespace PegSolitaire.UserStoryTests;

/// <summary>
/// User story: Checking the end of game.
/// The game ends exactly when no valid move remains; the GameOver event is raised once,
/// a rating based on the pegs left is given, and no further moves are possible.
/// </summary>
public class EndOfGameTests
{
    [Fact]
    public void GameEnds_WhenNoValidMovesRemain_AndIsRated()
    {
        foreach (BoardType type in Enum.GetValues<BoardType>())
        {
            // Seeded so the test always plays the same game.
            var game = new AutomatedGame(BoardFactory.Create(type, 7), new Random(2025));
            int gameOverEvents = 0;
            game.GameOver += (_, _) => gameOverEvents++;
            string what = $"{type} 7 game";

            while (!game.IsGameOver)
            {
                Assert.True(game.Board.HasValidMove(), $"{what} ended early although moves remain");
                Assert.True(game.MakeAutoMove() != null, $"{what} could not make a move");
            }

            Assert.False(game.Board.HasValidMove(), $"{what} is over but a valid move remains");
            Assert.Equal(1, gameOverEvents);
            Assert.Equal(RatingExtensions.FromPegsLeft(game.Board.PegCount), game.Rating);
            Assert.True(game.MakeAutoMove() == null, $"{what} allowed a move after game over");
            Assert.Equal(1, gameOverEvents);
        }
    }
}
