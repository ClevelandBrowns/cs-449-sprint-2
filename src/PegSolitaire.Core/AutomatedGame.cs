namespace PegSolitaire.Core;

/// <summary>
/// A game in which the computer plays. Each turn it picks one of the valid moves at
/// random (nothing is hard-coded), so every automated game can play out differently.
/// </summary>
public class AutomatedGame : SolitaireGame
{
    /// <summary>Starts an automated game on the given board.</summary>
    public AutomatedGame(Board board, Random? random = null) : base(board, random) { }

    /// <summary>
    /// The computer takes over an existing game (for example a manual game in progress)
    /// from its current position.
    /// </summary>
    public AutomatedGame(SolitaireGame takeOverFrom, Random? random = null)
        : base(takeOverFrom, random) { }

    public override GameMode Mode => GameMode.Automated;

    /// <summary>
    /// Makes one random valid move. Returns the move made, or null if the game is over.
    /// </summary>
    public Move? MakeAutoMove()
    {
        if (IsGameOver) return null;

        IReadOnlyList<Move> moves = Board.GetAllValidMoves();
        Move move = moves[Random.Next(moves.Count)];
        PerformMove(move);
        return move;
    }

    /// <summary>Keeps making moves until the game is over. Returns the number of moves made.</summary>
    public int PlayToEnd()
    {
        int moves = 0;
        while (MakeAutoMove() != null) moves++;
        return moves;
    }
}
