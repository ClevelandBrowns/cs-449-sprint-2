namespace PegSolitaire.Core;

/// <summary>
/// Creates the correct <see cref="Board"/> subclass for a board type.
/// </summary>
public static class BoardFactory
{
    public static Board Create(BoardType type, int size) => type switch
    {
        BoardType.English => new EnglishBoard(size),
        BoardType.Hexagon => new HexagonBoard(size),
        BoardType.Diamond => new DiamondBoard(size),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown board type.")
    };
}
