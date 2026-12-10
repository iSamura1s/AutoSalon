using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] vins = new string[Capacity];
            string[] brands = new string[Capacity];
            int[] modelIds = new int[Capacity];
            int[] years = new int[Capacity];
            int[] mileages = new int[Capacity];
            string[] colors = new string[Capacity];
            double[] prices = new double[Capacity];
            bool[] isSold = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "2": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "3": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "4": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "5": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "6": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "7": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "0": Console.WriteLine("До побачення."); running = false; break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        // Виведення головного меню застосунку
        static void ShowMenu()
        {
            Console.WriteLine("--- Автосалон ---");
            Console.WriteLine("1 - показати всі записи");
            Console.WriteLine("2 - додати запис");
            Console.WriteLine("3 - знайти за умовою (поки не зроблено)");
            Console.WriteLine("4 - змінити запис (поки не зроблено)");
            Console.WriteLine("5 - видалити запис (поки не зроблено)");
            Console.WriteLine("6 - зведена таблиця (поки не зроблено)");
            Console.WriteLine("7 - заповнити тестовими даними");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        // Зчитування дробового числа в заданих межах із повторним запитом при помилці
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть коректне число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min:F2} до {max:F2}.");
                    continue;
                }

                return value;
            }
        }

        // Зчитування цілого числа в заданих межах із повторним запитом при помилці
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть коректне ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        // Зчитування непорожнього тексту (не коротшого за 2 символи)
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Trim().Length < 2)
                {
                    Console.WriteLine("Помилка: введіть текст (не коротший за 2 символи).");
                    continue;
                }

                return input.Trim();
            }
        }

        // Зчитування логічного значення ("так" або "ні" у будь-якому регістрі)
        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input != null)
                {
                    string normalized = input.Trim().ToLower();
                    if (normalized == "так") return true;
                    if (normalized == "ні") return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        // Пауза перед поверненням у меню та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}