using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates_
{
    internal class Program
    {
        // 1

        public delegate bool NumberPredicate(int value);

        public static IEnumerable<int> Filter(int[] array, NumberPredicate predicate)
        {
            foreach (int num in array)
            {
                if (predicate(num))
                {
                    yield return num;
                }
            }
        }

        static bool IsEven(int value)
        {
            return value % 2 == 0;
        }

        static bool IsOdd(int value)
        {
            return value % 2 != 0;
        }

        static bool isPrime(int value)
        {
            if (value <= 1)
            {
                return false;
            }
            for (int i = 2; i <= Math.Sqrt(value); i++)
            {
                if (value % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static bool isFibonacci(int value)
        {
            int a = 0, b = 1;
            while (b < value)
            {
                int temp = b;
                b = a + b;
                a = temp;
            }
            return b == value || value == 0;
        }

        // 2

        static void DisplayCurrentTime()
        {
            Console.WriteLine("Current time: " + DateTime.Now.ToString("HH:mm:ss"));
        }

        static void DisplayCurrentDate()
        {
            Console.WriteLine("Current date: " + DateTime.Now.ToString("dd.MM.yyyy"));
        }

        static void DisplayCurrentDayOfWeek()
        {
            Console.WriteLine("Current week day: " + DateTime.Now.DayOfWeek);
        }

        static double CalculateRectangleArea(double width, double height)
        {
            return width * height;
        }

        static double CalculateTriangleArea(double a, double b, double c)
        {
            double s = (a + b + c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        }

        static void Main(string[] args)
        {
            // 1

            Console.WriteLine("Task 1:");

            IEnumerable<int> evens = Filter(new int[] { 1, 2, 3, 4, 5, 6 }, IsEven);
            IEnumerable<int> odds = Filter(new int[] { 1, 2, 3, 4, 5, 6 }, IsOdd);
            IEnumerable<int> primes = Filter(new int[] { 1, 2, 3, 4, 5, 6 }, isPrime);
            IEnumerable<int> fibonachies = Filter(new int[] { 1, 2, 3, 4, 5, 6 }, isFibonacci);

            Console.WriteLine("Evens:");
            foreach (int num in evens) Console.Write($"{num} ");
            Console.WriteLine("\nOdds:");
            foreach (int num in odds) Console.Write($"{num} ");
            Console.WriteLine("\nPrimes:");
            foreach (int num in primes) Console.Write($"{num} ");
            Console.WriteLine("\nFibonachies:");
            foreach (int num in fibonachies) Console.Write($"{num} ");
            Console.WriteLine();

            // 2

            Console.WriteLine("Task 2:");

            Action displayTime = DisplayCurrentTime;
            Action displayDate = DisplayCurrentDate;
            Action displayDayOfWeek = DisplayCurrentDayOfWeek;
            displayTime();
            displayDate();
            displayDayOfWeek();
            Func<double, double, double> rectangleArea = CalculateRectangleArea;
            Func<double, double, double, double> triangleArea = CalculateTriangleArea;
            Console.WriteLine("Rectangle area: " + rectangleArea(5, 10));

            Console.WriteLine("Triangle area: " + triangleArea(5, 6, 7));
        }
    }
}
