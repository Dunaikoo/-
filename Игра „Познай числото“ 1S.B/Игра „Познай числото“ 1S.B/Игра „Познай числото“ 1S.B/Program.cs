using System;
using System.Collections.Generic;
using System.Text;

namespace GuessTheNumber
{
    internal class Program
    {
        
        static Dictionary<string, int> playerRecords = new Dictionary<string, int>();
        static List<string> gameHistory = new List<string>();
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            LoadSampleData();

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n=== ИГРА „ПОЗНАЙ ЧИСЛОТО“ ===");
                Console.WriteLine("1. Нова игра");
                Console.WriteLine("2. История на игрите и примерни рекорди");
                Console.WriteLine("3. Изход");
                Console.Write("Изберете опция (1-3): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayGame();
                        break;
                    case "2":
                        ShowHistoryAndRecords();
                        break;
                    case "3":
                        Console.WriteLine("Довиждане!");
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Невалиден избор! Моля, въведете 1, 2 или 3.");
                        break;
                }
            }
        }

       
        static void LoadSampleData()
        {
            playerRecords["Иван"] = 150;
            playerRecords["Мария"] = 220;
            playerRecords["Георги"] = 180;
            playerRecords["Елена"] = 300;
            playerRecords["Петър"] = 120;

            gameHistory.Add("Иван - трудност: Средно (1-100), опити: 6");
            gameHistory.Add("Мария - трудност: Лесно (1-50), опити: 4");
            gameHistory.Add("Георги - трудност: Трудно (1-1000), опити: 11");
            gameHistory.Add("Елена - трудност: Лесно (1-50), опити: 3");
            gameHistory.Add("Петър - трудност: Средно (1-100), опити: 8");
        }

        
        static int SelectDifficulty(out string difficultyName)
        {
            while (true)
            {
                Console.WriteLine("\nИзберете трудност:");
                Console.WriteLine("1. Лесно (1 до 50)");
                Console.WriteLine("2. Средно (1 до 100)");
                Console.WriteLine("3. Трудно (1 до 1000)");
                Console.Write("Вашият избор: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        difficultyName = "Лесно";
                        return 50;
                    case "2":
                        difficultyName = "Средно";
                        return 100;
                    case "3":
                        difficultyName = "Трудно";
                        return 1000;
                    default:
                        Console.WriteLine("Невалидна трудност! Въведете 1, 2 или 3.");
                        break;
                }
            }
        }

       
        static void PlayGame()
        {
            int maxRange = SelectDifficulty(out string difficultyName);
            int secretNumber = rnd.Next(1, maxRange + 1);
            int attempts = 0;
            bool isGuessed = false;

            Console.WriteLine($"\nКомпютърът избра число между 1 и {maxRange}. Опитайте да го познаете!");

            while (!isGuessed)
            {
                Console.Write($"Въведете предположение (1 - {maxRange}): ");
                string input = Console.ReadLine();

                
                if (!int.TryParse(input, out int guess))
                {
                    Console.WriteLine("Грешка: Моля, въведете валидно цяло число! (Този ход не се брои)");
                    continue;
                }

                
                if (guess < 1 || guess > maxRange)
                {
                    Console.WriteLine($"Грешка: Числото трябва да е между 1 и {maxRange}! (Този ход не се брои)");
                    continue;
                }

                attempts++;

                if (guess < secretNumber)
                {
                    Console.WriteLine("По-голямо!");
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("По-малко!");
                }
                else
                {
                    Console.WriteLine($"\nПоздравления! Познахте числото {secretNumber} от {attempts} опита!");
                    isGuessed = true;

                  
                    gameHistory.Add($"Играч - трудност: {difficultyName} (1-{maxRange}), опити: {attempts}");
                }
            }
        }

       
        static void ShowHistoryAndRecords()
        {
            if (gameHistory.Count == 0 && playerRecords.Count == 0)
            {
                Console.WriteLine("Все още няма налични записи.");
                return;
            }

            Console.WriteLine("\n--- История на игрите ---");
            foreach (string entry in gameHistory)
            {
                Console.WriteLine("- " + entry);
            }

            Console.WriteLine("\n--- Примерни рекорди (Точки за Част 2) ---");
            foreach (var record in playerRecords)
            {
                Console.WriteLine($"{record.Key}: {record.Value} т.");
            }
        }
    }
}
