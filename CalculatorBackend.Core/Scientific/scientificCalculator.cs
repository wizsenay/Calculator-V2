using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator.Core.Scientific
{
    public class ScientificCalculator
    {
        public double Sin(double angleInRadians)
        {
            return Math.Sin(angleInRadians);
        }

        public double Cos(double angleInRadians)
        {
            return Math.Cos(angleInRadians);
        }

        public double Tan(double angleInRadians)
        {
            return Math.Tan(angleInRadians);
        }

        public double Cot(double angleInRadians)
        {
            if (Math.Abs(Math.Sin(angleInRadians)) < 1e-12)
                throw new DivideByZeroException(
                    "Cotangent is undefined for this angle.");

            return Math.Cos(angleInRadians) / Math.Sin(angleInRadians);
        }

        public double Asin(double value)
        {
            ValidateInverseInput(value);
            return Math.Asin(value);
        }

        public double Acos(double value)
        {
            ValidateInverseInput(value);
            return Math.Acos(value);
        }

        public double Atan(double value)
        {
            return Math.Atan(value);
        }

        public double Acot(double value)
        {
            return (Math.PI / 2) - Math.Atan(value);
        }

        private void ValidateInverseInput(double value)
        {
            if (value < -1 || value > 1)
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "The value must be between -1 and 1.");
        }

        public double PI()
        {
            return Math.PI;
        }

        public double E()
        {
            return Math.E;
        }

        public double Exponent(double baseX, double exponentY)
        {
            return Math.Pow(baseX, exponentY);
        }

        public double Cube(double value)
        {
            return Exponent(value, 3);
        }

        public double Root(double baseX, double degreeY)
        {
            if (degreeY == 0)
                throw new ArgumentOutOfRangeException(
                    nameof(degreeY), "Degree cannot be zero.");

            if (baseX < 0)
            {
                if (degreeY % 2 == 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(baseX), "Even roots of negative numbers are not real.");

                return -Math.Pow(-baseX, 1.0 / degreeY);
            }

            return Math.Pow(baseX, 1.0 / degreeY);
        }

        public double SquareRoot(double value)
        {
            return Root(value, 2);
        }

        public double CubeRoot(double value)
        {
            return Root(value, 3);
        }

        public double Ln(double value)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(value), "Logarithm requires a positive number.");
            return Math.Log(value);
        }

        public double Log10(double value)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(value), "Logarithm requires a positive number.");
            return Math.Log10(value);
        }

        public int Factorial(int value)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(value), "Factorial is not defined for negative integers.");

            if (value > 170)
                throw new OverflowException(
                    "The factorial result exceeds the range of double.");

            if (value == 0)
                return 1;

            int result = 1;

            for (int i = 2; i <= value; i++)
            {
                result *= i;
            }

            return result;
        }




    }
}
