// Stores the wins for a pair of players
public class MatchResult
{
    public int WinsA { get; set; } // Wins for the first player in the pair
    public int WinsB { get; set; } // Wins for the second player in the pair
}

// Represents all game data, including scores for all player pairs
public class GameData
{
    public Dictionary<string, Dictionary<string, MatchResult>> MatchScores { get; set; } =
        new Dictionary<string, Dictionary<string, MatchResult>>(StringComparer.OrdinalIgnoreCase); // Nested dictionary keyed by player names
}
