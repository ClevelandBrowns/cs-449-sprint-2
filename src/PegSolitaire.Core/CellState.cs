namespace PegSolitaire.Core;

/// <summary>
/// The state of a single position in the board's square grid.
/// </summary>
public enum CellState
{
    /// <summary>The position is outside the playable shape of the board.</summary>
    Invalid,

    /// <summary>A playable hole with no peg in it.</summary>
    Empty,

    /// <summary>A playable hole containing a peg.</summary>
    Peg
}
