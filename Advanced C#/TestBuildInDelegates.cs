using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C_
{
    public static class TestBuildInDelegates
    {
        public static bool CheckPositive(int num)
        {
            return num > 0;
        }

        public static string Casting(int num)
        {
            return num.ToString();
        }

        public static void Print()
        {
            Console.WriteLine("hello world");
        }
        public static void Print(string name)
        {
            Console.WriteLine($"hello {name}");
        }

    }

}
