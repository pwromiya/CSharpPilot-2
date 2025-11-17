// Handles all game logic, state, and rules, separate from UI and storage
using CA2_Words;

public class GameLogic
{
    private readonly Scoreboard _scoreboard;
    private readonly ConsoleView _view;

    private string _baseWord = "";
    private readonly HashSet<string> _usedWords = new(StringComparer.OrdinalIgnoreCase);

    private readonly Player _player1 = new();
    private readonly Player _player2 = new();
    private int _currentPlayer = 1;

    private const int RoundTime = 10000; // Turn timeout (10 seconds)
    private System.Timers.Timer _timer;

    public bool TimeOut { get; private set; } = false;

    // Current player info
    public string CurrentPlayerName => _currentPlayer == 1 ? _player1.Name : _player2.Name;
    public int CurrentPlayerNumber => _currentPlayer;
    public string WinningPlayerName => _currentPlayer == 1 ? _player2.Name : _player1.Name;
    public string LosingPlayerName => _currentPlayer == 1 ? _player1.Name : _player2.Name;

    public GameLogic(Scoreboard scoreboard, ConsoleView view)
    {
        _scoreboard = scoreboard;
        _view = view;
    }

    public void SetPlayerNames(string name1, string name2)
    {
        _player1.Name = name1;
        _player2.Name = name2;
    }

    public void SetBaseWord(string word)
    {
        _baseWord = word.Trim().ToLower();
    }

    // Handle turn timeout and award win to other player
    public void HandleTimeOut()
    {
        string winner = _currentPlayer == 1 ? _player2.Name : _player1.Name;
        string loser = _currentPlayer == 1 ? _player1.Name : _player2.Name;

        _scoreboard.AddWin(winner, loser);
        _view.DisplayLossByTimeout(loser, _currentPlayer);
    }

    // Execute command input
    public bool ProcessCommand(string cmd)
    {
        switch (cmd.ToLower())
        {
            case "/show-words":
                _view.DisplayUsedWords(_usedWords);
                return true;
            case "/score":
                var (p1Score, p2Score) = _scoreboard.GetMatchScore(_player1.Name, _player2.Name);
                _view.DisplayMatchScore(_player1.Name, p1Score, _player2.Name, p2Score);
                return true;
            case "/total-score":
                var totalScores = _scoreboard.GetAllTotalScores();
                _view.DisplayTotalScores(totalScores);
                return true;
            default:
                _view.DisplayUnknownCommand();
                return true;
        }
    }

    // Validate word and update game state
    public bool CheckAndUseWord(string currentWord)
    {
        if (string.IsNullOrEmpty(currentWord))
        {
            _view.DisplayLossByWord(CurrentPlayerName, CurrentPlayerNumber);
            _scoreboard.AddWin(WinningPlayerName, LosingPlayerName);
            return false;
        }

        if (!IsWordFromBase(currentWord, _baseWord) || _usedWords.Contains(currentWord))
        {
            _view.DisplayLossByWord(CurrentPlayerName, CurrentPlayerNumber);
            _scoreboard.AddWin(WinningPlayerName, LosingPlayerName);
            return false;
        }

        _usedWords.Add(currentWord);
        SwitchPlayer();
        return true;
    }

    private void SwitchPlayer()
    {
        _currentPlayer = _currentPlayer == 1 ? 2 : 1;
        TimeOut = false;
    }

    // Check if word can be made from base letters
    private static bool IsWordFromBase(string currentWord, string baseWord)
    {
        var baseLetters = baseWord.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        foreach (char c in currentWord)
        {
            if (!baseLetters.ContainsKey(c)) return false;
            baseLetters[c]--;
            if (baseLetters[c] < 0) return false;
        }
        return true;
    }

    // Read word from console with timer
    public string? ReadWordWithTimer()
    {
        string? currentWord = null;
        TimeOut = false;

        _timer = new System.Timers.Timer(RoundTime) { AutoReset = false };
        _timer.Elapsed += (_, __) => TimeOut = true;
        _timer.Start();

        currentWord = _view.ReadWord(() => _timer != null && _timer.Enabled);

        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;

        if (currentWord == null && TimeOut) return null;
        return currentWord;
    }
}
