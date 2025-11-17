// Main program orchestrating game flow using MVC and storage
using CA2_Words;

internal class Program
{
    private const string FileName = "gameData.json";
    private GameLogic _gameLogic;
    private JsonStorage _storage;
    private ConsoleView _view;
    private Scoreboard _scoreboard;
    private GameData _data; // Loaded game data reference

    static void Main(string[] args)
    {
        new Program().Run(); // Start the game
    }

    public void Run()
    {
        _view = new ConsoleView();
        _storage = new JsonStorage(FileName);

        // Setup console and select language
        _view.SetupEnvironment();
        _view.SelectLanguage();

        // Load saved data and initialize components
        _data = _storage.LoadData();
        _scoreboard = new Scoreboard(_data, _storage);
        _gameLogic = new GameLogic(_scoreboard, _view);

        // Handle Ctrl+C to save data and count loss
        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            if (_gameLogic != null && _data != null)
            {
                _scoreboard.AddWin(_gameLogic.WinningPlayerName, _gameLogic.LosingPlayerName);
                _storage.SaveData(_data);
                _view.DisplayLossByInterrupt(_gameLogic.LosingPlayerName, _gameLogic.CurrentPlayerNumber);
            }
            Environment.Exit(0);
        };

        // Read player names
        string playerName1 = ReadPlayerName(1);
        Console.Clear();
        string playerName2 = ReadPlayerName(2, playerName1);
        Console.Clear();

        _gameLogic.SetPlayerNames(playerName1, playerName2);

        // Read base word
        string baseWord = _view.ReadBaseWord();
        _gameLogic.SetBaseWord(baseWord);
        _view.DisplayBaseWord(baseWord);

        // Main game loop
        RunGameLoop();

        // End of game
        _view.DisplayGameEnd();
    }

    private string ReadPlayerName(int playerNumber, string? player1Name = null)
    {
        string? name = null;
        if (playerNumber == 1)
        {
            name = _view!.ReadPlayerName(1);
        }
        else
        {
            string name1 = player1Name
                ?? throw new InvalidOperationException("Player 1 name must be provided when reading Player 2 name.");
            do
            {
                name = _view!.ReadPlayerName(2);
                if (name1.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    _view.DisplaySameNameError();
                }
            } while (name1.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        return name!;
    }

    private void RunGameLoop()
    {
        bool isGameRunning = true;
        while (isGameRunning)
        {
            // Show current player's turn
            _view!.DisplayTurnInfo(_gameLogic!.CurrentPlayerName, _gameLogic.CurrentPlayerNumber);

            // Read player input with timer
            string? currentWord = _gameLogic.ReadWordWithTimer();

            if (_gameLogic.TimeOut)
            {
                // Handle timeout loss
                _gameLogic.HandleTimeOut();
                _storage!.SaveData(_data!);
                isGameRunning = false;
                continue;
            }

            if (currentWord != null && currentWord.StartsWith('/'))
            {
                // Process command
                _gameLogic.ProcessCommand(currentWord);
                continue;
            }

            // Validate word, end game if invalid
            if (!_gameLogic.CheckAndUseWord(currentWord ?? ""))
            {
                _storage!.SaveData(_data!);
                isGameRunning = false;
            }
        }
    }
}
