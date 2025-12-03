using System;
using System.Globalization;

namespace Lab2
{
    public class Program
    {
        static void Main()
        {
            CultureInfo.CurrentCulture = new CultureInfo("uk-UA");
            CultureInfo.CurrentUICulture = new CultureInfo("uk-UA");
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string choice;
            do
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ ===");
                Console.WriteLine("1. Завдання 1 – Визначення поверху за номером квартири");
                Console.WriteLine("2. Завдання 2 – Обчислення функції y = lg(x)/x (цикли)");
                Console.WriteLine("3. Завдання 3 – Обчислення масиву (ООП)");
                Console.WriteLine("5. Завдання 5 – Середнє геометричне елементів матриці");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть пункт меню: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunTask1();
                        break;

                    case "2":
                        RunTask2();
                        break;

                    case "3":
                        RunTask3();
                        break;

                    case "5":
                        RunTask5();
                        break;

                    case "0":
                        Console.WriteLine("Вихід із програми...");
                        break;

                    default:
                        Console.WriteLine("\n⚠ Невірний вибір! Натисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;
                }

            } while (choice != "0");
        }

        // ======== ЗАВДАННЯ 1 ========
        static void RunTask1()
        {
            Console.Clear();
            Console.WriteLine("=== Завдання 1 ===");
            Console.WriteLine("Нехай у 9-поверховому будинку по 5 квартир на поверсі.");
            Console.Write("Введіть номер квартири: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("⚠ Ви нічого не ввели!");
            }
            else
            {
                int flatNumber = int.Parse(input);
                int floor;

                switch (flatNumber)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        floor = 1; break;
                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 10:
                        floor = 2; break;
                    case 11:
                    case 12:
                    case 13:
                    case 14:
                    case 15:
                        floor = 3; break;
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                        floor = 4; break;
                    case 21:
                    case 22:
                    case 23:
                    case 24:
                    case 25:
                        floor = 5; break;
                    case 26:
                    case 27:
                    case 28:
                    case 29:
                    case 30:
                        floor = 6; break;
                    case 31:
                    case 32:
                    case 33:
                    case 34:
                    case 35:
                        floor = 7; break;
                    case 36:
                    case 37:
                    case 38:
                    case 39:
                    case 40:
                        floor = 8; break;
                    case 41:
                    case 42:
                    case 43:
                    case 44:
                    case 45:
                        floor = 9; break;
                    default:
                        Console.WriteLine("\n⚠ У цьому будинку немає такої квартири!");
                        floor = 0; break;
                }

                if (floor != 0)
                    Console.WriteLine($"\n🏠 Квартира №{flatNumber} знаходиться на {floor}-му поверсі.");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey();
        }

        // ======== ЗАВДАННЯ 2 ========
        static void RunTask2()
        {
            Console.Clear();
            Console.WriteLine("=== Завдання 2 ===");
            Console.WriteLine("Обчислення функції y = lg(x) / x");
            Console.WriteLine("на проміжку [a; b] з кроком dx");
            Console.WriteLine("-------------------------------------------");

            double a = -1, b = 3, dx = 0.05;
            double x = a, y;

            Console.WriteLine("Цикл з передумовою (while):");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("    x\t\t|\ty = f(x)");
            Console.WriteLine("-------------------------------------------");

            while (x <= b + 1e-9)
            {
                if (x <= 0)
                    Console.WriteLine($"{x,8:F2}\t|\tневизначено");
                else
                {
                    y = Math.Log10(x) / x;
                    Console.WriteLine($"{x,8:F2}\t|\t{y,10:F6}");
                }
                x += dx;
            }

            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("\nЦикл з післяумовою (do...while):");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("    x\t\t|\ty = f(x)");
            Console.WriteLine("-------------------------------------------");

            x = a;
            do
            {
                if (x <= 0)
                    Console.WriteLine($"{x,8:F2}\t|\tневизначено");
                else
                {
                    y = Math.Log10(x) / x;
                    Console.WriteLine($"{x,8:F2}\t|\t{y,10:F6}");
                }
                x += dx;
            }
            while (x <= b + 1e-9);

            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey();
        }

        // ======== ЗАВДАННЯ 3 ========
        static void RunTask3()
        {
            Console.Clear();
            Console.WriteLine("=== Завдання 3 (ООП) ===");

            string subChoice;
            do
            {
                Console.Clear();
                Console.WriteLine("=== Підменю Завдання 3 ===");
                Console.WriteLine("1. Варіант А – введення з клавіатури (Program.Variant3A)");
                Console.WriteLine("2. Варіант Б – випадкове заповнення (Program.Variant3A)"); // Оновлено опис
                Console.WriteLine("0. Назад до головного меню");
                Console.Write("\nВаш вибір: ");
                subChoice = Console.ReadLine();

                switch (subChoice)
                {
                    case "1":
                        Console.Write("\nВведіть кількість елементів масиву n (мінімум 2): ");
                        int nA;
                        while (!int.TryParse(Console.ReadLine(), out nA) || nA < 2)
                            Console.Write(" Некоректне значення! Введіть ціле число (n ≥ 2): ");
                        RunTask3_Keyboard(nA);
                        break;

                    case "2":
                        Console.Write("\nВведіть кількість елементів масиву n (мінімум 2): ");
                        int nB;
                        while (!int.TryParse(Console.ReadLine(), out nB) || nB < 2)
                            Console.Write(" Некоректне значення! Введіть ціле число (n ≥ 2): ");

                        // Створюємо та заповнюємо масив
                        IntArray arrB = new IntArray(nB);
                        arrB.FillRandom();
                        arrB.PrintArray();

                        // Оголошуємо змінні для отримання результатів
                        int sumOddIndex, firstNeg, lastNeg;
                        long productBetweenNegatives;

                        // ВИКЛИКАЄМО СТАТИЧНИЙ МЕТОД Program.Variant3A
                        Program.Variant3A(
                            arrB.GetArray(),
                            out sumOddIndex,
                            out productBetweenNegatives,
                            out firstNeg,
                            out lastNeg);

                        // Виводимо результати
                        Console.WriteLine($"\n✅ Результати (через Program.Variant3A):");
                        Console.WriteLine($"Сума елементів з непарними індексами: {sumOddIndex}");
                        Console.WriteLine($"Добуток між першим і останнім від’ємними: {productBetweenNegatives}");
                        Console.WriteLine("\nНатисніть клавішу для продовження...");
                        Console.ReadKey();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine(" Невірний вибір! Натисніть клавішу...");
                        Console.ReadKey();
                        break;
                }

            } while (subChoice != "0");
        }
        // ======== ПІДЗАВДАННЯ 3.1: ВВЕДЕННЯ З КЛАВІАТУРИ ========
        static void RunTask3_Keyboard(int n)
        {
            IntArray arrA = new IntArray(n);
            arrA.InputFromKeyboard();
            arrA.PrintArray();

            int sumOddIndex, firstNeg, lastNeg;
            long productBetweenNegatives;

            // ВИКЛИКАЄМО МЕТОД Program.Variant3A
            Program.Variant3A(arrA.GetArray(),
                out sumOddIndex,
                out productBetweenNegatives,
                out firstNeg,
                out lastNeg);

            Console.WriteLine($"\nСума елементів з непарними індексами: {sumOddIndex}");
            Console.WriteLine($"Перший від’ємний індекс: {firstNeg}");
            Console.WriteLine($"Останній від’ємний індекс: {lastNeg}");
            Console.WriteLine($"Добуток між першим і останнім від’ємними: {productBetweenNegatives}");
            Console.WriteLine("\nНатисніть клавішу для продовження...");
            Console.ReadKey();
        }

        // ======== ЗАВДАННЯ 5 ========
        static void RunTask5()
        {
            Console.Clear();
            Console.WriteLine("=== Завдання 5 ===");
            Console.WriteLine("Середнє геометричне елементів матриці n×m");

            int n = ReadPositiveInt("Введіть кількість рядків n: ");
            int m = ReadPositiveInt("Введіть кількість стовпців m: ");

            Console.WriteLine("\n1 – введення з клавіатури");
            Console.WriteLine("2 – випадкове заповнення (-100..100)");
            int mode = ReadChoice("Ваш вибір: ", 1, 2);

            int[,] A = new int[n, m];

            if (mode == 1)
            {
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < m; j++)
                    {
                        Console.Write($"A[{i + 1},{j + 1}] = ");
                        while (!int.TryParse(Console.ReadLine(), out A[i, j]))
                            Console.Write("Некоректне значення. Введіть ціле число: ");
                    }
            }
            else
            {
                Random rnd = new Random();
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < m; j++)
                        A[i, j] = rnd.Next(-100, 101);
            }

            Console.WriteLine("\nМатриця:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write($"{A[i, j],8}");
                Console.WriteLine();
            }

            double gm = CalculateGeometricMean(A);
            Console.WriteLine($"\nСереднє геометричне елементів матриці: {gm:F6}");
            Console.WriteLine("\nНатисніть клавішу для повернення до меню...");
            Console.ReadKey();
        }
        // ======== МЕТОД ДЛЯ ОБЧИСЛЕННЯ СЕРЕДНЬОГО ГЕОМЕТРИЧНОГО ========
        static double CalculateGeometricMean(int[,] A)
        {
            int n = A.GetLength(0);
            int m = A.GetLength(1);
            int N = n * m;

            bool hasZero = false;
            double sumLog = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    int val = A[i, j];
                    if (val == 0)
                        hasZero = true;
                    else
                        sumLog += Math.Log(Math.Abs(val));
                }
            }

            if (hasZero) return 0.0;
            return Math.Exp(sumLog / N);
        }
        // ======== ДОПОМОЖНІ МЕТОДИ ВВЕДЕННЯ ========
        static int ReadPositiveInt(string message)
        {
            int val;
            do
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out val) && val > 0)
                    return val;
                Console.WriteLine("Помилка: введіть додатне ціле число.");
            } while (true);
        }
        // ======== МЕТОД ДЛЯ ЧИТАННЯ ВИБОРУ МІЖ МІН І МАКС ========
        static int ReadChoice(string message, int min, int max)
        {
            int val;
            do
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out val) && val >= min && val <= max)
                    return val;
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            } while (true);
        }
        // ======== СТАТИЧНИЙ МЕТОД VARIANT3A ========
        public static void Variant3A(int[] arr,
            out int sumOddIndex,
            out long productBetweenNegatives,
            out int firstNegativeIndex,
            out int lastNegativeIndex)
        {
            int n = arr.Length;

            sumOddIndex = 0;
            productBetweenNegatives = 1;
            firstNegativeIndex = -1;
            lastNegativeIndex = -1;

            // сума елементів з непарними індексами
            for (int i = 1; i < n; i += 2)
                sumOddIndex += arr[i];

            // пошук першого та останнього від’ємних елементів
            for (int i = 0; i < n; i++)
            {
                if (arr[i] < 0)
                {
                    if (firstNegativeIndex == -1)
                        firstNegativeIndex = i;

                    lastNegativeIndex = i;
                }
            }

            // якщо немає двох від’ємних → добуток = 0
            if (firstNegativeIndex == -1 ||
                lastNegativeIndex - firstNegativeIndex < 2)
            {
                productBetweenNegatives = 0;
                return;
            }

            // добуток елементів між першим і останнім від’ємними
            for (int i = firstNegativeIndex + 1; i < lastNegativeIndex; i++)
                productBetweenNegatives *= arr[i];
        }
    }

    // ======== КЛАС ДЛЯ РОБОТИ З МАСИВОМ ========
    public class IntArray
    {
        private int[] arr;
        private int n;
        // Конструктор
        public IntArray(int n)
        {
            if (n <= 0)
                throw new ArgumentException("Розмір масиву має бути додатним!");
            this.n = n;
            arr = new int[n];
        }
        // Метод для отримання внутрішнього масиву
        public int[] GetArray() => arr;
        // Метод для введення елементів з клавіатури
        public void InputFromKeyboard()
        {
            Console.WriteLine("\nВведіть елементи масиву:");
            for (int i = 0; i < n; i++)
            {
                bool valid;
                int value;
                do
                {
                    Console.Write($"arr[{i}] = ");
                    valid = int.TryParse(Console.ReadLine(), out value);
                    if (!valid) Console.WriteLine("⚠ Некоректне значення! Введіть ціле число.");
                } while (!valid);
                arr[i] = value;
            }
        }
        // Метод для випадкового заповнення масиву
        public void FillRandom(int min = -100, int max = 100)
        {
            Random rand = new Random();
            for (int i = 0; i < n; i++)
                arr[i] = rand.Next(min, max + 1);
        }
        // Метод для виведення масиву на екран
        public void PrintArray()
        {
            Console.WriteLine("\nМасив:");
            for (int i = 0; i < n; i++)
                Console.Write($"{arr[i],5}");
            Console.WriteLine();
        }

        // Цей метод можна видалити, оскільки його функціональність перенесена в Program.Variant3A
        public static void ProcessArrayVariantA(int[] arr, out int sumOddIndex, out long productBetweenNegatives, out int firstNegativeIndex, out int lastNegativeIndex)
        {
            int n = arr.Length;
            sumOddIndex = 0;
            productBetweenNegatives = 1;
            firstNegativeIndex = -1;
            lastNegativeIndex = -1;

            for (int i = 1; i < n; i += 2)
                sumOddIndex += arr[i];

            for (int i = 0; i < n; i++)
            {
                if (arr[i] < 0)
                {
                    if (firstNegativeIndex == -1)
                        firstNegativeIndex = i;
                    lastNegativeIndex = i;
                }
            }

            if (firstNegativeIndex != -1 && lastNegativeIndex != -1 && lastNegativeIndex > firstNegativeIndex + 1)
            {
                for (int i = firstNegativeIndex + 1; i < lastNegativeIndex; i++)
                    productBetweenNegatives *= arr[i];
            }
            else
            {
                productBetweenNegatives = 0;
            }
        }

        // Методи екземпляра для самостійного обчислення (залишені, але не використовуються в RunTask3-2)
        public int SumOddIndex()
        {
            int sum = 0;
            for (int i = 1; i < n; i += 2)
                sum += arr[i];
            return sum;
        }
        //  Метод для обчислення добутку між першим і останнім від’ємними елементами
        public int ProductBetweenNegatives()
        {
            int first = -1, last = -1;
            for (int i = 0; i < n; i++)
            {
                if (arr[i] < 0)
                {
                    if (first == -1) first = i;
                    last = i;
                }
            }

            if (first == -1 || last == first)
            {
                Console.WriteLine("\n⚠ Недостатньо від’ємних елементів для обчислення добутку.");
                return 0;
            }

            long product = 1;
            for (int i = first + 1; i < last; i++)
                product *= arr[i];

            return (int)product; // Повертаємо long, оскільки ProductBetweenNegatives в Variant3A має long
        }
    }
}