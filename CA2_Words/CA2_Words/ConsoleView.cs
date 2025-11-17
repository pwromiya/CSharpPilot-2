// Handles all console input and output, including reading and displaying messages
using CA2_Words.Properties;
using System.Globalization;

public class ConsoleView
{
    private const int MinBasewordLenght = 8;
    private const int MaxBasewordLenght = 30;

    public void SetupEnvironment()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
    }

    // Ask user to select language and set culture
    public void SelectLanguage()
    {
        Console.WriteLine("Выберите язык / Choose language:");
        Console.WriteLine("1. Русский\n2. English (By default)");
        Console.Write("> ");
        string langChoice = Console.ReadLine();
        bool isRussian = langChoice == "1";

        Resources.Culture = isRussian ? new CultureInfo("ru-RU") : new CultureInfo("en-US");
        Console.Clear();
    }

    // Read player's name from console
    public string ReadPlayerName(int playerNumber)
    {
        Console.WriteLine($"{Resources.Player} ({playerNumber}) {Resources.EnterNameRules}");
        while (true)
        {
            string name = Console.ReadLine()?.Trim() ?? "";
            if (IsValidName(name)) return name;
            Console.WriteLine(Resources.EnterValidName);
        }
    }

    private bool IsValidName(string name)
    {
        name = name.Trim();
        foreach (char c in name)
            if (!(char.IsLetterOrDigit(c) || c == '_')) return false;
        return name.Length > 0;
    }

    public void DisplaySameNameError() => Console.WriteLine(Resources.SameNameEror);

    // Read the base word for the game
    public string ReadBaseWord()
    {
        Console.WriteLine(Resources.GameName);
        Console.WriteLine(Resources.CommandInfo);
        Console.WriteLine(Resources.CommandShowWords);
        Console.WriteLine(Resources.CommandScore);
        Console.WriteLine(Resources.CommandTotalScore);
        Console.WriteLine(Resources.Rules);

        Console.Write("> ");
        while (true)
        {
            string baseWord = Console.ReadLine()?.Trim().ToLower() ?? "";
            if (baseWord.Length >= MinBasewordLenght && baseWord.Length <= MaxBasewordLenght && baseWord.All(char.IsLetter))
                return baseWord;
            Console.WriteLine(Resources.LenEror);
            Console.Write("> ");
        }
    }

    public void DisplayBaseWord(string baseWord) => Console.WriteLine($"{Resources.BaseWord}: {baseWord}");

    // Show whose turn it is
    public void DisplayTurnInfo(string playerName, int playerNumber)
    {
        Console.WriteLine($"\n--- {Resources.Player} {playerName} ({playerNumber}){Resources.TimeWarning} ---");
        Console.Write("Your Word: ");
    }

    public void DisplayLossByTimeout(string playerName, int playerNumber) =>
        Console.WriteLine($"\n{Resources.Player} {playerName} ({playerNumber}) {Resources.LoseByTime}");

    public void DisplayLossByInterrupt(string playerName, int playerNumber) =>
        Console.WriteLine($"\n{Resources.Player} {playerName} ({playerNumber}) {Resources.LoseByInterrupt}");

    public void DisplayLossByWord(string playerName, int playerNumber) =>
        Console.WriteLine($"\n{Resources.Player} {playerName} ({playerNumber}) {Resources.LoseByWord}");

    public void DisplayUsedWords(HashSet<string> usedWords) =>
        Console.WriteLine(Resources.CurrentWords + string.Join(", ", usedWords));

    public void DisplayMatchScore(string player1Name, int player1Score, string player2Name, int player2Score) =>
        Console.WriteLine($"{Resources.ScoreMes}: {player1Name}: {player1Score}, {player2Name}: {player2Score}");

    public void DisplayTotalScores(Dictionary<string, int> totalScores)
    {
        Console.WriteLine(Resources.TotalScoreMes);
        foreach (var kv in totalScores.OrderByDescending(x => x.Value))
            Console.WriteLine($"{kv.Key}: {kv.Value}");
    }

    public void DisplayUnknownCommand() => Console.WriteLine(Resources.UnknownCommand);

    public void DisplayGameEnd() => Console.WriteLine("\n" + Resources.GameEnd);

    // Read user input character-by-character with timeout
    public string ReadWord(Func<bool> isTimerRunning)
    {
        string input = "";
        while (isTimerRunning())
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return input.Trim().ToLower(); }
                else if (key.Key == ConsoleKey.Backspace && input.Length > 0) { input = input[..^1]; Console.Write("\b \b"); }
                else if (!char.IsControl(key.KeyChar)) { input += key.KeyChar; Console.Write(key.KeyChar); }
            }
            Thread.Sleep(10); // Reduce CPU usage
        }
        Console.WriteLine();
        return null;
    }
}
