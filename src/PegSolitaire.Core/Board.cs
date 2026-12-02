namespace PegSolitaire.Core;

/// <summary>
/// Base class for every Solitaire board. A board is stored as a Size x Size grid.
/// Each subclass decides
///   - which grid positions belong to its shape (<see cref="IsInShape"/>), and
///   - in which directions a peg may jump (<see cref="Directions"/>).
/// Everything else - initialization, move validation, applying moves and finding
/// the remaining moves - is shared by all boards and works through those two overrides.
///
/// Outside this library the board is read-only: the methods that change it are internal,
/// so every change goes through a game (which raises the events the UI and the
/// recorder rely on) or through a replay.
/// </summary>
public abstract class Board
{
    public const int MinSize = 5;
    public const int MaxSize = 15;
    public const int DefaultSize = 7;

    /// <summary>The four orthogonal and four diagonal directions on a square grid.</summary>
    protected static readonly IReadOnlyList<(int Row, int Col)> SquareDirections = new[]
    {
        (-1, 0), (1, 0), (0, -1), (0, 1),     // orthogonal
        (-1, -1), (-1, 1), (1, -1), (1, 1)    // diagonal
    };

    private readonly CellState[,] _cells;

    protected Board(int size)
    {
        ValidateSize(size);
        Size = size;
        _cells = new CellState[size, size];
        Initialize();
    }

    /// <summary>Number of rows (and columns) in the board's grid.</summary>
    public int Size { get; }

    /// <summary>The shape of this board.</summary>
    public abstract BoardType Type { get; }

    /// <summary>Row/column index of the center hole.</summary>
    public int Center => Size / 2;

    /// <summary>
    /// The directions (row step, column step) in which a peg may jump on this board.
    /// Square-grid boards allow orthogonal and diagonal jumps.
    /// </summary>
    public virtual IReadOnlyList<(int Row, int Col)> Directions => SquareDirections;

    /// <summary>
    /// True when the grid position (row, col) is part of this board's shape.
    /// Callers are guaranteed that row and col are inside the grid.
    /// </summary>
    protected abstract bool IsInShape(int row, int col);

    /// <summary>
    /// Puts the board in its starting state: every hole holds a peg except the center.
    /// </summary>
    internal void Initialize()
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                _cells[row, col] = IsInShape(row, col) ? CellState.Peg : CellState.Invalid;
            }
        }

        _cells[Center, Center] = CellState.Empty;
    }

    /// <summary>True when (row, col) is inside the grid and part of the board's shape.</summary>
    public bool IsValidPosition(int row, int col) =>
        IsInGrid(row, col) && IsInShape(row, col);

    /// <summary>Returns the state of a position; positions off the board are Invalid.</summary>
    public CellState GetCell(int row, int col) =>
        IsInGrid(row, col) ? _cells[row, col] : CellState.Invalid;

    /// <summary>Number of playable holes on the board.</summary>
    public int HoleCount => CountCells(state => state != CellState.Invalid);

    /// <summary>Number of pegs currently on the board.</summary>
    public int PegCount => CountCells(state => state == CellState.Peg);

    /// <summary>
    /// A move is valid when it jumps two holes in one of this board's directions,
    /// from a peg, over a peg, into an empty hole.
    /// </summary>
    public bool IsValidMove(Move move)
    {
        int dRow = move.ToRow - move.FromRow;
        int dCol = move.ToCol - move.FromCol;
        if (dRow % 2 != 0 || dCol % 2 != 0) return false;
        if (!Directions.Contains((dRow / 2, dCol / 2))) return false;

        return GetCell(move.FromRow, move.FromCol) == CellState.Peg
            && GetCell(move.OverRow, move.OverCol) == CellState.Peg
            && GetCell(move.ToRow, move.ToCol) == CellState.Empty;
    }

    /// <summary>
    /// Performs a move: the jumping peg lands in the destination and the jumped peg is removed.
    /// Precondition: <see cref="IsValidMove"/> is true for the move.
    /// </summary>
    internal void ApplyMove(Move move)
    {
        if (!IsValidMove(move))
            throw new InvalidOperationException($"Invalid move {move}.");

        _cells[move.FromRow, move.FromCol] = CellState.Empty;
        _cells[move.OverRow, move.OverCol] = CellState.Empty;
        _cells[move.ToRow, move.ToCol] = CellState.Peg;
    }

    /// <summary>All valid moves for the peg at (row, col); empty if there is no peg there.</summary>
    public IReadOnlyList<Move> GetValidMovesFrom(int row, int col)
    {
        var moves = new List<Move>();
        if (GetCell(row, col) != CellState.Peg) return moves;

        foreach (var (dRow, dCol) in Directions)
        {
            var move = new Move(row, col, row + 2 * dRow, col + 2 * dCol);
            if (IsValidMove(move)) moves.Add(move);
        }
        return moves;
    }

    /// <summary>All valid moves on the whole board.</summary>
    public IReadOnlyList<Move> GetAllValidMoves()
    {
        var moves = new List<Move>();
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                moves.AddRange(GetValidMovesFrom(row, col));
            }
        }
        return moves;
    }

    /// <summary>True when at least one valid move remains.</summary>
    public bool HasValidMove()
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                if (GetValidMovesFrom(row, col).Count > 0) return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Sets a hole to Peg or Empty. Used by unit tests to arrange specific positions.
    /// </summary>
    internal void SetCell(int row, int col, CellState state)
    {
        if (!IsValidPosition(row, col))
            throw new ArgumentOutOfRangeException(nameof(row), $"({row},{col}) is not a hole on this board.");
        if (state == CellState.Invalid)
            throw new ArgumentException("A hole cannot be made Invalid.", nameof(state));

        _cells[row, col] = state;
    }

    /// <summary>
    /// Moves the pegs to random holes. The number of pegs stays the same; only their
    /// positions change.
    /// </summary>
    internal void ShufflePegs(Random random)
    {
        var holes = new List<(int Row, int Col)>();
        for (int row = 0; row < Size; row++)
            for (int col = 0; col < Size; col++)
                if (IsValidPosition(row, col)) holes.Add((row, col));

        int pegs = PegCount;

        // Fisher-Yates shuffle, then the first "pegs" holes get a peg.
        for (int i = holes.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (holes[i], holes[j]) = (holes[j], holes[i]);
        }

        for (int i = 0; i < holes.Count; i++)
        {
            var (row, col) = holes[i];
            _cells[row, col] = i < pegs ? CellState.Peg : CellState.Empty;
        }
    }

    // ----- Text form of the board, used by game recording and replay -----

    public const char PegChar = 'o';
    public const char EmptyChar = '.';
    public const char InvalidChar = '-';
    public const char RowSeparator = '/';

    /// <summary>
    /// The board as one line of text: rows separated by '/', with 'o' for a peg,
    /// '.' for an empty hole and '-' for a position outside the board.
    /// Example (English, size 5 start): "-ooo-/ooooo/oo.oo/ooooo/-ooo-"
    /// </summary>
    public string ToStateString()
    {
        var rows = new string[Size];
        for (int row = 0; row < Size; row++)
        {
            var chars = new char[Size];
            for (int col = 0; col < Size; col++)
            {
                chars[col] = _cells[row, col] switch
                {
                    CellState.Peg => PegChar,
                    CellState.Empty => EmptyChar,
                    _ => InvalidChar
                };
            }
            rows[row] = new string(chars);
        }
        return string.Join(RowSeparator, rows);
    }

    /// <summary>
    /// Sets every hole from a string made by <see cref="ToStateString"/>.
    /// Throws <see cref="FormatException"/> if the text does not fit this board's
    /// size and shape; the board is left unchanged in that case.
    /// </summary>
    internal void LoadState(string state)
    {
        string[] rows = state.Trim().Split(RowSeparator);
        if (rows.Length != Size)
            throw new FormatException($"Expected {Size} rows but found {rows.Length}.");

        var newCells = new CellState[Size, Size];
        for (int row = 0; row < Size; row++)
        {
            if (rows[row].Length != Size)
                throw new FormatException($"Row {row} should have {Size} positions but has {rows[row].Length}.");

            for (int col = 0; col < Size; col++)
            {
                char c = rows[row][col];
                bool isHole = IsInShape(row, col);
                newCells[row, col] = c switch
                {
                    PegChar when isHole => CellState.Peg,
                    EmptyChar when isHole => CellState.Empty,
                    InvalidChar when !isHole => CellState.Invalid,
                    _ => throw new FormatException(
                        $"'{c}' at ({row},{col}) does not match the {Type} board's shape.")
                };
            }
        }

        Array.Copy(newCells, _cells, newCells.Length);
    }

    /// <summary>
    /// Sizes must be odd (so there is a single center hole) and within [MinSize, MaxSize].
    /// </summary>
    public static bool IsValidSize(int size) =>
        size >= MinSize && size <= MaxSize && size % 2 == 1;

    private static void ValidateSize(int size)
    {
        if (!IsValidSize(size))
        {
            throw new ArgumentOutOfRangeException(
                nameof(size), size,
                $"Board size must be an odd number from {MinSize} to {MaxSize}.");
        }
    }

    private bool IsInGrid(int row, int col) =>
        row >= 0 && row < Size && col >= 0 && col < Size;

    private int CountCells(Func<CellState, bool> predicate)
    {
        int count = 0;
        foreach (CellState state in _cells)
        {
            if (predicate(state)) count++;
        }
        return count;
    }
}
