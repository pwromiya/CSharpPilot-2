using CA2_Words.Properties;
using System.Globalization;
using System.Text.Json;
using Timer = System.Timers.Timer;


namespace CA2_Words
{
    internal class GameLogic
    {
        private GameData data;
        private string fileName = "gameData.json";


        private bool isRussian = true;
        private readonly HashSet<string> usedWords = new HashSet<string>();

        private string playerName1;
        private string playerName2;

        private int currentPlayer = 1;
        private bool timeOut = false;
        public void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Application close handlers
            Console.CancelKeyPress += (sender, e) =>
            {
                // We count the loss to the current player for interrupting the game
                AddScore(currentPlayer == 1 ? playerName2 : playerName1);
                SaveData();
                Console.WriteLine($"{Resources.Player} {(currentPlayer == 1 ? playerName1 : playerName2)} ({currentPlayer}) {Resources.LoseByInterrupt}");
                Environment.Exit(0);
            };

            AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
            {
                // We count the loss to the current player as an exit
                AddScore(currentPlayer == 1 ? playerName2 : playerName1);
                SaveData();
            };

            // Language selection
            Console.WriteLine("Выберите язык / Choose language:");
            Console.WriteLine("1. Русский\n2. English (By default)");
            Console.Write("> ");
            string langChoice = Console.ReadLine();
            isRussian = langChoice == "1";


            if (isRussian)
            {
                Resources.Culture = new CultureInfo("ru-RU");
            }
            else
            {
                Resources.Culture = new CultureInfo("en-US");
            }

            Console.Clear();

            // Entering player names
            playerName1 = ReadPlayerName(1);
            Console.Clear();

            playerName2 = ReadPlayerName(2);
            while (playerName1 == playerName2)
            {
                if (playerName2 == playerName1)
                {
                    Console.WriteLine(Resources.SameNameEror);
                }
                playerName2 = ReadPlayerName(2);

            }
            Console.Clear();


            // Loading data from a file
            LoadData();

            Console.WriteLine(Resources.GameName);
            Console.WriteLine(Resources.CommandInfo);
            Console.WriteLine(Resources.CommandShowWords);
            Console.WriteLine(Resources.CommandScore);
            Console.WriteLine(Resources.CommandTotalScore);
            Console.WriteLine(Resources.Rules);

            Console.Write("> ");

            string baseWord;
            while (true)
            {
                baseWord = Console.ReadLine()?.Trim().ToLower() ?? "";

                if (baseWord.Length >= 8 && baseWord.Length <= 30 && baseWord.All(char.IsLetter))
                    break;
                else
                    Console.WriteLine(Resources.LenEror);
            }

            Console.WriteLine($"{Resources.BaseWord}: {baseWord}");

            bool isGameRunning = true;

            while (isGameRunning)
            {
                Console.WriteLine($"{Resources.Player} {(currentPlayer == 1 ? playerName1 : playerName2)} ({currentPlayer}){Resources.TimeWarning}");

                string currentWord = null;

                // 10 second timer
                using (Timer timer = new Timer(10000))
                {
                    timer.Elapsed += (sender, args) =>
                    {
                        timer.Stop();
                        Console.WriteLine($"{Resources.Player} {(currentPlayer == 1 ? playerName1 : playerName2)} ({currentPlayer}) {Resources.LoseByTime}");
                        timeOut = true;
                    };

                    timer.AutoReset = false;
                    timer.Start();

                    // Entering a word
                    currentWord = ReadWord();

                    timer.Stop();

                    if (timeOut)
                    {
                        AddScore(currentPlayer == 1 ? playerName2 : playerName1); // Current player's defeat by time
                        SaveData();
                        break;
                    }

                    // Command Processing
                    if (currentWord.StartsWith("/"))
                    {
                        ProcessCommand(currentWord);
                        continue;
                    }

                    // Word check
                    if (string.IsNullOrEmpty(currentWord) || !IsWordFromBase(currentWord, baseWord) || usedWords.Contains(currentWord))
                    {
                        Console.WriteLine($"{Resources.Player} {(currentPlayer == 1 ? playerName1 : playerName2)} ({currentPlayer}) {Resources.LoseByWord}");
                        break; // Quitting the game
                    }

                    usedWords.Add(currentWord);
                    currentPlayer = currentPlayer == 1 ? 2 : 1; // Player change
                }
            }
            Console.WriteLine(Resources.GameEnd);
        }


        // Entering a player name
        private string ReadPlayerName(int playerNumber)
        {
            Console.WriteLine($"{Resources.Player} ({playerNumber}) {Resources.EnterNameRules}");
            while (true)
            {
                string name = Console.ReadLine()?.Trim() ?? "";
                if (IsValidName(name))
                    return name;
                else
                    Console.WriteLine(Resources.EnterValidName);
            }
        }




        // Checking if a player's name is valid
        private bool IsValidName(string name)
        {
            name = name.Trim();
            foreach (char c in name)
            {
                if (!(char.IsLetter(c) || char.IsDigit(c) || c == '_'))
                {
                    return false; // found an invalid character
                }
            }
            return name.Length > 0; // If the string is not empty, the name is valid.
        }


        // Function for entering a word character by character
        private string ReadWord()
        {
            string input = "";
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true);
                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        break;
                    }
                    else if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                    {
                        input = input[..^1];
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        input += key.KeyChar;
                        Console.Write(key.KeyChar);
                    }
                }
                Thread.Sleep(10);
            }
            return input.Trim().ToLower();
        }

        // Checking if a word consists of the letters of a base word
        private bool IsWordFromBase(string currentWord, string baseWord)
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


        // Data loading method
        private void LoadData()
        {
            if (File.Exists(fileName))
            {
                string jsonText = File.ReadAllText(fileName);
                try
                {
                    data = JsonSerializer.Deserialize<GameData>(jsonText) ?? new GameData();
                }
                catch
                {
                    data = new GameData(); // if the file is damaged
                }
            }
            else
            {
                data = new GameData();
            }
        }

        // Data saving method
        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(fileName, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine(Resources.SavingEror + ex.Message);
            }
        }

        // Account adding method
        private void AddScore(string player)
        {
            if (data.PlayerScores.ContainsKey(player))
                data.PlayerScores[player]++;
            else
                data.PlayerScores[player] = 1;
        }

        // Identifying and executing the entered command
        private void ProcessCommand(string cmd)
        {
            switch (cmd)
            {
                case "/show-words":
                    Console.WriteLine(Resources.CurrentWords + string.Join(", ", usedWords));
                    break;
                case "/score":
                    Console.WriteLine($"{playerName1}: {GetScore(playerName1)}, {playerName2}: {GetScore(playerName2)}");
                    break;
                case "/total-score":
                    foreach (var kv in data.PlayerScores)
                        Console.WriteLine($"{kv.Key}: {kv.Value}");
                    break;
                default:
                    Console.WriteLine(Resources.UnknownCommand);
                    break;
            }
        }

        // Получение счета игрока из файла
        private int GetScore(string player)
        {
            return data.PlayerScores.ContainsKey(player) ? data.PlayerScores[player] : 0;
        }
    }
}
