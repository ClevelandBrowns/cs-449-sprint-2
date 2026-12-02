namespace PegSolitaire.Core.Recording;

/// <summary>
/// One recorded event that a replay steps through. Each kind of step knows how to
/// apply itself to the board (polymorphism), so the replay just calls ApplyTo.
/// </summary>
public abstract class ReplayStep
{
    /// <summary>Changes the board the way the recorded event did.</summary>
    internal abstract void ApplyTo(Board board);

    /// <summary>Short description for the status line.</summary>
    public abstract string Description { get; }
}

/// <summary>A recorded jump.</summary>
public sealed class MoveStep : ReplayStep
{
    public MoveStep(Move move) => Move = move;

    public Move Move { get; }

    /// <summary>Throws <see cref="InvalidOperationException"/> if the move is not valid on the board.</summary>
    internal override void ApplyTo(Board board) => board.ApplyMove(Move);

    public override string Description => $"Move {Move}";
}

/// <summary>The board was randomized; the step holds the board that resulted.</summary>
public sealed class RandomizeStep : ReplayStep
{
    public RandomizeStep(string state) => State = state;

    public string State { get; }

    internal override void ApplyTo(Board board) => board.LoadState(State);

    public override string Description => "Board randomized";
}

/// <summary>The game switched mode (the computer took over). The board does not change.</summary>
public sealed class ModeChangeStep : ReplayStep
{
    public ModeChangeStep(GameMode mode) => Mode = mode;

    public GameMode Mode { get; }

    internal override void ApplyTo(Board board) { }

    public override string Description =>
        Mode == GameMode.Automated ? "Computer took over (Autoplay)" : $"Switched to {Mode} play";
}
