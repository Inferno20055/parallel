using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Console;

namespace parallel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //zadanie 1-2
            Write("Введите неотрицательное целое число: ");
            string input = ReadLine();

            if (!BigInteger.TryParse(input, out BigInteger number) || number < 0)
            {
                WriteLine("Пожалуйста, введите корректное неотрицательное число.");
                return;
            }

            int n = input.Length > 0 ? input.Length : 0;

            Task<BigInteger> factorialTask = Task.Run(() => Factorial((int)number)); 

            Task<int> countDigitsTask = Task.Run(() => CountDigits(input));

            Task<int> sumDigitsTask = Task.Run(() => SumDigits(input));

            Task.WaitAll(factorialTask, countDigitsTask, sumDigitsTask);

            WriteLine($"Факториал числа {number}: {factorialTask.Result}");
            WriteLine($"Количество цифр: {countDigitsTask.Result}");
            WriteLine($"Сумма цифр числа: {sumDigitsTask.Result}");

            WriteLine("Нажмите любую клавишу для выхода.");
            ReadKey();
            //zadanie 3
            /*Write("Введите нижний предел диапазона: ");
            int start;
            if (!int.TryParse(ReadLine(), out start))
            {
                    WriteLine("Некорректный ввод.");
                return;
            }

            Write("Введите верхний предел диапазона: ");
            int end;
            if (!int.TryParse(ReadLine(), out end))
            {
                WriteLine("Некорректный ввод.");
                return;
            }

            if (start > end)
            {
                WriteLine("Нижний предел не должен быть больше верхнего.");
                return;
            }

            string filename = "multiplication_table.txt";

            using (StreamWriter writer = new StreamWriter(filename))
            {
                Parallel.For(start, end + 1, i =>
                {
                    for (int j = 1; j <= 10; j++)
                    {
                        string line = $"{i} * {j} = {i * j}";
                        lock (writer)
                        {
                            writer.WriteLine(line);
                        }
                    }
                });
            }

            WriteLine($"Таблицы умножения для диапазона [{start}, {end}] записаны в файл '{filename}'.");
            WriteLine("Нажмите любую клавишу для выхода.");
            ReadKey();*/
            //zadanie 4
            string filename = "multiplication_table.txt";//файл создан в прошлом задании и используется для 5 задания

            List<int> numbers = new List<int>();
            try
            {
                foreach (var line in File.ReadLines(filename))
                {
                    if (int.TryParse(line, out int num))
                    {
                        numbers.Add(num);
                    }
                }
            }
            catch (FileNotFoundException)
            {
                WriteLine($"Файл '{filename}' не найден.");
                return;
            }

            Dictionary<int, BigInteger> factorials = new Dictionary<int, BigInteger>();

            Parallel.ForEach(numbers, numbery =>
            {
                BigInteger fact = Factorial(numbery);
                lock (factorials)
                {
                    factorials[numbery] = fact;
                }
            });

            // Вывод результатов
            WriteLine("Факториалы чисел:");
            foreach (var numbery in numbers)
            {
                WriteLine($"{number}! = {factorials[numbery]}");
            }

            WriteLine("Обработка завершена. Нажмите любую клавишу для выхода.");
            ReadKey();
            //задание 5
            
            List<int> numbbers = new List<int>();
            try
            {
                numbbers = File.ReadLines(filename)
                              .Where(line => int.TryParse(line, out _))
                              .Select(int.Parse)
                              .ToList();
            }
            catch (FileNotFoundException)
            {
                WriteLine($"Файл '{filename}' не найден.");
                return;
            }

            if (numbbers.Count == 0)
            {
                WriteLine("В файле нет чисел для обработки.");
                return;
            }

            var parallelQuery = numbbers.AsParallel();

            int sum = parallelQuery.Sum();
            int max = parallelQuery.Max();
            int min = parallelQuery.Min();

            // Вывод результатов
            WriteLine($"Сумма всех чисел: {sum}");
            WriteLine($"Максимальное число: {max}");
            WriteLine($"Минимальное число: {min}");

            WriteLine("Обработка завершена. Нажмите любую клавишу для выхода.");
            ReadKey();
        }
        //для 3 и 4  заданий
        static BigInteger Factorial(int n)
        {
            //четвертое
            if (n < 0)
                throw new ArgumentException("Число должно быть неотрицательным");

            BigInteger result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
            //третье задание
            /*if (n < 0)
                throw new ArgumentException("Число должно быть неотрицательным");

            BigInteger result = 1;

            Parallel.For(2, n + 1, () => new BigInteger(1), (i, state, local) =>
            {
                local *= i;
                return local;
            },
            local => { lock (locker) { result *= local; } });

            return result;*/
        }

        

        static object locker = new object();

        static int CountDigits(string number)
        {
            return number.Length;
        }

        static int SumDigits(string number)
        {
            int sum = 0;
            foreach (char c in number)
            {
                if (char.IsDigit(c))
                    sum += c - '0';
            }
            return sum;
        }

    }
}
