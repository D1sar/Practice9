using System;

namespace FunctionVariant2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FunctionCalculator calculator = new FunctionCalculator();

            Console.WriteLine("Введите a:");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите b:");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите c:");
            double c = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите x:");
            double x = double.Parse(Console.ReadLine());

            try
            {
                double result = calculator.Calculate(a, b, c, x);
                Console.WriteLine("F = " + result);
            }
            catch (DivideByZeroException exception)
            {
                Console.WriteLine("Ошибка: " + exception.Message);
            }
        }
    }
}
