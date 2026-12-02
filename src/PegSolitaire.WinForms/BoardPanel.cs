using PegSolitaire.Core;
using PegSolitaire.WinForms.Rendering;

namespace PegSolitaire.WinForms;

/// <summary>
/// A double-buffered panel that displays a <see cref="Board"/> and reports which hole
/// the player clicked. It holds no game rules: the form decides what a click means.
/// </summary>
public class BoardPanel : Panel
{
    private Board? _board;
    private BoardRenderer _renderer = new SquareBoardRenderer();
    private (int Row, int Col)? _selected;
    private HashSet<(int Row, int Col)> _targets = new();

    public BoardPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    /// <summary>Raised when the player clicks a hole: (row, col).</summary>
    public event EventHandler<(int Row, int Col)>? HoleClicked;

    /// <summary>The board to display. Setting it clears any highlight and redraws.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(
        System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Board? Board
    {
        get => _board;
        set
        {
            _board = value;
            if (value != null) _renderer = BoardRenderer.For(value.Type);
            ClearHighlight();
        }
    }

    /// <summary>Highlights a selected peg and the holes it can jump into.</summary>
    public void SetHighlight((int Row, int Col) selected, IEnumerable<(int Row, int Col)> targets)
    {
        _selected = selected;
        _targets = targets.ToHashSet();
        Invalidate();
    }

    public void ClearHighlight()
    {
        _selected = null;
        _targets.Clear();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_board != null) _renderer.Draw(e.Graphics, _board, ClientRectangle, HighlightOf);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (_board == null || e.Button != MouseButtons.Left) return;

        if (_renderer.TryHitTest(_board, ClientRectangle, e.Location, out int row, out int col))
            HoleClicked?.Invoke(this, (row, col));
    }

    private HoleHighlight HighlightOf(int row, int col)
    {
        if (_selected == (row, col)) return HoleHighlight.Selected;
        if (_targets.Contains((row, col))) return HoleHighlight.Target;
        return HoleHighlight.None;
    }
}
