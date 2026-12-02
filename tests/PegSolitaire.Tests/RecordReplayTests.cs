using PegSolitaire.Core;
using PegSolitaire.Core.Recording;

namespace PegSolitaire.Tests;

/// <summary>
/// Recording a game into a text file and replaying it.
/// </summary>
public class RecordReplayTests
{
    private static string Record(SolitaireGame game, Action play)
    {
        var writer = new StringWriter();
        using (new GameRecorder(writer, game))
        {
            play();
        }
        return writer.ToString();
    }

    private static GameRecord Parse(string text) => GameRecord.Parse(new StringReader(text));

    [Fact]
    public void Recorder_WritesHeaderBoardModeAndStart()
    {
        var game = new ManualGame(new EnglishBoard(5));

        string text = Record(game, () => { });

        string[] lines = text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(RecordFormat.Header, lines[0]);
        Assert.Contains("BOARD English 5", lines);
        Assert.Contains("MODE Manual", lines);
        Assert.Contains("START -ooo-/ooooo/oo.oo/ooooo/-ooo-", lines);
    }

    [Fact]
    public void Recorder_WritesEachMove()
    {
        var game = new ManualGame(new EnglishBoard(7));

        string text = Record(game, () => game.TryMove(1, 3, 3, 3));

        Assert.Contains("MOVE 1 3 3 3", text);
    }

    [Fact]
    public void Recorder_DoesNotWriteRejectedMoves()
    {
        var game = new ManualGame(new EnglishBoard(7));

        string text = Record(game, () => game.TryMove(0, 3, 2, 3));

        Assert.DoesNotContain("MOVE", text);
    }

    [Fact]
    public void Recorder_WritesRandomizeWithResultingBoard()
    {
        var game = new ManualGame(new DiamondBoard(7), new Random(1));

        string text = Record(game, () => game.Randomize());

        Assert.Contains($"RANDOMIZE {game.Board.ToStateString()}", text);
    }

    [Fact]
    public void Recorder_WritesEndWithPegsAndRating()
    {
        var game = new AutomatedGame(new EnglishBoard(7), new Random(2));

        string text = Record(game, () => game.PlayToEnd());

        Assert.Contains($"END {game.Board.PegCount} {game.Rating}", text);
    }

    [Fact]
    public void Recorder_FollowsComputerTakeover()
    {
        var manual = new ManualGame(new EnglishBoard(7), new Random(3));
        var writer = new StringWriter();
        AutomatedGame? automated = null;

        using (var recorder = new GameRecorder(writer, manual))
        {
            manual.TryMove(1, 3, 3, 3);
            automated = new AutomatedGame(manual);
            recorder.Follow(automated);
            automated.PlayToEnd();
        }

        GameRecord record = Parse(writer.ToString());
        Assert.Equal(GameMode.Manual, record.StartMode);
        Assert.IsType<ModeChangeStep>(record.Steps[1]);
        Assert.Equal(automated.MoveCount + 1, record.Steps.Count);   // moves + the mode change
    }

    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void Replay_OfAutomatedGame_EndsInSameBoard(BoardType type)
    {
        var game = new AutomatedGame(BoardFactory.Create(type, 7), new Random(4));
        string text = Record(game, () => game.PlayToEnd());

        var replay = new GameReplay(Parse(text));
        replay.PlayToEnd();

        Assert.True(replay.IsFinished);
        Assert.Equal(game.MoveCount, replay.TotalSteps);
        Assert.Equal(game.Board.ToStateString(), replay.Board.ToStateString());
    }

    [Fact]
    public void Replay_OfManualGameWithRandomize_EndsInSameBoard()
    {
        var game = new ManualGame(new EnglishBoard(7), new Random(5));
        string text = Record(game, () =>
        {
            game.TryMove(1, 3, 3, 3);
            game.Randomize();
            Move m = game.Board.GetAllValidMoves()[0];
            game.TryMove(m.FromRow, m.FromCol, m.ToRow, m.ToCol);
        });

        var replay = new GameReplay(Parse(text));
        replay.PlayToEnd();

        Assert.Equal(3, replay.TotalSteps);
        Assert.IsType<RandomizeStep>(Parse(text).Steps[1]);
        Assert.Equal(game.Board.ToStateString(), replay.Board.ToStateString());
    }

    [Fact]
    public void Replay_StepsOneEventAtATime()
    {
        var game = new ManualGame(new EnglishBoard(7));
        string text = Record(game, () =>
        {
            game.TryMove(1, 3, 3, 3);
            game.TryMove(2, 1, 2, 3);
        });
        var replay = new GameReplay(Parse(text));

        Assert.Equal(32, replay.Board.PegCount);
        Assert.Null(replay.LastStep);

        Assert.True(replay.StepForward());
        Assert.Equal(31, replay.Board.PegCount);
        Assert.Equal(1, replay.StepsDone);

        Assert.True(replay.StepForward());
        Assert.Equal(30, replay.Board.PegCount);

        Assert.False(replay.StepForward());
        Assert.True(replay.IsFinished);
    }

    [Fact]
    public void Replay_StartsFromPositionWhenRecordingBegan()
    {
        // Recording can start in the middle of a game.
        var game = new ManualGame(new EnglishBoard(7));
        game.TryMove(1, 3, 3, 3);

        string text = Record(game, () => game.TryMove(2, 1, 2, 3));
        var replay = new GameReplay(Parse(text));

        Assert.Equal(31, replay.Board.PegCount);
        replay.PlayToEnd();
        Assert.Equal(game.Board.ToStateString(), replay.Board.ToStateString());
    }

    [Fact]
    public void RecordFile_RoundTripsThroughDisk()
    {
        string path = Path.Combine(Path.GetTempPath(), $"pegsolitaire_test_{Guid.NewGuid():N}.txt");
        try
        {
            var game = new AutomatedGame(new HexagonBoard(7), new Random(6));
            using (GameRecorder.ToFile(path, game))
            {
                game.PlayToEnd();
            }

            var replay = new GameReplay(GameRecord.Load(path));
            replay.PlayToEnd();

            Assert.Equal(game.Board.ToStateString(), replay.Board.ToStateString());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Parse_IgnoresBlankLinesAndComments()
    {
        string text = string.Join("\n",
            RecordFormat.Header,
            "# a comment",
            "",
            "BOARD English 5",
            "MODE Manual",
            "START -ooo-/ooooo/oo.oo/ooooo/-ooo-",
            "MOVE 0 2 2 2");

        GameRecord record = Parse(text);

        Assert.Equal(BoardType.English, record.BoardType);
        Assert.Equal(5, record.Size);
        Assert.Single(record.Steps);
    }

    [Theory]
    [InlineData("")]                                                  // empty file
    [InlineData("hello world")]                                       // not a record
    [InlineData("PEG SOLITAIRE RECORD 1\nBOARD Square 7")]            // unknown board type
    [InlineData("PEG SOLITAIRE RECORD 1\nBOARD English 6")]           // invalid size
    [InlineData("PEG SOLITAIRE RECORD 1\nBOARD English 5")]           // no START
    [InlineData("PEG SOLITAIRE RECORD 1\nBOARD English 5\nMOVE 0 2 2 2")]   // move before START
    [InlineData("PEG SOLITAIRE RECORD 1\nBOARD English 5\nSTART -ooo-/ooooo/oo.oo/ooooo/-ooo-\nMOVE 0 2 1 2")]  // illegal move
    [InlineData("PEG SOLITAIRE RECORD 1\nBOARD English 5\nSTART -ooo-/ooooo/oo.oo/ooooo/-ooo-\nMOVE 0 2")]      // too few numbers
    [InlineData("PEG SOLITAIRE RECORD 1\nBOARD English 5\nSTART -ooo-/ooooo/oo.oo/ooooo/-ooo-\nJUMP 0 2 2 2")]  // unknown entry
    public void Parse_InvalidRecord_ThrowsFormatException(string text)
    {
        Assert.Throws<FormatException>(() => Parse(text));
    }
}
