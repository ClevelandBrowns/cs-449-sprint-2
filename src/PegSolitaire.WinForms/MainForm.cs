using PegSolitaire.Core;
using PegSolitaire.Core.Recording;

namespace PegSolitaire.WinForms;

/// <summary>
/// Main window. It turns the player's clicks into calls on the game logic and shows
/// the results. Which moves are legal, how the computer plays, randomizing, when a
/// game is over, and the record file format are all handled in PegSolitaire.Core.
/// </summary>
public partial class MainForm : Form
{
    /// <summary>Recordings are saved here, one file per game.</summary>
    private static readonly string RecordingsFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "PegSolitaire Recordings");

    private SolitaireGame _game;
    private GameRecorder? _recorder;
    private string? _recordingPath;
    private GameReplay? _replay;
    private (int Row, int Col)? _selected;

    public MainForm()
    {
        InitializeComponent();

        sizeUpDown.Minimum = Board.MinSize;
        sizeUpDown.Maximum = Board.MaxSize;
        sizeUpDown.Value = Board.DefaultSize;
        boardPanel.HoleClicked += BoardPanel_HoleClicked;

        _game = GameFactory.Create(GameMode.Manual, BoardType.English, Board.DefaultSize);
        AttachGame(_game);
        ShowGame();
    }

    // ===== Choices on the form =====

    private BoardType SelectedBoardType
    {
        get
        {
            if (hexagonRadio.Checked) return BoardType.Hexagon;
            if (diamondRadio.Checked) return BoardType.Diamond;
            return BoardType.English;
        }
    }

    private GameMode SelectedGameMode =>
        automatedRadio.Checked ? GameMode.Automated : GameMode.Manual;

    // ===== New game =====

    private void NewGameButton_Click(object? sender, EventArgs e)
    {
        int size = (int)sizeUpDown.Value;
        if (!Board.IsValidSize(size))
        {
            ShowWarning($"Board size must be an odd number from {Board.MinSize} to {Board.MaxSize}.",
                        "Invalid board size");
            return;
        }

        StopAutoplay();
        StopReplay();
        AttachGame(GameFactory.Create(SelectedGameMode, SelectedBoardType, size));

        // Each new game gets its own record file.
        if (recordCheckBox.Checked) StartRecording();
        else StopRecording();

        ShowGame();

        // An automated game starts playing right away.
        if (_game is AutomatedGame && !_game.IsGameOver) StartAutoplay();
    }

    // ===== Manual moves =====

    private void BoardPanel_HoleClicked(object? sender, (int Row, int Col) hole)
    {
        if (_replay != null) return;
        if (_game is not ManualGame manual)
        {
            statusLabel.Text = "The computer is playing this game. Click New Game for a manual game.";
            return;
        }
        if (manual.IsGameOver) return;

        // Second click: try to jump the selected peg into the clicked hole.
        if (_selected is { } start && manual.TryMove(start.Row, start.Col, hole.Row, hole.Col))
        {
            Deselect();
            return;
        }

        // Clicking the selected peg again puts it down.
        if (_selected == hole)
        {
            Deselect();
            return;
        }

        // Otherwise pick up the clicked peg if it has somewhere to go.
        IReadOnlyList<Move> moves = manual.GetValidMovesFrom(hole.Row, hole.Col);
        if (moves.Count > 0)
        {
            _selected = hole;
            boardPanel.SetHighlight(hole, moves.Select(m => (m.ToRow, m.ToCol)));
        }
        else
        {
            Deselect();
        }
    }

    // ===== Autoplay =====

    private void AutoplayButton_Click(object? sender, EventArgs e)
    {
        if (_replay != null)
        {
            StopReplay();
            ShowGame();
        }

        if (autoplayTimer.Enabled)
        {
            StopAutoplay();        // pause
            return;
        }

        if (_game.IsGameOver)
        {
            ShowInfo("This game is over. Click New Game to start another one.", "Autoplay");
            return;
        }

        // The computer takes over a manual game from its current position.
        if (_game is not AutomatedGame)
        {
            var automated = new AutomatedGame(_game);
            AttachGame(automated);
            _recorder?.Follow(automated);
            automatedRadio.Checked = true;
        }

        StartAutoplay();
    }

    private void AutoplayTimer_Tick(object? sender, EventArgs e)
    {
        if (_game is AutomatedGame automated && automated.MakeAutoMove() != null) return;
        StopAutoplay();
    }

    private void StartAutoplay()
    {
        Deselect();
        autoplayTimer.Start();
        autoplayButton.Text = "Pause Autoplay";
        UpdateStatus();
    }

    private void StopAutoplay()
    {
        autoplayTimer.Stop();
        autoplayButton.Text = "Autoplay";
        UpdateStatus();
    }

    // ===== Randomize =====

    private void RandomizeButton_Click(object? sender, EventArgs e)
    {
        if (_replay != null)
        {
            ShowInfo("Click New Game to leave the replay first.", "Randomize");
            return;
        }
        if (_game.IsGameOver)
        {
            ShowInfo("This game is over. Click New Game to start another one.", "Randomize");
            return;
        }

        Deselect();
        _game.Randomize();
    }

    // ===== Game events =====

    private void AttachGame(SolitaireGame game)
    {
        if (_game != null)
        {
            _game.MoveMade -= Game_MoveMade;
            _game.Randomized -= Game_Randomized;
            _game.GameOver -= Game_GameOver;
        }

        _game = game;
        _game.MoveMade += Game_MoveMade;
        _game.Randomized += Game_Randomized;
        _game.GameOver += Game_GameOver;
    }

    private void Game_MoveMade(object? sender, Move move)
    {
        boardPanel.Invalidate();
        UpdateStatus();
    }

    private void Game_Randomized(object? sender, EventArgs e)
    {
        boardPanel.Invalidate();
        UpdateStatus();
    }

    private void Game_GameOver(object? sender, EventArgs e)
    {
        StopAutoplay();
        Deselect();
        UpdateStatus();
        ShowInfo(
            $"{_game.Mode} game over - no more valid moves.\n\n" +
            $"Pegs left: {_game.Board.PegCount}\nRating: {_game.Rating?.ToDisplayString()}\n\n" +
            "Click New Game to play again.",
            "Game Over");
    }

    // ===== Recording =====

    private void RecordCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        // Checking the box starts recording the current game from its current position.
        if (recordCheckBox.Checked && _recorder == null && _replay == null) StartRecording();
        else if (!recordCheckBox.Checked) StopRecording();
        UpdateStatus();
    }

    private void StartRecording()
    {
        StopRecording();
        try
        {
            Directory.CreateDirectory(RecordingsFolder);
            string path = Path.Combine(RecordingsFolder, $"game_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            _recorder = GameRecorder.ToFile(path, _game);
            _recordingPath = path;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowWarning($"Could not create the record file:\n{ex.Message}", "Record game");
            recordCheckBox.Checked = false;
        }
    }

    private void StopRecording()
    {
        _recorder?.Dispose();
        _recorder = null;
        _recordingPath = null;
    }

    // ===== Replay =====

    private void ReplayButton_Click(object? sender, EventArgs e)
    {
        if (replayTimer.Enabled)
        {
            StopReplay();
            ShowGame();
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = "Choose a recorded game to replay",
            Filter = "Game records (*.txt)|*.txt|All files (*.*)|*.*",
            InitialDirectory = Directory.Exists(RecordingsFolder) ? RecordingsFolder : ""
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        GameRecord record;
        try
        {
            record = GameRecord.Load(dialog.FileName);
        }
        catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException)
        {
            ShowWarning($"This file cannot be replayed.\n\n{ex.Message}", "Replay");
            return;
        }

        StopAutoplay();
        recordCheckBox.Checked = false;   // a replay is not recorded
        Deselect();

        _replay = new GameReplay(record);
        boardPanel.Board = _replay.Board;
        replayButton.Text = "Stop Replay";
        replayTimer.Start();
        UpdateStatus();
    }

    private void ReplayTimer_Tick(object? sender, EventArgs e)
    {
        if (_replay == null || !_replay.StepForward())
        {
            replayTimer.Stop();
            replayButton.Text = "Replay";
        }
        boardPanel.Invalidate();
        UpdateStatus();
    }

    /// <summary>Leaves replay mode; the caller decides what to show next.</summary>
    private void StopReplay()
    {
        replayTimer.Stop();
        replayButton.Text = "Replay";
        _replay = null;
    }

    // ===== Display =====

    private void ShowGame()
    {
        Deselect();
        boardPanel.Board = _game.Board;
        UpdateStatus();
    }

    private void Deselect()
    {
        _selected = null;
        boardPanel.ClearHighlight();
    }

    private void UpdateStatus()
    {
        if (_replay != null)
        {
            Board b = _replay.Board;
            string step = _replay.LastStep?.Description ?? "Starting position";
            string end = _replay.IsFinished
                ? "  |  Replay finished - click New Game to play"
                : "";
            statusLabel.Text =
                $"Replay {_replay.StepsDone}/{_replay.TotalSteps}: {step}  |  " +
                $"{b.Type} {b.Size}  |  Pegs left: {b.PegCount}{end}";
            return;
        }

        Board board = _game.Board;
        string state;
        if (_game.Rating is { } rating) state = $"Game over - {rating.ToDisplayString()}";
        else if (autoplayTimer.Enabled) state = "Computer is playing...";
        else if (_game is AutomatedGame) state = "Paused - click Autoplay to continue";
        else state = "Select a peg to move";

        string recording = _recordingPath != null ? $"  |  Recording: {Path.GetFileName(_recordingPath)}" : "";

        statusLabel.Text =
            $"{_game.Mode} game  |  {board.Type} {board.Size}  |  Pegs left: {board.PegCount}  |  " +
            $"Moves: {_game.MoveCount}  |  {state}{recording}";
    }

    private void ShowInfo(string message, string title) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void ShowWarning(string message, string title) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        autoplayTimer.Stop();
        replayTimer.Stop();
        StopRecording();
        base.OnFormClosing(e);
    }
}
