namespace PegSolitaire.Core;

/// <summary>
/// What every game of Peg Solitaire has in common, whoever is playing:
/// the board, the move count, applying a move, randomizing the board, detecting the
/// end of the game and rating the result.
///
/// Subclasses add only what differs between the game modes - how a move is chosen:
///   <see cref="ManualGame"/>    a human picks the move (TryMove)
///   <see cref="AutomatedGame"/> the computer picks a random valid move (MakeAutoMove)
/// </summary>
public abstract class SolitaireGame
{
    /// <summary>How many times Randomize reshuffles looking for a position with a move left.</summary>
    private const int MaxRandomizeAttempts = 100;

    protected SolitaireGame(Board board, Random? random)
    {
        Board = board ?? throw new ArgumentNullException(nameof(board));
        Random = random ?? new Random();
    }

    /// <summary>
    /// Continues an existing game in a different mode: same board, same move count.
    /// </summary>
    protected SolitaireGame(SolitaireGame previous, Random? random)
        : this(previous.Board, random ?? previous.Random)
    {
        MoveCount = previous.MoveCount;
    }

    /// <summary>The board being played.</summary>
    public Board Board { get; }

    /// <summary>Who makes the moves in this game.</summary>
    public abstract GameMode Mode { get; }

    /// <summary>Source of randomness for randomizing (and, in subclasses, for choosing moves).</summary>
    protected Random Random { get; }

    /// <summary>Number of moves made so far.</summary>
    public int MoveCount { get; private set; }

    /// <summary>True when no valid move remains (this includes having a single peg left).</summary>
    public bool IsGameOver => !Board.HasValidMove();

    /// <summary>The rating, or null while the game is still in progress.</summary>
    public Rating? Rating => IsGameOver ? RatingExtensions.FromPegsLeft(Board.PegCount) : null;

    /// <summary>Raised after every move.</summary>
    public event EventHandler<Move>? MoveMade;

    /// <summary>Raised after the board has been randomized.</summary>
    public event EventHandler? Randomized;

    /// <summary>Raised once, when the game ends.</summary>
    public event EventHandler? GameOver;

    /// <summary>Valid moves for the peg at (row, col); empty once the game is over.</summary>
    public IReadOnlyList<Move> GetValidMovesFrom(int row, int col) =>
        IsGameOver ? Array.Empty<Move>() : Board.GetValidMovesFrom(row, col);

    /// <summary>
    /// Moves the remaining pegs to random holes, keeping the same number of pegs.
    /// A position with at least one valid move is preferred so play can continue.
    /// Returns false (and does nothing) if the game is already over.
    /// </summary>
    public bool Randomize()
    {
        if (IsGameOver) return false;

        for (int attempt = 0; attempt < MaxRandomizeAttempts; attempt++)
        {
            Board.ShufflePegs(Random);
            if (Board.HasValidMove()) break;
        }

        Randomized?.Invoke(this, EventArgs.Empty);
        if (IsGameOver) GameOver?.Invoke(this, EventArgs.Empty);
        return true;
    }

    /// <summary>
    /// Applies a move if it is valid and the game is not over.
    /// Shared by both game modes; the subclasses only decide which move to make.
    /// </summary>
    protected bool PerformMove(Move move)
    {
        if (IsGameOver || !Board.IsValidMove(move)) return false;

        Board.ApplyMove(move);
        MoveCount++;
        MoveMade?.Invoke(this, move);

        if (IsGameOver) GameOver?.Invoke(this, EventArgs.Empty);
        return true;
    }
}
