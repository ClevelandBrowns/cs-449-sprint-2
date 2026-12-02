using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Sprint 3: playing a complete manual game - making moves, detecting the end of the
/// game, and rating the player.
/// </summary>
public class ManualGameTests
{
    [Fact]
    public void TryMove_ValidMove_UpdatesBoardAndMoveCount()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.English, 7));
        Move? reported = null;
        game.MoveMade += (_, m) => reported = m;

        bool moved = game.TryMove(1, 3, 3, 3);

        Assert.True(moved);
        Assert.Equal(1, game.MoveCount);
        Assert.Equal(31, game.Board.PegCount);
        Assert.Equal(new Move(1, 3, 3, 3), reported);
    }

    [Fact]
    public void TryMove_InvalidMove_ReturnsFalseAndChangesNothing()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.English, 7));

        bool moved = game.TryMove(0, 3, 2, 3);   // lands on a peg

        Assert.False(moved);
        Assert.Equal(0, game.MoveCount);
        Assert.Equal(32, game.Board.PegCount);
    }

    [Fact]
    public void NewManualGame_IsNotOver_AndHasNoRating()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.Hexagon, 7));

        Assert.False(game.IsGameOver);
        Assert.Null(game.Rating);
    }

    [Fact]
    public void LastMove_LeavingOnePeg_EndsGameAsOutstanding()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.English, 7));
        BoardSetup.PlacePegsOnly(game.Board, (3, 1), (3, 2));
        bool gameOverRaised = false;
        game.GameOver += (_, _) => gameOverRaised = true;

        Assert.True(game.TryMove(3, 1, 3, 3));

        Assert.True(gameOverRaised);
        Assert.True(game.IsGameOver);
        Assert.Equal(1, game.Board.PegCount);
        Assert.Equal(Rating.Outstanding, game.Rating);
    }

    [Fact]
    public void Game_EndsWhenNoMovesRemain_EvenWithSeveralPegs()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.English, 7));
        // Three isolated pegs: none has a neighbor to jump over.
        BoardSetup.PlacePegsOnly(game.Board, (0, 2), (3, 3), (6, 4));

        Assert.True(game.IsGameOver);
        Assert.Equal(Rating.Good, game.Rating);
    }

    [Fact]
    public void TryMove_AfterGameOver_IsRejected()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.English, 7));
        BoardSetup.PlacePegsOnly(game.Board, (0, 2), (6, 4));

        Assert.False(game.TryMove(0, 2, 2, 2));
        Assert.Empty(game.GetValidMovesFrom(0, 2));
    }

    [Fact]
    public void GameOver_IsNotRaised_WhileMovesRemain()
    {
        var game = new ManualGame(BoardFactory.Create(BoardType.English, 7));
        bool gameOverRaised = false;
        game.GameOver += (_, _) => gameOverRaised = true;

        game.TryMove(1, 3, 3, 3);

        Assert.False(gameOverRaised);
        Assert.False(game.IsGameOver);
    }

    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void PlayingFirstAvailableMoves_AlwaysReachesGameOver(BoardType type)
    {
        var game = new ManualGame(BoardFactory.Create(type, 7));
        int maxMoves = game.Board.PegCount - 1;   // each move removes one peg

        while (!game.IsGameOver)
        {
            Move move = game.Board.GetAllValidMoves()[0];
            Assert.True(game.TryMove(move.FromRow, move.FromCol, move.ToRow, move.ToCol));
            Assert.True(game.MoveCount <= maxMoves);
        }

        Assert.Equal(game.Board.HoleCount - 1 - game.MoveCount, game.Board.PegCount);
        Assert.NotNull(game.Rating);
    }
}
