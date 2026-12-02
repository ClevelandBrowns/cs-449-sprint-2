using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Sprint 2: the board size must be an odd number within the allowed range.
/// </summary>
public class BoardSizeTests
{
    [Theory]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(15)]
    public void IsValidSize_OddSizeInRange_ReturnsTrue(int size)
    {
        Assert.True(Board.IsValidSize(size));
    }

    [Theory]
    [InlineData(3)]    // too small
    [InlineData(6)]    // even: no single center hole
    [InlineData(8)]
    [InlineData(17)]   // too large
    [InlineData(0)]
    [InlineData(-7)]
    public void IsValidSize_InvalidSize_ReturnsFalse(int size)
    {
        Assert.False(Board.IsValidSize(size));
    }

    [Theory]
    [InlineData(BoardType.English, 6)]
    [InlineData(BoardType.Hexagon, 3)]
    [InlineData(BoardType.Diamond, 17)]
    public void Create_InvalidSize_Throws(BoardType type, int size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BoardFactory.Create(type, size));
    }

    [Theory]
    [InlineData(BoardType.English, 9)]
    [InlineData(BoardType.Hexagon, 11)]
    [InlineData(BoardType.Diamond, 5)]
    public void Create_ValidSize_SetsSizeAndCenter(BoardType type, int size)
    {
        Board board = BoardFactory.Create(type, size);

        Assert.Equal(size, board.Size);
        Assert.Equal(size / 2, board.Center);
    }
}
