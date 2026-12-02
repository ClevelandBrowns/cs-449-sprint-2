namespace PegSolitaire.Core;

/// <summary>
/// Hexagon board stored in "axial" coordinates on the square grid: a position belongs
/// to the hexagon when its row offset, column offset and their sum are all within
/// Size / 2 of the center. On screen each row is shifted half a hole to the right per
/// row, which turns this grid region into a regular hexagon. Size 7 gives 37 holes.
/// </summary>
public class HexagonBoard : Board
{
    /// <summary>
    /// The six directions to a neighboring hole in a hexagonal layout:
    /// left/right along a row, and the two neighbors in the row above and below.
    /// </summary>
    private static readonly IReadOnlyList<(int Row, int Col)> HexDirections = new[]
    {
        (0, -1), (0, 1),     // left, right
        (-1, 0), (-1, 1),    // upper-left, upper-right
        (1, -1), (1, 0)      // lower-left, lower-right
    };

    public HexagonBoard(int size = DefaultSize) : base(size) { }

    public override BoardType Type => BoardType.Hexagon;

    /// <summary>A peg on a hexagon board can jump toward any of its six neighbors.</summary>
    public override IReadOnlyList<(int Row, int Col)> Directions => HexDirections;

    protected override bool IsInShape(int row, int col)
    {
        int dr = row - Center;
        int dc = col - Center;
        return Math.Abs(dr) <= Center
            && Math.Abs(dc) <= Center
            && Math.Abs(dr + dc) <= Center;
    }
}
