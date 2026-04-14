using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C_
{
    public static class SortingType
    {
        public static bool Asc(int v1, int v2)
        {
            return v1 > v2;
        }

        public static bool Dsc(int v1, int v2)
        {
            return v1 < v2;
        }
    }
}
