using System;

namespace mssa_3._2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Input collection
            Console.Write("Enter the First number: ");
            int num1 = int.Parse(Console.ReadLine()!);

            Console.Write("Enter the Second number: ");
            int num2 = int.Parse(Console.ReadLine()!);

            Console.Write("Enter the third number: ");
            int num3 = int.Parse(Console.ReadLine()!);

            Console.Write("Enter the fourth number: ");
            int num4 = int.Parse(Console.ReadLine()!);

            // Call function using params and out
            CalculateTotalAndAverage(out int total, out double average, num1, num2, num3, num4);

            // Output
            Console.WriteLine($"The average of {num1} , {num2} , {num3} , {num4} is: {average}");
            Console.WriteLine($"The total is {total}");
        }

        // Function using params and out parameters
        static void CalculateTotalAndAverage(out int total, out double average, params int[] numbers)
        {
            total = 0;
            foreach (int n in numbers)
            {
                total += n;
            }
            average = numbers.Length > 0 ? (double)total / numbers.Length : 0;
        }
    }
}
