using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator.Core.Programmer
{
    public class Bitwise
    {
        public int AND(int a, int b)
        {
            return a & b;
        }

        public int OR(int a, int b)
        {
            return a | b;
        }

        public int XOR(int a, int b)
        {
            return a ^ b;
        }

        public int NOT(int a)
        {
            return ~a;
        }
    }
}
