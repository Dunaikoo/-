using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static Random rnd = new Random();

    // Рекорди: име на играча -> най-добър резултат (точки)
    static Dictionary<string, int> bestScores = new Dictionary<string, int>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;
        LoadSampleData();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Игра „Познай числото“ ===");
            Console.WriteLine("1. Нова игра");
            Console.WriteLine("2. Класация топ 5");
            Console.WriteLine("3. Обратен режим (компютърът познава)");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": PlayGame(); break;
                case "2": ShowTopFive(); break;
                case "3": ReverseMode(); break;
                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    static void PlayGame()
    {
        int max = ChooseDifficulty();
        if (max == 0)
            return;

        int level = 1;
        int totalPoints = 0;
        while (true)
        {
            Console.WriteLine($"--- Ниво {level} ---");
            int attempts = GuessNumber(max);
            int points = CalculatePoints(max, attempts);
            totalPoints += points;
            Console.WriteLine($"Браво! Позна числото с {attempts} опита и получаваш {points} точки. Общо: {totalPoints}.");

            if (!AskYesNo("Следващо ниво с по-голям обхват? (д/н): "))
                break;
            level++;
            max *= 2; // след всяка победа обхватът се удвоява
        }
        Console.WriteLine($"Край на играта. Стигна до ниво {level} с общо {totalPoints} точки.");
        SaveScore(totalPoints);
    }

    static void LoadSampleData()
    {
        bestScores.Add("Иван", 1200);
        bestScores.Add("Мария", 950);
        bestScores.Add("Георги", 700);
        bestScores.Add("Елена", 430);
        bestScores.Add("Петър", 180);
    }

    // ---------- Обратен режим ----------

    // Ти мислиш число, компютърът го познава с двоично търсене:
    // всеки път пробва средата на възможния обхват и го разполовява.
    static void ReverseMode()
    {
        int max = ChooseDifficulty();
        if (max == 0)
            return;

        Console.WriteLine($"Намисли число от 1 до {max}.");
        Console.WriteLine("Отговаряй с: + (твоето е по-голямо), - (по-малко), = (позна).");

        int low = 1;
        int high = max;
        int attempts = 0;
        while (low <= high)
        {
            int guess = (low + high) / 2;
            Console.Write($"Опит {attempts + 1}: {guess}? ");
            string answer = Console.ReadLine().Trim();

            if (answer == "=")
            {
                attempts++;
                Console.WriteLine($"Познах числото {guess} с {attempts} опита!");
                return;
            }
            else if (answer == "+")
            {
                attempts++;
                low = guess + 1;
            }
            else if (answer == "-")
            {
                attempts++;
                high = guess - 1;
            }
            else
            {
                Console.WriteLine("Отговори с +, - или =. Не се брои за опит.");
            }
        }
        Console.WriteLine("Няма такова число – някой от отговорите не е бил верен.");
    }

    // ---------- Рекорди ----------

    // Пита за име и пази резултата, ако е по-добър от досегашния рекорд на играча
    static void SaveScore(int points)
    {
        Console.Write("Твоето име за класацията: ");
        string name = Console.ReadLine().Trim();
        if (name == "")
        {
            Console.WriteLine("Без име резултатът не се записва.");
            return;
        }

        if (!bestScores.ContainsKey(name))
        {
            bestScores.Add(name, points);
            Console.WriteLine("Резултатът е записан.");
        }
        else if (points > bestScores[name])
        {
            bestScores[name] = points;
            Console.WriteLine("Нов личен рекорд!");
        }
        else
        {
            Console.WriteLine($"Личният ти рекорд остава {bestScores[name]} точки.");
        }
    }

    static void ShowTopFive()
    {
        if (bestScores.Count == 0)
        {
            Console.WriteLine("Няма рекорди.");
            return;
        }

        // Копираме речника в списък и го подреждаме по точки, от най-много към най-малко
        List<KeyValuePair<string, int>> ranking = new List<KeyValuePair<string, int>>(bestScores);
        ranking.Sort((a, b) => b.Value.CompareTo(a.Value));

        Console.WriteLine("=== Топ 5 ===");
        for (int i = 0; i < ranking.Count && i < 5; i++)
            Console.WriteLine($"{i + 1}. {ranking[i].Key} – {ranking[i].Value} точки");
    }

    // Връща true, ако потребителят отговори с "д" (или "d")
    static bool AskYesNo(string question)
    {
        Console.Write(question);
        string answer = Console.ReadLine().Trim().ToLower();
        return answer == "д" || answer == "d";
    }

    // Точки = горна граница × 10 ÷ брой опити (по-труден обхват и по-малко опити = повече точки)
    static int CalculatePoints(int max, int attempts)
    {
        return max * 10 / attempts;
    }

    // Връща горната граница на обхвата или 0 при грешен избор
    static int ChooseDifficulty()
    {
        Console.WriteLine("Трудност:");
        Console.WriteLine("1. Лесно (1 до 50)");
        Console.WriteLine("2. Средно (1 до 100)");
        Console.WriteLine("3. Трудно (1 до 1000)");
        Console.Write("Избор: ");
        switch (Console.ReadLine())
        {
            case "1": return 50;
            case "2": return 100;
            case "3": return 1000;
            default:
                Console.WriteLine("Невалиден избор.");
                return 0;
        }
    }

    // Една игра: компютърът избира число от 1 до max. Връща броя опити.
    static int GuessNumber(int max)
    {
        int secret = rnd.Next(1, max + 1);
        int attempts = 0;
        Console.WriteLine($"Намислих число от 1 до {max}.");

        while (true)
        {
            int guess = ReadGuess(max);
            if (guess == -1)
                continue; // невалиден вход не се брои за опит

            attempts++;
            if (guess < secret)
                Console.WriteLine("По-голямо.");
            else if (guess > secret)
                Console.WriteLine("По-малко.");
            else
                return attempts;
        }
    }

    // Чете число от 1 до max. При грешен вход връща -1.
    static int ReadGuess(int max)
    {
        Console.Write("Твоето предположение: ");
        if (!int.TryParse(Console.ReadLine(), out int guess))
        {
            Console.WriteLine("Това не е число. Не се брои за опит.");
            return -1;
        }
        if (guess < 1 || guess > max)
        {
            Console.WriteLine($"Числото трябва да е от 1 до {max}. Не се брои за опит.");
            return -1;
        }
        return guess;
    }
}
