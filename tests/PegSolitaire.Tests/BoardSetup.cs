using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Helpers for arranging specific board positions in tests.
/// </summary>
internal static class BoardSetup
{
    /// <summary>Empties every hole, then puts pegs only at the given positions.</summary>
    public static void PlacePegsOnly(Board board, params (int Row, int Col)[] pegs)
    {
        for (int row = 0; row < board.Size; row++)
        {
            for (int col = 0; col < board.Size; col++)
            {
                if (board.IsValidPosition(row, col))
                    board.SetCell(row, col, CellState.Empty);
            }
        }

        foreach (var (row, col) in pegs)
            board.SetCell(row, col, CellState.Peg);
    }
}
