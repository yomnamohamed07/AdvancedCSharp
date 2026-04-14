

namespace Advanced_C_
{
    public class Funcationreturndelegate
    {
        public static Action DelegateAction()
        {
            return delegate () { Console.WriteLine("Hello Route"); };
        }
        public static Predicate<int> DelegatePredicate()
        {
            return delegate (int x) { return x > 0; };
        }

        public static Func<char[], string> DelegateFunc()
        {
            return delegate (char[] chars) { return new string(chars); };
        }
    } 
}
