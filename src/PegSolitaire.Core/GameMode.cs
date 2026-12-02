namespace PegSolitaire.Core;

/// <summary>
/// Who makes the moves in a game.
/// </summary>
public enum GameMode
{
    /// <summary>A human player makes every move.</summary>
    Manual,

    /// <summary>The computer makes random valid moves.</summary>
    Automated
}
