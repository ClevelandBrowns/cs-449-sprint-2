namespace PegSolitaire.Core;

/// <summary>
/// Diamond board: every hole within a Manhattan distance of Size / 2 from the center.
/// Size 9 gives the classic 41-hole diamond.
/// </summary>
public class DiamondBoard : Board
{
    public DiamondBoard(int size = DefaultSize) : base(size) { }

    public override BoardType Type => BoardType.Diamond;

    protected override bool IsInShape(int row, int col) =>
        Math.Abs(row - Center) + Math.Abs(col - Center) <= Center;
}
