namespace PegSolitaire.Core;

/// <summary>
/// A game in which a human player chooses every move.
/// </summary>
public class ManualGame : SolitaireGame
{
    public ManualGame(Board board, Random? random = null) : base(board, random) { }

    public override GameMode Mode => GameMode.Manual;

    /// <summary>
    /// Tries to jump the peg at (fromRow, fromCol) to (toRow, toCol).
    /// Returns false and leaves the board unchanged if the move is not valid
    /// or the game is already over.
    /// </summary>
    public bool TryMove(int fromRow, int fromCol, int toRow, int toCol) =>
        PerformMove(new Move(fromRow, fromCol, toRow, toCol));
}
