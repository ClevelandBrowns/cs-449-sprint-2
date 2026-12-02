namespace PegSolitaire.Core;

/// <summary>
/// Cross-shaped English board. For the standard size 7 the arms are 3 holes wide
/// and the 2 x 2 corners are cut away, giving 33 holes.
/// </summary>
public class EnglishBoard : Board
{
    public EnglishBoard(int size = DefaultSize) : base(size) { }

    public override BoardType Type => BoardType.English;

    /// <summary>
    /// Width of each arm of the cross: about a third of the board, always odd
    /// (so the arm is centered) and at least 3.
    /// </summary>
    public int ArmWidth
    {
        get
        {
            int arm = Size / 3;
            if (arm % 2 == 0) arm++;
            return Math.Max(3, arm);
        }
    }

    protected override bool IsInShape(int row, int col)
    {
        int corner = (Size - ArmWidth) / 2;
        bool inMiddleRows = row >= corner && row < Size - corner;
        bool inMiddleCols = col >= corner && col < Size - corner;
        return inMiddleRows || inMiddleCols;
    }
}
