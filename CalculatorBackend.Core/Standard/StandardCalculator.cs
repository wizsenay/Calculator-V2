using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator.Core.Standard
{
    public class StandardCalculator
    {
        public double Add(double firstNumber, double secondNumber)
        {
            return firstNumber + secondNumber;
        }

        public double Sub(double firstNumber, double secondNumber)
        {
            return firstNumber - secondNumber;
        }

        public double Mul(double firstNumber, double secondNumber)
        {
            return firstNumber * secondNumber;
        }

        public double Div(double firstNumber, double secondNumber)
        {
            if (secondNumber == 0)
                throw new DivideByZeroException("Cannot divide by zero.");

            return firstNumber / secondNumber;
        }

        public double Mod(double firstNumber, double secondNumber)
        {
            if (secondNumber == 0)
                throw new DivideByZeroException("Cannot calculate remainder with zero.");
            return firstNumber % secondNumber;
        }

        public double Reciprocal(double firstNumber)
        {
            if (firstNumber == 0)
                throw new DivideByZeroException("Cannot calculate the recipocal of zero.");
            return 1.0 / firstNumber;
        }

        public double Square(double firstNumber)
        {
            return Math.Pow(firstNumber, 2);
        }

        public double SquareRoot(double firstNumber)
        {
            if (firstNumber < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(firstNumber), "Cannot calculate the square root of a negative number.");

            return Math.Sqrt(firstNumber);
        }

        public double Percentage(double firstNumber)
        {
            return firstNumber / 100.0;
        }

        public double ChangeSign(double number)
        {
            return -number;
        }
    }
}
