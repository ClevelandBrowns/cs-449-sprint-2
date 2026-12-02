namespace PegSolitaire.Core.Recording;

/// <summary>
/// Plays back a <see cref="GameRecord"/> one step at a time on its own board.
/// </summary>
public sealed class GameReplay
{
    private readonly GameRecord _record;

    public GameReplay(GameRecord record)
    {
        _record = record ?? throw new ArgumentNullException(nameof(record));
        Board = BoardFactory.Create(record.BoardType, record.Size);
        Board.LoadState(record.StartState);
    }

    /// <summary>The board showing the replayed position.</summary>
    public Board Board { get; }

    /// <summary>Number of steps applied so far.</summary>
    public int StepsDone { get; private set; }

    public int TotalSteps => _record.Steps.Count;

    public bool IsFinished => StepsDone >= TotalSteps;

    /// <summary>The step applied most recently, or null at the start.</summary>
    public ReplayStep? LastStep => StepsDone > 0 ? _record.Steps[StepsDone - 1] : null;

    /// <summary>Applies the next step. Returns false if the replay was already finished.</summary>
    public bool StepForward()
    {
        if (IsFinished) return false;

        _record.Steps[StepsDone].ApplyTo(Board);
        StepsDone++;
        return true;
    }

    /// <summary>Applies all remaining steps.</summary>
    public void PlayToEnd()
    {
        while (StepForward()) { }
    }
}
