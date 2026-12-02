using PegSolitaire.Core;

namespace PegSolitaire.WinForms.Rendering;

/// <summary>
/// Draws the Hexagon board. Each row is shifted by half a hole relative to the center
/// row and rows are packed at sqrt(3)/2 spacing, so the board's axial grid appears
/// as a regular hexagon of round holes.
/// </summary>
public class HexagonBoardRenderer : BoardRenderer
{
    private static readonly float RowSpacing = (float)(Math.Sqrt(3) / 2);

    protected override SizeF GetExtent(Board board) =>
        new(board.Size, (board.Size - 1) * RowSpacing + 1);

    protected override PointF GetHoleCenter(Board board, int row, int col)
    {
        float x = col + (row - board.Center) / 2f + 0.5f;
        float y = row * RowSpacing + 0.5f;
        return new PointF(x, y);
    }

    protected override void DrawHole(Graphics g, PointF center, float spacing,
                                     CellState state, HoleHighlight highlight)
    {
        OutlineCircle(g, LineColor, center, spacing * 0.45f);
        DrawContents(g, center, spacing, state, highlight);
    }
}
