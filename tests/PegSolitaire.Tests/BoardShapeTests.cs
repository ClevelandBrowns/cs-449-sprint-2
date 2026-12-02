using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Sprint 2: each board type has the right shape and number of holes for its size.
/// </summary>
public class BoardShapeTests
{
    [Theory]
    [InlineData(5, 21)]
    [InlineData(7, 33)]   // standard English board
    [InlineData(9, 45)]
    public void EnglishBoard_HasExpectedHoleCount(int size, int holes)
    {
        Assert.Equal(holes, new EnglishBoard(size).HoleCount);
    }

    [Fact]
    public void EnglishBoard_Size7_CornersAreCutAway()
    {
        var board = new EnglishBoard(7);

        Assert.False(board.IsValidPosition(0, 0));
        Assert.False(board.IsValidPosition(1, 1));
        Assert.False(board.IsValidPosition(0, 6));
        Assert.False(board.IsValidPosition(6, 0));
        Assert.False(board.IsValidPosition(6, 6));
        Assert.True(board.IsValidPosition(0, 2));
        Assert.True(board.IsValidPosition(2, 0));
        Assert.True(board.IsValidPosition(3, 6));
    }

    [Theory]
    [InlineData(5, 13)]
    [InlineData(7, 25)]
    [InlineData(9, 41)]   // classic 41-hole diamond
    public void DiamondBoard_HasExpectedHoleCount(int size, int holes)
    {
        Assert.Equal(holes, new DiamondBoard(size).HoleCount);
    }

    [Fact]
    public void DiamondBoard_Size7_TipsAreValidAndCornersAreNot()
    {
        var board = new DiamondBoard(7);

        Assert.True(board.IsValidPosition(0, 3));
        Assert.True(board.IsValidPosition(3, 0));
        Assert.True(board.IsValidPosition(6, 3));
        Assert.True(board.IsValidPosition(3, 6));
        Assert.False(board.IsValidPosition(0, 2));
        Assert.False(board.IsValidPosition(1, 1));
    }

    [Theory]
    [InlineData(5, 19)]
    [InlineData(7, 37)]
    [InlineData(9, 61)]
    public void HexagonBoard_HasExpectedHoleCount(int size, int holes)
    {
        Assert.Equal(holes, new HexagonBoard(size).HoleCount);
    }

    [Fact]
    public void HexagonBoard_Size7_RowWidthsFormAHexagon()
    {
        var board = new HexagonBoard(7);
        int[] expectedRowWidths = { 4, 5, 6, 7, 6, 5, 4 };

        for (int row = 0; row < board.Size; row++)
        {
            int width = Enumerable.Range(0, board.Size).Count(col => board.IsValidPosition(row, col));
            Assert.Equal(expectedRowWidths[row], width);
        }
    }
}
