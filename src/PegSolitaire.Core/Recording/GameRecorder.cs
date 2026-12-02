namespace PegSolitaire.Core.Recording;

/// <summary>
/// Records a game into a text file (or any <see cref="TextWriter"/>) as it is played.
/// It listens to the game's events, so the game itself knows nothing about recording.
/// Each line is flushed immediately, so the file is complete even if the program closes.
/// </summary>
public sealed class GameRecorder : IDisposable
{
    private readonly TextWriter _writer;
    private readonly bool _ownsWriter;
    private SolitaireGame? _game;

    /// <summary>
    /// Starts recording <paramref name="game"/> from its current position.
    /// </summary>
    public GameRecorder(TextWriter writer, SolitaireGame game, bool ownsWriter = false)
    {
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _ownsWriter = ownsWriter;

        WriteLine(RecordFormat.Header);
        WriteLine($"{RecordFormat.Comment} Recorded {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        WriteLine($"{RecordFormat.Board} {game.Board.Type} {game.Board.Size}");
        WriteLine($"{RecordFormat.Mode} {game.Mode}");
        WriteLine($"{RecordFormat.Start} {game.Board.ToStateString()}");

        Subscribe(game);
    }

    /// <summary>Creates (or overwrites) a record file and starts recording into it.</summary>
    public static GameRecorder ToFile(string path, SolitaireGame game)
    {
        var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read);
        var writer = new StreamWriter(stream) { AutoFlush = true };
        return new GameRecorder(writer, game, ownsWriter: true);
    }

    /// <summary>
    /// Keeps recording when the same game continues in another mode
    /// (for example when the computer takes over a manual game).
    /// </summary>
    public void Follow(SolitaireGame game)
    {
        if (ReferenceEquals(game, _game)) return;

        Unsubscribe();
        if (game.Mode != _game?.Mode)
            WriteLine($"{RecordFormat.Mode} {game.Mode}");
        Subscribe(game);
    }

    public void Dispose()
    {
        Unsubscribe();
        _writer.Flush();
        if (_ownsWriter) _writer.Dispose();
    }

    private void Subscribe(SolitaireGame game)
    {
        _game = game;
        game.MoveMade += OnMoveMade;
        game.Randomized += OnRandomized;
        game.GameOver += OnGameOver;
    }

    private void Unsubscribe()
    {
        if (_game == null) return;
        _game.MoveMade -= OnMoveMade;
        _game.Randomized -= OnRandomized;
        _game.GameOver -= OnGameOver;
    }

    private void OnMoveMade(object? sender, Move m) =>
        WriteLine($"{RecordFormat.Move} {m.FromRow} {m.FromCol} {m.ToRow} {m.ToCol}");

    private void OnRandomized(object? sender, EventArgs e) =>
        WriteLine($"{RecordFormat.Randomize} {_game!.Board.ToStateString()}");

    private void OnGameOver(object? sender, EventArgs e) =>
        WriteLine($"{RecordFormat.End} {_game!.Board.PegCount} {_game.Rating}");

    private void WriteLine(string line)
    {
        _writer.WriteLine(line);
        _writer.Flush();
    }
}
