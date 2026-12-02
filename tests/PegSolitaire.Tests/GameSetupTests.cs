using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Choosing the game mode, board type and size, and setting up a new game.
/// </summary>
public class GameSetupTests
{
    [Theory]
    [InlineData(GameMode.Manual, typeof(ManualGame))]
    [InlineData(GameMode.Automated, typeof(AutomatedGame))]
    public void Create_MakesGameOfChosenMode(GameMode mode, Type expectedClass)
    {
        SolitaireGame game = GameFactory.Create(mode, BoardType.English, 7);

        Assert.IsType(expectedClass, game);
        Assert.Equal(mode, game.Mode);
    }

    [Theory]
    [InlineData(BoardType.English, typeof(EnglishBoard))]
    [InlineData(BoardType.Hexagon, typeof(HexagonBoard))]
    [InlineData(BoardType.Diamond, typeof(DiamondBoard))]
    public void Create_UsesChosenBoardTypeAndSize(BoardType type, Type expectedBoard)
    {
        SolitaireGame game = GameFactory.Create(GameMode.Manual, type, 9);

        Assert.IsType(expectedBoard, game.Board);
        Assert.Equal(9, game.Board.Size);
    }

    [Theory]
    [InlineData(GameMode.Manual)]
    [InlineData(GameMode.Automated)]
    public void NewGame_StartsWithCenterEmptyAndNoMoves(GameMode mode)
    {
        SolitaireGame game = GameFactory.Create(mode, BoardType.Diamond, 7);

        Assert.Equal(0, game.MoveCount);
        Assert.Equal(CellState.Empty, game.Board.GetCell(3, 3));
        Assert.Equal(game.Board.HoleCount - 1, game.Board.PegCount);
        Assert.False(game.IsGameOver);
        Assert.Null(game.Rating);
    }

    [Fact]
    public void Create_InvalidSize_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => GameFactory.Create(GameMode.Automated, BoardType.Hexagon, 6));
    }
}
