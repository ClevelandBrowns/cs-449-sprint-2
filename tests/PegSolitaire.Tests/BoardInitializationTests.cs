using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Sprint 2: a new game starts with every hole filled except the center, for each board type.
/// </summary>
public class BoardInitializationTests
{
    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void NewBoard_CenterHoleIsEmpty(BoardType type)
    {
        Board board = BoardFactory.Create(type, 7);

        Assert.Equal(CellState.Empty, board.GetCell(board.Center, board.Center));
    }

    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void NewBoard_EveryOtherHoleHasAPeg(BoardType type)
    {
        Board board = BoardFactory.Create(type, 9);

        for (int row = 0; row < board.Size; row++)
        {
            for (int col = 0; col < board.Size; col++)
            {
                bool isCenter = row == board.Center && col == board.Center;
                if (board.IsValidPosition(row, col) && !isCenter)
                    Assert.Equal(CellState.Peg, board.GetCell(row, col));
            }
        }
    }

    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void NewBoard_PegCountIsOneLessThanHoleCount(BoardType type)
    {
        Board board = BoardFactory.Create(type, 7);

        Assert.Equal(board.HoleCount - 1, board.PegCount);
    }

    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void NewBoard_PositionsOutsideShapeAreInvalid(BoardType type)
    {
        Board board = BoardFactory.Create(type, 7);

        for (int row = 0; row < board.Size; row++)
        {
            for (int col = 0; col < board.Size; col++)
            {
                if (!board.IsValidPosition(row, col))
                    Assert.Equal(CellState.Invalid, board.GetCell(row, col));
            }
        }
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(7, 3)]
    [InlineData(3, 7)]
    public void GetCell_OutsideGrid_ReturnsInvalid(int row, int col)
    {
        Board board = new EnglishBoard(7);

        Assert.Equal(CellState.Invalid, board.GetCell(row, col));
        Assert.False(board.IsValidPosition(row, col));
    }

    [Fact]
    public void Initialize_RestoresStartingState()
    {
        Board board = new DiamondBoard(7);
        int startingPegs = board.PegCount;

        board.Initialize();

        Assert.Equal(startingPegs, board.PegCount);
        Assert.Equal(CellState.Empty, board.GetCell(board.Center, board.Center));
    }
}
