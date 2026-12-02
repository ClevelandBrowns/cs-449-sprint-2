using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// Sprint 3: a valid move jumps a peg over an adjacent peg into an empty hole two
/// positions away. Square boards allow orthogonal and diagonal jumps; the hexagon
/// board allows jumps toward its six neighbors.
/// </summary>
public class MoveValidationTests
{
    [Fact]
    public void EnglishBoard_StartPosition_HasFourValidMoves()
    {
        // Diagonal jumps into the center start from cut-away corners, so only the
        // four orthogonal jumps are possible (the red arrows in the sample GUI).
        var board = new EnglishBoard(7);

        var moves = board.GetAllValidMoves();

        Assert.Equal(4, moves.Count);
        Assert.Contains(new Move(1, 3, 3, 3), moves);
        Assert.Contains(new Move(5, 3, 3, 3), moves);
        Assert.Contains(new Move(3, 1, 3, 3), moves);
        Assert.Contains(new Move(3, 5, 3, 3), moves);
    }

    [Fact]
    public void ApplyMove_MovesPegAndRemovesJumpedPeg()
    {
        var board = new EnglishBoard(7);

        board.ApplyMove(new Move(1, 3, 3, 3));

        Assert.Equal(CellState.Empty, board.GetCell(1, 3));
        Assert.Equal(CellState.Empty, board.GetCell(2, 3));
        Assert.Equal(CellState.Peg, board.GetCell(3, 3));
        Assert.Equal(31, board.PegCount);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(1, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 1)]
    [InlineData(-1, -1)]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 1)]
    public void SquareBoard_AllowsOrthogonalAndDiagonalJumps(int dRow, int dCol)
    {
        var board = new DiamondBoard(9);
        int c = board.Center;
        BoardSetup.PlacePegsOnly(board, (c, c), (c + dRow, c + dCol));

        Assert.True(board.IsValidMove(new Move(c, c, c + 2 * dRow, c + 2 * dCol)));
    }

    [Theory]
    [InlineData(0, -1)]
    [InlineData(0, 1)]
    [InlineData(-1, 0)]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]
    public void HexagonBoard_AllowsJumpsTowardSixNeighbors(int dRow, int dCol)
    {
        var board = new HexagonBoard(7);
        int c = board.Center;
        BoardSetup.PlacePegsOnly(board, (c, c), (c + dRow, c + dCol));

        Assert.True(board.IsValidMove(new Move(c, c, c + 2 * dRow, c + 2 * dCol)));
    }

    [Theory]
    [InlineData(-1, -1)]
    [InlineData(1, 1)]
    public void HexagonBoard_RejectsNonNeighborDirections(int dRow, int dCol)
    {
        // Size 9 so that both the jumped hole and the landing hole are on the board:
        // the move is rejected only because of its direction.
        var board = new HexagonBoard(9);
        int c = board.Center;
        BoardSetup.PlacePegsOnly(board, (c, c), (c + dRow, c + dCol));

        Assert.False(board.IsValidMove(new Move(c, c, c + 2 * dRow, c + 2 * dCol)));
    }

    [Fact]
    public void Move_WithoutPegToJumpOver_IsInvalid()
    {
        var board = new EnglishBoard(7);
        BoardSetup.PlacePegsOnly(board, (3, 1));

        Assert.False(board.IsValidMove(new Move(3, 1, 3, 3)));
    }

    [Fact]
    public void Move_IntoOccupiedHole_IsInvalid()
    {
        var board = new EnglishBoard(7);   // (3,5) is occupied at the start

        Assert.False(board.IsValidMove(new Move(3, 3, 3, 5)));
    }

    [Fact]
    public void Move_FromEmptyHole_IsInvalid()
    {
        var board = new EnglishBoard(7);   // center (3,3) is empty at the start

        Assert.False(board.IsValidMove(new Move(3, 3, 1, 3)));
    }

    [Theory]
    [InlineData(3, 1, 3, 2)]   // one hole away
    [InlineData(3, 0, 3, 3)]   // three holes away
    [InlineData(1, 3, 3, 4)]   // knight-like jump
    public void Move_NotExactlyTwoHolesInADirection_IsInvalid(int fr, int fc, int tr, int tc)
    {
        var board = new EnglishBoard(7);

        Assert.False(board.IsValidMove(new Move(fr, fc, tr, tc)));
    }

    [Fact]
    public void Move_LandingOutsideTheBoard_IsInvalid()
    {
        var board = new EnglishBoard(7);
        BoardSetup.PlacePegsOnly(board, (3, 2), (2, 1), (1, 2), (0, 2));

        // Landing in a cut-away corner is not allowed.
        Assert.False(board.IsValidMove(new Move(3, 2, 1, 0)));
        // Landing beyond the edge of the grid is not allowed.
        Assert.False(board.IsValidMove(new Move(1, 2, -1, 2)));
    }

    [Fact]
    public void ApplyMove_InvalidMove_ThrowsAndLeavesBoardUnchanged()
    {
        var board = new EnglishBoard(7);
        int pegsBefore = board.PegCount;

        Assert.Throws<InvalidOperationException>(() => board.ApplyMove(new Move(3, 3, 1, 3)));
        Assert.Equal(pegsBefore, board.PegCount);
    }

    [Fact]
    public void GetValidMovesFrom_ReturnsOnlyThatPegsMoves()
    {
        var board = new EnglishBoard(7);

        var moves = board.GetValidMovesFrom(1, 3);

        Assert.Single(moves);
        Assert.Equal(new Move(1, 3, 3, 3), moves[0]);
        Assert.Empty(board.GetValidMovesFrom(0, 3));
    }
}
