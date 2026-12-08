using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Встановлення UTF-8
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            // Головний цикл меню: програма працює, доки користувач не обере вихід
            while (running)
            {
                Console.WriteLine("--- Автосалон ---");
                Console.WriteLine("1 - про програму");
                Console.WriteLine("2 - таблиця вартості кредитування авто за тривалістю");
                Console.WriteLine("3 - продажі моделей за місяцями");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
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
        
        // Пункт 2: табулювання вартості авто в кредит залежно від тривалості
        static void ShowTabulationTable()
        {
            Console.WriteLine("Табулювання повної вартості авто у кредит (тис. $) залежно від терміну (років).");
            Console.WriteLine();

            Console.Write("Введіть початковий термін у роках (наприклад, 0,5): ");
            if (!double.TryParse(Console.ReadLine(), out double from) || from <= 0)
            {
                Console.WriteLine("Помилка: початковий термін має бути додатним числом.");
                return;
            }

            Console.Write("Введіть кінцевий термін у роках (наприклад, 4,5): ");
            if (!double.TryParse(Console.ReadLine(), out double to) || to < from)
            {
                Console.WriteLine("Помилка: кінцевий термін має бути числом, не меншим за початковий.");
                return;
            }

            Console.Write("Введіть крок у роках (наприклад, 0,5): ");
            if (!double.TryParse(Console.ReadLine(), out double step) || step <= 0)
            {
                Console.WriteLine("Помилка: крок має бути додатним числом (нуль або від'ємне значення неприпустимі).");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Термін, р.",12}{"Вартість, тис. $",20}");

            // Запас 1e-9 компенсує похибку дробових обчислень, щоб не зник останній рядок
            for (double t = from; t <= to + 1e-9; t += step)
            {
                // Базова ціна авто 25 тис. $ + переплата залежно від тривалості терміну
                double totalCost = 25.0 + 1.8 * t + 0.5 * Math.Sqrt(t);
                Console.WriteLine($"{t,12:F2}{totalCost,20:F2}");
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