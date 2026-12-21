using System;

namespace FunctionVariant2
{
    public class FunctionCalculator
    {
        // Вычисление функции F для варианта 2
        public double Calculate(double a, double b, double c, double x)
        {
            double xPlusFive = x + 5;

            if (xPlusFive < 0 && c == 0)
            {
                if (a * x == 0)
                {
                    throw new DivideByZeroException("Знаменатель a * x равен нулю");
                }
                return 1 / (a * x) - b;
            }

            if (xPlusFive > 0 && c != 0)
            {
                if (x - 1 == 0)
                {
                    throw new DivideByZeroException("Знаменатель x - 1 равен нулю");
                }
                return (x - a) / (x - 1);
            }

            if (c - 2 == 0)
            {
                throw new DivideByZeroException("Знаменатель c - 2 равен нулю");
            }
            return 10 * x / (c - 2);
        }
    }
}
