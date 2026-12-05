using PegSolitaire.Core;

namespace PegSolitaire.UserStoryTests;

/// <summary>
/// User story: Start a new game of the chosen board size and type.
/// A new game uses the chosen board, every hole holds a peg except the center,
/// no moves have been made and the game is not over.
/// </summary>
public class StartNewGameTests
{
    [Fact]
    public void NewGame_UsesChosenBoard_AndStartsWithOnlyCenterEmpty()
    {
        foreach (BoardType type in Enum.GetValues<BoardType>())
        {
            SolitaireGame game = GameFactory.Create(GameMode.Manual, type, 7);
            Board board = game.Board;
            string what = $"New {type} 7 game";

            Assert.Equal(type, board.Type);
            Assert.Equal(7, board.Size);
            Assert.Equal(CellState.Empty, board.GetCell(board.Center, board.Center));
            Assert.Equal(board.HoleCount - 1, board.PegCount);
            Assert.Equal(0, game.MoveCount);
            Assert.False(game.IsGameOver, $"{what} should not be over");
            Assert.True(game.Rating == null, $"{what} should have no rating yet");
        }
    }
}
