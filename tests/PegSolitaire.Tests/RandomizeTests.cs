using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Randomizing the state of the board during a game.
/// </summary>
public class RandomizeTests
{
    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void Randomize_KeepsPegCountAndUsesOnlyHoles(BoardType type)
    {
        var game = new ManualGame(BoardFactory.Create(type, 7), new Random(1));
        Move first = game.Board.GetAllValidMoves()[0];
        game.TryMove(first.FromRow, first.FromCol, first.ToRow, first.ToCol);
        int pegs = game.Board.PegCount;
        int holes = game.Board.HoleCount;

        Assert.True(game.Randomize());

        Assert.Equal(pegs, game.Board.PegCount);
        Assert.Equal(holes, game.Board.HoleCount);
    }

    [Fact]
    public void Randomize_ChangesThePositionOfPegs()
    {
        var game = new ManualGame(new EnglishBoard(7), new Random(2));
        BoardSetup.PlacePegsOnly(game.Board, (2, 2), (2, 3), (3, 3), (4, 4), (0, 3));
        string before = game.Board.ToStateString();

        game.Randomize();

        Assert.NotEqual(before, game.Board.ToStateString());
    }

    [Fact]
    public void Randomize_LeavesAValidMoveWhenPossible()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            var game = new ManualGame(new EnglishBoard(7), new Random(seed));
            BoardSetup.PlacePegsOnly(game.Board, (2, 3), (3, 3), (4, 0), (6, 4));

            game.Randomize();

            Assert.False(game.IsGameOver);
        }
    }

    [Fact]
    public void Randomize_RaisesRandomized()
    {
        var game = new ManualGame(new DiamondBoard(7), new Random(3));
        bool raised = false;
        game.Randomized += (_, _) => raised = true;

        game.Randomize();

        Assert.True(raised);
    }

    [Fact]
    public void Randomize_AfterGameOver_DoesNothing()
    {
        var game = new ManualGame(new EnglishBoard(7), new Random(4));
        BoardSetup.PlacePegsOnly(game.Board, (0, 2), (6, 4));
        string before = game.Board.ToStateString();

        Assert.False(game.Randomize());
        Assert.Equal(before, game.Board.ToStateString());
    }

    [Fact]
    public void ManualGame_CanContinueAfterRandomize()
    {
        var game = new ManualGame(new HexagonBoard(7), new Random(5));
        game.Randomize();

        Move move = game.Board.GetAllValidMoves()[0];

        Assert.True(game.TryMove(move.FromRow, move.FromCol, move.ToRow, move.ToCol));
    }

    [Fact]
    public void AutomatedGame_CanBeRandomizedAndFinish()
    {
        var game = new AutomatedGame(new EnglishBoard(7), new Random(6));
        for (int i = 0; i < 5; i++) game.MakeAutoMove();

        game.Randomize();
        game.PlayToEnd();

        Assert.True(game.IsGameOver);
    }
}
