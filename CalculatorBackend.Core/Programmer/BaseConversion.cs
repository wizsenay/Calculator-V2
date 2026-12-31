using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Calculator.Core.Programmer
{
    public class BaseConversion
    {
        //convert Base(2, 8, 16) to decimal(base(10))
        public int ConvertBaseToDecimal(string number, int fromBase)
        {
            return Convert.ToInt32(number, fromBase);
        }
     
        //convert Decimal(base(10)) to other bases(2, 8, 16) 
        public string ConvertDecimalToBase(int number, int toBase)
        {
            return Convert.ToString(number, toBase);
        }

        //convert base(2, 8, 16) to base(2, 8, 16)
        public string ConvertBaseToBase(string number, int fromBase, int toBase)
        {
            int temp = ConvertBaseToDecimal(number, fromBase);
            return ConvertDecimalToBase(temp, toBase).ToUpperInvariant();
        }
        
    }
}
