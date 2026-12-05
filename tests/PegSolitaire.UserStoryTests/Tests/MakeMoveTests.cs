using PegSolitaire.Core;

namespace PegSolitaire.UserStoryTests;

/// <summary>
/// User story: Making a move.
/// A valid jump moves the peg into the empty hole and removes the jumped peg;
/// an invalid move is refused and leaves the board unchanged.
/// </summary>
public class MakeMoveTests
{
    [Fact]
    public void ValidMove_JumpsAndRemovesPeg_InvalidMoveIsRefused()
    {
        var game = (ManualGame)GameFactory.Create(GameMode.Manual, BoardType.English, 7);
        Board board = game.Board;
        int pegsBefore = board.PegCount;

        // Invalid: (0,3) -> (2,3) lands on a hole that already has a peg.
        string stateBefore = board.ToStateString();
        Assert.False(game.TryMove(0, 3, 2, 3), "Move onto an occupied hole should be refused");
        Assert.Equal(stateBefore, board.ToStateString());
        Assert.Equal(0, game.MoveCount);

        // Valid: (1,3) jumps over (2,3) into the empty center (3,3).
        Assert.True(game.TryMove(1, 3, 3, 3), "Jump (1,3) -> (3,3) should be accepted");
        Assert.Equal(CellState.Empty, board.GetCell(1, 3));
        Assert.Equal(CellState.Empty, board.GetCell(2, 3));
        Assert.Equal(CellState.Peg, board.GetCell(3, 3));
        Assert.Equal(pegsBefore - 1, board.PegCount);
        Assert.Equal(1, game.MoveCount);
    }
}
