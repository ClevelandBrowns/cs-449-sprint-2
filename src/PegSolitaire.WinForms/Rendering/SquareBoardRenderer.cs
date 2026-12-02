using PegSolitaire.Core;

namespace PegSolitaire.WinForms.Rendering;

/// <summary>
/// Draws English and Diamond boards as a grid of square cells, like the sample GUI.
/// </summary>
public class SquareBoardRenderer : BoardRenderer
{
    protected override SizeF GetExtent(Board board) => new(board.Size, board.Size);

    protected override PointF GetHoleCenter(Board board, int row, int col) =>
        new(col + 0.5f, row + 0.5f);

    protected override void DrawHole(Graphics g, PointF center, float spacing,
                                     CellState state, HoleHighlight highlight)
    {
        float half = spacing / 2f;
        using (var pen = new Pen(LineColor, 1.5f))
        {
            g.DrawRectangle(pen, center.X - half, center.Y - half, spacing, spacing);
        }

        DrawContents(g, center, spacing, state, highlight);
    }
}
