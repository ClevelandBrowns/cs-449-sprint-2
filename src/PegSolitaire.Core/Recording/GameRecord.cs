namespace PegSolitaire.Core.Recording;

/// <summary>
/// A game record read back from a text file: the board, the position when recording
/// started, and the steps that followed.
/// </summary>
public sealed class GameRecord
{
    private GameRecord(BoardType boardType, int size, GameMode startMode,
                       string startState, IReadOnlyList<ReplayStep> steps)
    {
        BoardType = boardType;
        Size = size;
        StartMode = startMode;
        StartState = startState;
        Steps = steps;
    }

    public BoardType BoardType { get; }
    public int Size { get; }
    public GameMode StartMode { get; }
    public string StartState { get; }
    public IReadOnlyList<ReplayStep> Steps { get; }

    /// <summary>
    /// Reads a record file. The file may still be open for recording.
    /// Throws <see cref="FormatException"/> if it is not a valid game record.
    /// </summary>
    public static GameRecord Load(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        return Parse(reader);
    }

    /// <summary>
    /// Parses a record. Every step is checked against the board, so a record that
    /// loads successfully can always be replayed to the end.
    /// Throws <see cref="FormatException"/> (with the line number) if anything is wrong.
    /// </summary>
    public static GameRecord Parse(TextReader reader)
    {
        BoardType? boardType = null;
        int size = 0;
        GameMode startMode = GameMode.Manual;
        GameMode currentMode = GameMode.Manual;
        string? startState = null;
        Board? board = null;          // used to check that each step is legal
        var steps = new List<ReplayStep>();
        bool headerSeen = false;
        int lineNumber = 0;

        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            lineNumber++;
            line = line.Trim();
            if (line.Length == 0 || line.StartsWith(RecordFormat.Comment)) continue;

            try
            {
                if (!headerSeen)
                {
                    if (line != RecordFormat.Header)
                        throw new FormatException("This is not a Peg Solitaire game record.");
                    headerSeen = true;
                    continue;
                }

                string[] parts = line.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                string keyword = parts[0];
                string rest = parts.Length > 1 ? parts[1].Trim() : "";

                switch (keyword)
                {
                    case RecordFormat.Board:
                        (boardType, size) = ParseBoard(rest);
                        break;

                    case RecordFormat.Mode:
                        GameMode mode = ParseEnum<GameMode>(rest, "game mode");
                        if (startState == null)
                            startMode = currentMode = mode;
                        else if (mode != currentMode)
                        {
                            steps.Add(new ModeChangeStep(mode));
                            currentMode = mode;
                        }
                        break;

                    case RecordFormat.Start:
                        if (boardType == null)
                            throw new FormatException("BOARD must come before START.");
                        board = BoardFactory.Create(boardType.Value, size);
                        board.LoadState(rest);
                        startState = rest;
                        break;

                    case RecordFormat.Move:
                        RequireStart(board);
                        var moveStep = new MoveStep(ParseMove(rest));
                        if (!board!.IsValidMove(moveStep.Move))
                            throw new FormatException($"Move {moveStep.Move} is not valid at this point of the game.");
                        moveStep.ApplyTo(board);
                        steps.Add(moveStep);
                        break;

                    case RecordFormat.Randomize:
                        RequireStart(board);
                        var randomizeStep = new RandomizeStep(rest);
                        randomizeStep.ApplyTo(board!);
                        steps.Add(randomizeStep);
                        break;

                    case RecordFormat.End:
                        break;   // informational only

                    default:
                        throw new FormatException($"Unknown entry '{keyword}'.");
                }
            }
            catch (Exception ex) when (ex is FormatException or ArgumentException)
            {
                throw new FormatException($"Line {lineNumber}: {ex.Message}", ex);
            }
        }

        if (!headerSeen) throw new FormatException("The file is empty.");
        if (startState == null) throw new FormatException("The record has no START position.");

        return new GameRecord(boardType!.Value, size, startMode, startState, steps);
    }

    private static (BoardType, int) ParseBoard(string text)
    {
        string[] parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !int.TryParse(parts[1], out int size))
            throw new FormatException("BOARD should be followed by a board type and a size.");
        if (!Board.IsValidSize(size))
            throw new FormatException($"Board size {size} is not valid.");
        return (ParseEnum<BoardType>(parts[0], "board type"), size);
    }

    private static Move ParseMove(string text)
    {
        string[] parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var numbers = new int[4];
        if (parts.Length != 4 || !parts.Select((p, i) => int.TryParse(p, out numbers[i])).All(ok => ok))
            throw new FormatException("MOVE should be followed by four numbers.");
        return new Move(numbers[0], numbers[1], numbers[2], numbers[3]);
    }

    private static T ParseEnum<T>(string text, string what) where T : struct, Enum
    {
        if (Enum.TryParse(text, ignoreCase: true, out T value) && Enum.IsDefined(value))
            return value;
        throw new FormatException($"'{text}' is not a valid {what}.");
    }

    private static void RequireStart(Board? board)
    {
        if (board == null) throw new FormatException("START must come before any moves.");
    }
}
