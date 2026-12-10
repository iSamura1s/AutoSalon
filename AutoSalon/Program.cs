using System;
using System.Text;

namespace AutoSalon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8; 
            Console.InputEncoding = Encoding.UTF8;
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
                    case "1": ShowAllCars(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, count); Pause(); break;
                    case "2": AddCar(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity); Pause(); break;
                    case "3": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "4": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "5": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "6": Console.WriteLine("Поки не зроблено."); Pause(); break;
                    case "7": SeedDemoCars(ids, vins, brands, modelIds, years, mileages, colors, prices, isSold, ref count, ref nextId, Capacity); Pause(); break;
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

        // Додавання нового автомобіля: спершу перевірка заповненості, збір полів, потім запис
        static void AddCar(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }

            string vin = ReadText("VIN-код: ");
            string brand = ReadText("Марка: ");
            int modelId = ReadInt("Код моделі з довідника (1-20): ", 1, 20);
            int year = ReadInt($"Рік випуску (1900-{DateTime.Now.Year}): ", 1900, DateTime.Now.Year);
            int mileage = ReadInt("Пробіг (км): ", 0, 2000000);
            string color = ReadText("Колір: ");
            double price = ReadDouble("Ціна ($): ", 100, 10000000);
            bool sold = ReadBool("Чи проданий (так/ні): ");

            ids[count] = nextId;
            vins[count] = vin;
            brands[count] = brand;
            modelIds[count] = modelId;
            years[count] = year;
            mileages[count] = mileage;
            colors[count] = color;
            prices[count] = price;
            isSold[count] = sold;

            count++;
            nextId++;

            Console.WriteLine($"Додано автомобіль №{ids[count - 1]}.");
        }

        // Заповнення сховища 6 готовими записами без ручного введення
        static void SeedDemoCars(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            ref int count, ref int nextId, int capacity)
        {
            string[] demoVins = { "1HGBH41JXMN109186", "WBA3A5C50DF354812", "WAUZZZ8K9BA012345", "WVWZZZ1KZAW098765", "TMBJJ7NE6J0123456", "WDD2050401R123456" };
            string[] demoBrands = { "Toyota", "BMW", "Audi", "Volkswagen", "Skoda", "Mercedes" };
            int[] demoModels = { 1, 2, 3, 4, 5, 6 };
            int[] demoYears = { 2021, 2020, 2019, 2022, 2021, 2023 };
            int[] demoMileages = { 35000, 62000, 78000, 18000, 41000, 12000 };
            string[] demoColors = { "Білий", "Чорний", "Сірий", "Синій", "Червоний", "Сріблястий" };
            double[] demoPrices = { 24500, 31000, 27800, 22900, 19500, 46000 };
            bool[] demoSold = { false, true, false, true, false, true };

            int added = 0;
            for (int i = 0; i < demoVins.Length; i++)
            {
                if (count == capacity)
                {
                    Console.WriteLine($"Сховище заповнене (додано {added} із {demoVins.Length}).");
                    return;
                }

                ids[count] = nextId;
                vins[count] = demoVins[i];
                brands[count] = demoBrands[i];
                modelIds[count] = demoModels[i];
                years[count] = demoYears[i];
                mileages[count] = demoMileages[i];
                colors[count] = demoColors[i];
                prices[count] = demoPrices[i];
                isSold[count] = demoSold[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано {added} тестових записів.");
        }
        
        // Виведення всіх записів таблицею та підсумкової величини теми під нею
        static void ShowAllCars(
            int[] ids, string[] vins, string[] brands, int[] modelIds,
            int[] years, int[] mileages, string[] colors, double[] prices, bool[] isSold,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4} {"VIN",-19} {"Марка",-12} {"Код",4} {"Рік",5} {"Пробіг",9} {"Колір",-12} {"Ціна, $",11} {"Продано",8}");

            for (int i = 0; i < count; i++)
            {
                string soldText = isSold[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} {vins[i],-19} {brands[i],-12} {modelIds[i],4} {years[i],5} {mileages[i],9} {colors[i],-12} {prices[i],11:F2} {soldText,8}");
            }

            double avgPrice = CalculateAveragePrice(prices, count);
            int soldCount = CountSoldCars(isSold, count);

            Console.WriteLine($"\nЗаписів: {count}.");
            Console.WriteLine($"Середня ціна авто: {avgPrice:F2} $. Продано авто: {soldCount}.");
        }

        // Обчислення середньої ціни всіх авто (захист від ділення на нуль при count == 0)
        static double CalculateAveragePrice(double[] prices, int count)
        {
            if (count == 0) return 0;

            double sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += prices[i];
            }

            return sum / count;
        }

        // Підрахунок кількості проданих автомобілів
        static int CountSoldCars(bool[] isSold, int count)
        {
            int soldCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (isSold[i]) soldCount++;
            }

            return soldCount;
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