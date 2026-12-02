using PegSolitaire.Core;

namespace PegSolitaire.WinForms.Rendering;

/// <summary>
/// What a hole looks like on screen, apart from its peg/empty state.
/// </summary>
public enum HoleHighlight
{
    None,
    Selected,   // the peg the player has picked up
    Target      // an empty hole the selected peg can jump into
}

/// <summary>
/// Draws a <see cref="Board"/> and converts mouse positions back to holes.
/// Subclasses decide where each hole goes on screen (square grid or hexagonal layout)
/// and how a hole is drawn; the base class handles scaling the board to fit,
/// centering it, looping over the holes, and hit testing.
/// </summary>
public abstract class BoardRenderer
{
    protected static readonly Color PegColor = Color.FromArgb(30, 30, 30);
    protected static readonly Color HoleColor = Color.FromArgb(200, 200, 200);
    protected static readonly Color LineColor = Color.FromArgb(60, 60, 60);
    protected static readonly Color SelectedColor = Color.FromArgb(30, 110, 220);
    protected static readonly Color TargetColor = Color.FromArgb(40, 170, 80);

    private const float Margin = 12f;

    /// <summary>Picks the renderer that matches the board's shape.</summary>
    public static BoardRenderer For(BoardType type) => type switch
    {
        BoardType.Hexagon => new HexagonBoardRenderer(),
        _ => new SquareBoardRenderer()
    };

    /// <summary>Width and height of the whole board, measured in hole spacings.</summary>
    protected abstract SizeF GetExtent(Board board);

    /// <summary>Position of a hole's center, in hole spacings from the board's top-left.</summary>
    protected abstract PointF GetHoleCenter(Board board, int row, int col);

    /// <summary>Draws one hole, centered at <paramref name="center"/>.</summary>
    protected abstract void DrawHole(Graphics g, PointF center, float spacing,
                                     CellState state, HoleHighlight highlight);

    public void Draw(Graphics g, Board board, Rectangle bounds,
                     Func<int, int, HoleHighlight> highlightOf)
    {
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        if (!TryGetLayout(board, bounds, out float spacing, out PointF origin)) return;

        for (int row = 0; row < board.Size; row++)
        {
            for (int col = 0; col < board.Size; col++)
            {
                CellState state = board.GetCell(row, col);
                if (state == CellState.Invalid) continue;

                PointF center = ToScreen(board, row, col, spacing, origin);
                DrawHole(g, center, spacing, state, highlightOf(row, col));
            }
        }
    }

    /// <summary>
    /// Finds the hole under a screen point. Returns false if the point is not on a hole.
    /// </summary>
    public bool TryHitTest(Board board, Rectangle bounds, Point point, out int hitRow, out int hitCol)
    {
        hitRow = hitCol = -1;
        if (!TryGetLayout(board, bounds, out float spacing, out PointF origin)) return false;

        float radius = spacing * 0.5f;
        for (int row = 0; row < board.Size; row++)
        {
            for (int col = 0; col < board.Size; col++)
            {
                if (!board.IsValidPosition(row, col)) continue;

                PointF c = ToScreen(board, row, col, spacing, origin);
                float dx = point.X - c.X, dy = point.Y - c.Y;
                if (dx * dx + dy * dy <= radius * radius)
                {
                    hitRow = row;
                    hitCol = col;
                    return true;
                }
            }
        }
        return false;
    }

    private bool TryGetLayout(Board board, Rectangle bounds, out float spacing, out PointF origin)
    {
        SizeF extent = GetExtent(board);
        float availableWidth = bounds.Width - 2 * Margin;
        float availableHeight = bounds.Height - 2 * Margin;
        spacing = Math.Min(availableWidth / extent.Width, availableHeight / extent.Height);
        origin = new PointF(
            bounds.Left + (bounds.Width - extent.Width * spacing) / 2f,
            bounds.Top + (bounds.Height - extent.Height * spacing) / 2f);
        return availableWidth > 0 && availableHeight > 0;
    }

    private PointF ToScreen(Board board, int row, int col, float spacing, PointF origin)
    {
        PointF p = GetHoleCenter(board, row, col);
        return new PointF(origin.X + p.X * spacing, origin.Y + p.Y * spacing);
    }

    /// <summary>Draws the peg or the empty-hole marker, colored by the highlight.</summary>
    protected static void DrawContents(Graphics g, PointF center, float spacing,
                                       CellState state, HoleHighlight highlight)
    {
        float pegRadius = spacing * 0.22f;
        switch (highlight)
        {
            case HoleHighlight.Selected:
                FillCircle(g, SelectedColor, center, pegRadius * 1.25f);
                break;
            case HoleHighlight.Target:
                FillCircle(g, Color.FromArgb(70, TargetColor), center, pegRadius * 1.25f);
                OutlineCircle(g, TargetColor, center, pegRadius * 1.25f, 2.5f);
                break;
            default:
                if (state == CellState.Peg)
                    FillCircle(g, PegColor, center, pegRadius);
                else
                    OutlineCircle(g, HoleColor, center, pegRadius);
                break;
        }
    }

    protected static void FillCircle(Graphics g, Color color, PointF center, float radius)
    {
        using var brush = new SolidBrush(color);
        g.FillEllipse(brush, center.X - radius, center.Y - radius, 2 * radius, 2 * radius);
    }

    protected static void OutlineCircle(Graphics g, Color color, PointF center, float radius,
                                        float width = 1.5f)
    {
        using var pen = new Pen(color, width);
        g.DrawEllipse(pen, center.X - radius, center.Y - radius, 2 * radius, 2 * radius);
    }
}
