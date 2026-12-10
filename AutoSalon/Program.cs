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
            double[] prices = new double[Capacity];
            int count = 0;
            
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunTabulation(); Pause(); break;
                    case "3": RunSalesTable(); Pause(); break;
                    case "4":
                        double newPrice = ReadDouble("Введіть ціну авто (тис. $): ", 0.1, 10000.0);
                        AddValue(prices, ref count, newPrice, Capacity);
                        Console.WriteLine($"Кількість записів: {count}");
                        Pause();
                        break;
                    case "5": PrintValues(prices, count); Pause(); break;
                    case "0": Console.WriteLine("До побачення."); running = false; break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }
        // Виведення головного меню застосунку
        static void ShowMenu()
        {
            Console.WriteLine("--- Автосалон ---");
            Console.WriteLine("1 - про програму");
            Console.WriteLine("2 - таблиця вартості кредитування авто за тривалістю");
            Console.WriteLine("3 - продажі моделей за місяцями");
            Console.WriteLine("4 - додати ціну авто");
            Console.WriteLine("5 - показати список цін");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }
        
        // Пункт 1: довідка про тему, сутності, поля та підсумкову величину
        static void ShowAbout()
        {
            Console.WriteLine("Тема №16: «Автосалон»");
            Console.WriteLine("Сутності: Користувач, Автомобіль, Модель (довідник).");
            Console.WriteLine("Головна сутність: Автомобіль (полів: 8).");
            Console.WriteLine("Перелік полів сутності «Автомобіль»:");
            Console.WriteLine("  1. VIN (string)");
            Console.WriteLine("  2. Марка (string)");
            Console.WriteLine("  3. Код моделі з довідника (int)");
            Console.WriteLine("  4. Рік випуску (int)");
            Console.WriteLine("  5. Пробіг (int)");
            Console.WriteLine("  6. Колір (string)");
            Console.WriteLine("  7. Ціна (double)");
            Console.WriteLine("  8. Чи проданий (bool)");
            Console.WriteLine("Підсумкова величина: середня ціна за марками та кількість авто, проданих за місяць.");
        }
        
        // Зчитування меж і запуск табулювання
        static void RunTabulation()
        {
            Console.WriteLine("Табулювання повної вартості авто у кредит (тис. $) залежно від терміну (років).");
            Console.WriteLine();

            double from = ReadDouble("Введіть початковий термін у роках (наприклад, 0,5): ", 0.1, 30.0);
            double to = ReadDouble("Введіть кінцевий термін у роках (наприклад, 4,5): ", from, 50.0);
            double step = ReadDouble("Введіть крок у роках (наприклад, 0,5): ", 0.05, to);

            PrintTabulationTable(from, to, step);
        }

        // Табулювання функції з трьома параметрами: початок, кінець і крок
        static void PrintTabulationTable(double from, double to, double step)
        {
            if (step <= 0 || to < from)
            {
                Console.WriteLine("Помилка: некоректні межі або крок табулювання.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Термін, р.",12}{"Вартість, тис. $",20}");

            for (double t = from; t <= to + 1e-9; t += step)
            {
                double totalCost = CalculateCreditCost(25.0, t);
                Console.WriteLine($"{t,12:F2}{totalCost,20:F2}");
            }
        }

        // Обчислення повної вартості авто в кредит (лише повертає значення)
        static double CalculateCreditCost(double basePrice, double years)
        {
            return basePrice + 1.8 * years + 0.5 * Math.Sqrt(years);
        }

        // Зчитування розмірів і запуск таблиці продажів
        static void RunSalesTable()
        {
            int rows = ReadInt("Введіть кількість моделей (рядків): ", 1, 50);
            int cols = ReadInt("Введіть кількість місяців (стовпців): ", 1, 24);

            PrintSalesTable(rows, cols);
        }

        // Побудова таблиці з двома входами (моделі × місяці)
        static void PrintSalesTable(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків і стовпців має бути більшою за нуль.");
                return;
            }

            Console.WriteLine();

            int[] colSums = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Модель \\ Міс",-14}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"Міс " + col,8}");
            }
            Console.WriteLine($"{"Разом",10}");

            for (int row = 1; row <= rows; row++)
            {
                int rowSum = 0;
                Console.Write($"{"Модель " + row,-14}");

                for (int col = 1; col <= cols; col++)
                {
                    int sold = CalculateMonthlySales(row, col);
                    Console.Write($"{sold,8}");

                    rowSum += sold;
                    colSums[col - 1] += sold;
                }

                grandTotal += rowSum;
                Console.WriteLine($"{rowSum,10}");
            }

            Console.Write($"{"Підсумок",-14}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colSums[col],8}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }

        // Обчислення кількості продажів для моделі за конкретний місяць
        static int CalculateMonthlySales(int modelNumber, int monthNumber)
        {
            return modelNumber * 2 + monthNumber;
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
        
        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
            Console.WriteLine("Ціну додано.");
        }

        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список цін порожній.");
                return;
            }

            Console.WriteLine($"{"№",4}{"Ціна, тис. $",16}");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4}{values[i],16:F2}");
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