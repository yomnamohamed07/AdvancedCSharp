using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C_
{
    public static class FilterType
    {
        public static bool CheckEven(int v1)
        {
            return v1 % 2 == 0;
        }

        public static bool CheckOdd(int v1)
        {
            return v1 % 2 == 1;
        }
        public static bool CheckDividable7(int v1)
        {
            return v1 % 7 == 0;
        }

        public static bool CheckDividable3(int v1)
        {
            return v1 % 3 == 0;
        }

        public static bool CheckLengthGreaterThan5(string str)
        {
            return str?.Length > 5;
        }

    }

}
