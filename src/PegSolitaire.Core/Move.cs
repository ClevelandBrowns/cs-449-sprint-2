namespace PegSolitaire.Core;

/// <summary>
/// A jump from one hole to another hole two positions away, over the hole in between.
/// </summary>
public readonly record struct Move(int FromRow, int FromCol, int ToRow, int ToCol)
{
    /// <summary>Row of the peg that is jumped over (and removed).</summary>
    public int OverRow => (FromRow + ToRow) / 2;

    /// <summary>Column of the peg that is jumped over (and removed).</summary>
    public int OverCol => (FromCol + ToCol) / 2;

    /// <summary>Row step of the jump direction (-1, 0 or 1), assuming a two-hole jump.</summary>
    public int RowStep => (ToRow - FromRow) / 2;

    /// <summary>Column step of the jump direction (-1, 0 or 1), assuming a two-hole jump.</summary>
    public int ColStep => (ToCol - FromCol) / 2;

    public override string ToString() => $"({FromRow},{FromCol}) -> ({ToRow},{ToCol})";
}
