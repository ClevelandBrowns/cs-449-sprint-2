namespace PegSolitaire.Core;

/// <summary>
/// The player's rating when a game ends, based on the number of pegs left.
/// </summary>
public enum Rating
{
    Outstanding,   // 1 peg left
    VeryGood,      // 2 pegs left
    Good,          // 3 pegs left
    Average        // 4 or more pegs left
}

public static class RatingExtensions
{
    /// <summary>Rating for a given number of remaining pegs.</summary>
    public static Rating FromPegsLeft(int pegsLeft) => pegsLeft switch
    {
        <= 1 => Rating.Outstanding,
        2 => Rating.VeryGood,
        3 => Rating.Good,
        _ => Rating.Average
    };

    /// <summary>Human-readable name, e.g. "Very Good".</summary>
    public static string ToDisplayString(this Rating rating) => rating switch
    {
        Rating.Outstanding => "Outstanding",
        Rating.VeryGood => "Very Good",
        Rating.Good => "Good",
        _ => "Average"
    };
}
