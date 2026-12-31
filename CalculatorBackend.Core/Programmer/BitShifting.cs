using System;
using System.Collections.Generic;


namespace Calculator.Core.Programmer
{
    public class BitShifting
    {
        public uint LogicalLeftShift(uint number, int positions) 
        {
            return number << positions;
        }

        public uint LogicalRightShift(uint number, int positions)
        {
            return number >> positions;
        }

        public int ArithmeticLeftShift(int number, int positions)
        {
            return number << positions;
        }

        public int ArithmeticRightShift(int number, int positions)
        {
            return number >> positions;
        }

        public int RotateLeft(int number, int positions)
        {
            return int.RotateLeft(number, positions);
        }

        public int RotateRight(int number, int positions)
        {
            return int.RotateRight(number, positions);
        }
    }
}
