namespace PegSolitaire.Core;

/// <summary>
/// Sets up a new game of the chosen mode, board type and size.
/// </summary>
public static class GameFactory
{
    /// <summary>
    /// Creates a new game with a freshly initialized board. Throws
    /// <see cref="ArgumentOutOfRangeException"/> if the size is not valid.
    /// </summary>
    public static SolitaireGame Create(GameMode mode, BoardType type, int size, Random? random = null)
    {
        Board board = BoardFactory.Create(type, size);
        return mode switch
        {
            GameMode.Manual => new ManualGame(board, random),
            GameMode.Automated => new AutomatedGame(board, random),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown game mode.")
        };
    }
}
