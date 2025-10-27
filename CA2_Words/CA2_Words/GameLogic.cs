using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Timers;
using Timer = System.Timers.Timer;


namespace CA2_Words
{
    internal class GameLogic
    {
        private GameData data;
        private string fileName = "gameData.json";


        private bool isRussian = true;
        private readonly HashSet<string> usedWords = new HashSet<string>();


        private string lang(string ru, string en) => isRussian ? ru : en;


        private string playerName1;
        private string playerName2;

        private int currentPlayer = 1;
        private bool timeOut = false;
        public void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Обработчики закрытия приложения
            Console.CancelKeyPress += (sender, e) =>
            {
                // Засчитываем поражение текущему игроку
                AddScore(currentPlayer == 1 ? playerName2 : playerName1);
                SaveData();
                Console.WriteLine(lang($"Игра прервана, проиграл игрок ({currentPlayer}) {(currentPlayer == 1? playerName1 : playerName2)}.", $"The game was interrupted, the player ({currentPlayer}), named {(currentPlayer == 1 ? playerName1 : playerName2)} lost."));
                Environment.Exit(0);
            };

            AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
            {
                // Засчитываем поражение текущему игроку
                AddScore(currentPlayer == 1 ? playerName2 : playerName1);
                SaveData();
            };

            // Выбор языка
            Console.WriteLine("Выберите язык / Choose language:");
            Console.WriteLine("1. Русский\n2. English (By default)");
            Console.Write("> ");
            string langChoice = Console.ReadLine();
            isRussian = langChoice == "1";
            Console.Clear();

            // Ввод имен игроков
            playerName1 = ReadPlayerName(1);
            Console.Clear();

            playerName2 = ReadPlayerName(2);
            while (playerName1 == playerName2)
            {
                if (playerName2 == playerName1)
                {
                    Console.WriteLine(lang("Нельзя ввести имя первого игрока", "Cannot enter first player name"));
                }
                playerName2 = ReadPlayerName(2);

            }
            Console.Clear();


            // Загрузка данных из файла
            LoadData();

            Console.WriteLine(lang("=== Игра в Слова ===", "=== Word Game ==="));
            Console.WriteLine(lang("Предусмотрены такие команды:\n/show-words – показать все введенные обоими пользователями слова в текущей игре;\n/score – показать общий счет по играм для текущих игроков;\n/total-score – показать общий счет для всех игроков.  ", ""));
            Console.WriteLine(lang("Введите начальное слово (8-30 букв)", "Enter a base word (8-30 letters)"));
            Console.Write("> ");

            string baseWord;
            while (true)
            {
                baseWord = Console.ReadLine()?.Trim().ToLower() ?? "";

                if (baseWord.Length >= 8 && baseWord.Length <= 30 && baseWord.All(char.IsLetter))
                    break;
                else
                    Console.WriteLine(lang("Недопустимая длина слова или используются недопустимые символы",
                                           "Invalid length or characters"));
            }

            Console.WriteLine(lang($"Базовое слово: {baseWord}", $"Base word: {baseWord}"));


            bool isGameRunning = true;

            while (isGameRunning)
            {
                Console.WriteLine(lang(
                    $"Игрок ({currentPlayer}) {(currentPlayer == 1? playerName1 : playerName2)}, у вас 10 секунд на ввод слова:",
                    $"Player ({currentPlayer}) {(currentPlayer == 1 ? playerName1 : playerName2)}, you have 10 seconds to enter a word:"
                ));

                string currentWord = null;

                // Таймер на 10 секунд
                using (Timer timer = new Timer(10000))
                {
                    timer.Elapsed += (sender, args) =>
                    {
                        timer.Stop();
                        Console.WriteLine(lang(
                            $"Время вышло! Игрок ({currentPlayer}) {(currentPlayer == 1 ? playerName1 : playerName2)} проиграл.",
                            $"Time is up! Player ({currentPlayer}) {(currentPlayer == 1 ? playerName1 : playerName2)} loses."
                        ));
                        timeOut = true;
                        //Environment.Exit(0); // мгновенный выход
                    };

                    timer.AutoReset = false;
                    timer.Start();

                    // Ввод слова
                    currentWord = ReadWord();

                    timer.Stop();

                    if (timeOut)
                    {
                        AddScore(currentPlayer == 1 ? playerName2 : playerName1); // поражение текущего игрока
                        SaveData();
                        break;
                    }

                    // Обработка команд
                    if (currentWord.StartsWith("/"))
                    {
                        ProcessCommand(currentWord);
                        continue;
                    }

                    // Проверка слова
                    if (string.IsNullOrEmpty(currentWord) || !IsWordFromBase(currentWord, baseWord) || usedWords.Contains(currentWord))
                    {
                        Console.WriteLine(lang(
                            $"Игрок ({currentPlayer}) {(currentPlayer == 1 ? playerName1 : playerName2)} ввел неверное слово. Проигрыш!",
                            $"Player ({currentPlayer}) {(currentPlayer == 1 ? playerName1 : playerName2)} entered an invalid word. You lose!"
                        ));
                        break; // выход из игры
                    }

                    usedWords.Add(currentWord);
                    currentPlayer = currentPlayer == 1 ? 2 : 1; // смена игрока
                }
            }

            Console.WriteLine(lang("\nИгра окончена!", "\nGame over!"));
        }


        // Ввод имени игрока
        private string ReadPlayerName(int playerNumber)
        {
            Console.WriteLine(lang($"Игрок {playerNumber} введите свое имя (буквы, цифры, \"_\"):", $"Player {playerNumber}, enter your name (letters, digits, \"_\")"));
            while (true)
            {
                string name = Console.ReadLine()?.Trim() ?? "";
                if (IsValidName(name))
                    return name;
                else
                    Console.WriteLine(lang("Введите допустимое имя", "Enter a valid name"));
            }
        }




        // Проверка допустимо ли имя игрока
        private bool IsValidName(string name)
        {
            name = name.Trim();
            foreach (char c in name)
            {
                if (!(char.IsLetter(c) || char.IsDigit(c) || c == '_'))
                {
                    return false; // нашли недопустимый символ
                }
            }
            return name.Length > 0; // если строка не пустая — имя допустимо
        }


        // Функция для посимвольного ввода слова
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

        // Проверка, состоит ли слово из букв базового слова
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


        // Метод загрузки данных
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
                    data = new GameData(); // если файл поврежден
                }
            }
            else
            {
                data = new GameData();
            }
        }

        // Метод сохранения данных
        private void SaveData()
        {
            try
            {
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(fileName, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine(lang("Ошибка при сохранении данных: ", "Error saving data: ") + ex.Message);
            }
        }

        // Метод добавления счета
        private void AddScore(string player)
        {
            if (data.PlayerScores.ContainsKey(player))
                data.PlayerScores[player]++;
            else
                data.PlayerScores[player] = 1;
        }

        // Определение и выполнение введенной команды
        private void ProcessCommand(string cmd)
        {
            switch (cmd)
            {
                case "/show-words":
                    Console.WriteLine(lang("Слова текущей игры: ", "Current game words: ") + string.Join(", ", usedWords));
                    break;
                case "/score":
                    Console.WriteLine($"{playerName1}: {GetScore(playerName1)}, {playerName2}: {GetScore(playerName2)}");
                    break;
                case "/total-score":
                    foreach (var kv in data.PlayerScores)
                        Console.WriteLine($"{kv.Key}: {kv.Value}");
                    break;
                default:
                    Console.WriteLine(lang("Неизвестная команда", "Unknown command"));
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
