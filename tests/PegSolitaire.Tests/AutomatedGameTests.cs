using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// The automated game mode: the computer makes random valid moves until the game is over.
/// </summary>
public class AutomatedGameTests
{
    [Fact]
    public void MakeAutoMove_MakesAValidMove()
    {
        var game = new AutomatedGame(new EnglishBoard(7), new Random(1));
        var validBefore = game.Board.GetAllValidMoves();

        Move? move = game.MakeAutoMove();

        Assert.NotNull(move);
        Assert.Contains(move!.Value, validBefore);
        Assert.Equal(1, game.MoveCount);
        Assert.Equal(31, game.Board.PegCount);
        Assert.Equal(CellState.Peg, game.Board.GetCell(move.Value.ToRow, move.Value.ToCol));
    }

    [Fact]
    public void MakeAutoMove_RaisesMoveMade()
    {
        var game = new AutomatedGame(new DiamondBoard(7), new Random(2));
        Move? reported = null;
        game.MoveMade += (_, m) => reported = m;

        Move? made = game.MakeAutoMove();

        Assert.Equal(made, reported);
    }

    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void PlayToEnd_ReachesGameOverWithRating(BoardType type)
    {
        var game = new AutomatedGame(BoardFactory.Create(type, 7), new Random(3));
        int startPegs = game.Board.PegCount;
        bool gameOverRaised = false;
        game.GameOver += (_, _) => gameOverRaised = true;

        int moves = game.PlayToEnd();

        Assert.True(game.IsGameOver);
        Assert.True(gameOverRaised);
        Assert.NotNull(game.Rating);
        Assert.Equal(startPegs - moves, game.Board.PegCount);   // each move removes one peg
        Assert.Equal(moves, game.MoveCount);
    }

    [Fact]
    public void MakeAutoMove_WhenGameOver_ReturnsNull()
    {
        var game = new AutomatedGame(new EnglishBoard(7), new Random(4));
        BoardSetup.PlacePegsOnly(game.Board, (3, 3));

        Assert.Null(game.MakeAutoMove());
        Assert.Equal(0, game.MoveCount);
    }

    [Fact]
    public void MovesAreRandomized_NotHardCoded()
    {
        // Different random seeds should not all produce the same game.
        var finalBoards = new HashSet<string>();
        for (int seed = 0; seed < 10; seed++)
        {
            var game = new AutomatedGame(new EnglishBoard(7), new Random(seed));
            game.PlayToEnd();
            finalBoards.Add(game.Board.ToStateString());
        }

        Assert.True(finalBoards.Count > 1);
    }

    [Fact]
    public void SameSeed_GivesSameGame()
    {
        var a = new AutomatedGame(new HexagonBoard(7), new Random(42));
        var b = new AutomatedGame(new HexagonBoard(7), new Random(42));

        a.PlayToEnd();
        b.PlayToEnd();

        Assert.Equal(a.Board.ToStateString(), b.Board.ToStateString());
    }

    [Fact]
    public void ComputerCanTakeOverAManualGame()
    {
        var manual = new ManualGame(new EnglishBoard(7));
        manual.TryMove(1, 3, 3, 3);

        var automated = new AutomatedGame(manual, new Random(5));

        Assert.Same(manual.Board, automated.Board);
        Assert.Equal(1, automated.MoveCount);
        Assert.Equal(GameMode.Automated, automated.Mode);

        automated.PlayToEnd();
        Assert.True(automated.IsGameOver);
    }
}
