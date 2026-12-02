namespace PegSolitaire.Core.Recording;

/// <summary>
/// The keywords of the game record text file. One event per line:
///
///   PEG SOLITAIRE RECORD 1          (first line, identifies the file)
///   BOARD English 7                 board type and size
///   MODE Manual                     game mode at the start
///   START -ooo-/ooooo/oo.oo/...     board when recording started
///   MOVE 1 3 3 3                    a jump: from row, from col, to row, to col
///   RANDOMIZE -o.o-/..ooo/...       board after it was randomized
///   MODE Automated                  the computer took over the game
///   END 1 Outstanding               pegs left and rating (informational)
///
/// Lines that are empty or start with '#' are ignored.
/// </summary>
public static class RecordFormat
{
    public const string Header = "PEG SOLITAIRE RECORD 1";
    public const string Board = "BOARD";
    public const string Mode = "MODE";
    public const string Start = "START";
    public const string Move = "MOVE";
    public const string Randomize = "RANDOMIZE";
    public const string End = "END";
    public const string Comment = "#";
}
