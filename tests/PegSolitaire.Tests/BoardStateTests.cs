using PegSolitaire.Core;

namespace PegSolitaire.Tests;

/// <summary>
/// The one-line text form of a board, used in record files.
/// </summary>
public class BoardStateTests
{
    [Fact]
    public void ToStateString_EnglishSize5Start()
    {
        var board = new EnglishBoard(5);

        Assert.Equal("-ooo-/ooooo/oo.oo/ooooo/-ooo-", board.ToStateString());
    }

    [Theory]
    [InlineData(BoardType.English)]
    [InlineData(BoardType.Hexagon)]
    [InlineData(BoardType.Diamond)]
    public void LoadState_RestoresWhatToStateStringSaved(BoardType type)
    {
        var original = BoardFactory.Create(type, 7);
        original.ShufflePegs(new Random(7));
        var copy = BoardFactory.Create(type, 7);

        copy.LoadState(original.ToStateString());

        Assert.Equal(original.ToStateString(), copy.ToStateString());
        Assert.Equal(original.PegCount, copy.PegCount);
    }

    [Theory]
    [InlineData("-ooo-/ooooo/oo.oo/ooooo")]          // too few rows
    [InlineData("-ooo-/oooo/oo.oo/ooooo/-ooo-")]     // short row
    [InlineData("oooo-/ooooo/oo.oo/ooooo/-ooo-")]    // peg in a cut-away corner
    [InlineData("-o-o-/ooooo/oo.oo/ooooo/-ooo-")]    // hole marked as outside
    [InlineData("-ooo-/ooxoo/oo.oo/ooooo/-ooo-")]    // unknown character
    public void LoadState_BadText_ThrowsAndKeepsBoard(string state)
    {
        var board = new EnglishBoard(5);
        string before = board.ToStateString();

        Assert.Throws<FormatException>(() => board.LoadState(state));
        Assert.Equal(before, board.ToStateString());
    }
}
