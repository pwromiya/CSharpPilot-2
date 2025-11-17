namespace CA2_Words;

// Manages player match results, decoupled from storage
public class Scoreboard
{
    private GameData _data; // In-memory game data
    private JsonStorage _storage; // Storage handler

    public Scoreboard(GameData data, JsonStorage storage)
    {
        _data = data;
        _storage = storage;
    }

    // Normalize player names to alphabetical order for consistent keys
    private (string A, string B) NormalizePlayerPair(string player1, string player2)
    {
        return string.Compare(player1, player2, StringComparison.OrdinalIgnoreCase) < 0
            ? (player1, player2)
            : (player2, player1);
    }

    // Add a win to the winner's record against the loser
    public void AddWin(string winnerName, string loserName)
    {
        var (pA, pB) = NormalizePlayerPair(winnerName, loserName);

        if (!_data.MatchScores.ContainsKey(pA))
            _data.MatchScores[pA] = new Dictionary<string, MatchResult>(StringComparer.OrdinalIgnoreCase);

        if (!_data.MatchScores[pA].TryGetValue(pB, out var result))
            result = new MatchResult { WinsA = 0, WinsB = 0 };

        if (winnerName.Equals(pA, StringComparison.OrdinalIgnoreCase))
            result.WinsA++;
        else
            result.WinsB++;

        _data.MatchScores[pA][pB] = result;
    }

    // Get the score for a match between two players
    public (int Player1Wins, int Player2Wins) GetMatchScore(string player1Name, string player2Name)
    {
        var (pA, pB) = NormalizePlayerPair(player1Name, player2Name);

        if (!_data.MatchScores.TryGetValue(pA, out var innerMap) ||
            !innerMap.TryGetValue(pB, out var result))
            return (0, 0);

        return player1Name.Equals(pA, StringComparison.OrdinalIgnoreCase)
            ? (result.WinsA, result.WinsB)
            : (result.WinsB, result.WinsA);
    }

    // Calculate total wins for all players across all matches
    public Dictionary<string, int> GetAllTotalScores()
    {
        var totalScores = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var outerEntry in _data.MatchScores)
        {
            string pA = outerEntry.Key;
            foreach (var innerEntry in outerEntry.Value)
            {
                string pB = innerEntry.Key;
                var result = innerEntry.Value;

                totalScores[pA] = totalScores.GetValueOrDefault(pA) + result.WinsA;
                totalScores[pB] = totalScores.GetValueOrDefault(pB) + result.WinsB;
            }
        }

        return totalScores;
    }
}
