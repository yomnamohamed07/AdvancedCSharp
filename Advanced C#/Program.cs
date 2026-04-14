using System.Collections;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

namespace AdvancedCSharp

{

    public delegate int calclate(string str);

 
    internal class Program
    {
        static void Main(string[] args)
        {

            #region ArrayList
            ArrayList arr = new ArrayList();

            arr.Add(1);
            arr.AddRange(new int[] { 1, 2, 3 });
            arr.Remove(1);
            arr.RemoveAt(0);
            arr.Insert(0, 2);
            arr.InsertRange(2, new int[] { 1, 3, 7 });
            bool u = arr.Contains(1);
            Console.WriteLine($"{arr.Capacity} :::::::::: {arr.Count}");
            arr.TrimToSize();
            Console.WriteLine($"{arr.Capacity} :::::::::: { arr.Count}");

            ArrayList arr2 = new ArrayList();

            Console.Clear();

            #endregion

            #region List
            List<int> list = new List<int>();
            list.Add(1);
            list.AddRange(new int[] {1,2,3,7});
            list.Sort();
            list.TrimExcess();
            list.Insert(0, 9);
            //list.InsertRange();

            List<int> list2 = new List<int>() { 1, 2, 3, 4 };
           ReadOnlyCollection<int> rrr= list2.AsReadOnly();
            list2.BinarySearch(7);
            list2.Clear();
            list2.IndexOf(1);
            list2.LastIndexOf(1);

            // list2.CopyTo();
            Console.Clear();
            #endregion

            #region LinkedList


            LinkedList<int> list3= new LinkedList<int>();
            list3.AddFirst(1);
            list3.FindLast(3);
            LinkedListNode<int> node2 = new LinkedListNode<int>(7);

            LinkedListNode<string>node = new LinkedListNode<String>("");
            node.Value = "Yomna";
            ref string valRef = ref node.ValueRef;
            valRef = "New Name";

            Console.WriteLine(node.Value);
            Console.WriteLine(node.Value);
            Console.WriteLine(node.ValueRef);
            Console.WriteLine(node2.List);
            Console.WriteLine(node2.Previous);
            Console.WriteLine(node.Next);

            // list3.AddBefore(list3.First, node);
            if (list3.First != null)
            {
                list3.AddBefore(list3.First, node2);
            }
            else
            {
                list3.AddFirst(node2);
            }

            node.Value = "Yomna";
            Console.WriteLine(node.Value);
            Console.WriteLine(node.ValueRef);
            Console.WriteLine(node2.List);
            Console.WriteLine(node2.Previous);
            Console.WriteLine(node.Next);

            Console.Clear();
            #endregion

            #region Stack (LiFo)

            Stack<int> Stack = new Stack<int>();
            Stack.Push(1);
            Stack.Push(3);
            Stack.Pop();
            Stack.Peek();
            bool flag=  Stack.TryPop(out int result);
            Console.WriteLine($"{flag} :: {result}");
            Console.Clear();
            #endregion

            #region Queue (FiFo)
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(3);
            queue.Enqueue(7);
            queue.Dequeue();
            queue.Peek();
            bool flag2=  queue.TryDequeue(out int result2);
            Console.WriteLine($"{flag2} ::: {result2}");
            bool flag3 = queue.TryPeek(out int result3);
            Console.WriteLine($"{flag3} ::: {result3}");
            Console.Clear();
            #endregion

            #region Delegates


            #region Example 1
            // We Can Use Delegate For Calligng Method By Reference 
            // 1- Create Delegate Defination
            // 2- Create Method That Match The Delegate Signature 
            // 3- Create Delegate Instance And Pass The Method To It
            calclate c =  StringTypes.GetCountOfUpperCase;
            int count = c.Invoke("Yomna");
            Console.WriteLine(count);
            Console.Clear();

            #endregion

            #region Example 2
            int[] Array = new int[] { 1, 2, 3, 4, 5 };
            Sortingdelegate<int> sortingdelegate;
            // sortingdelegate = SortingType.Dsc;
            sortingdelegate = SortingType.Dsc;
            SortingAlgorthim.BubbleSort<int>(Array, sortingdelegate);

            foreach(var item in Array)
            {
                Console.Write(item);
            }

   
            #endregion

            #region Example 3

            List<int> list4 = Enumerable.Range(1, 10).ToList();
           
            filterdelegate<int> filterdelegate = FilterType.CheckEven;
            List<int> EvenElement = FiltersList.FindElement(list4, filterdelegate);
            foreach(var item in EvenElement)
            {
                Console.Write(item);
            }












            #endregion

            #region Built in Delegates [Func - Action - Predicate]
            

            // if we need to return oolen we use predicate
            Predicate<int> predicate = TestBuildInDelegates.CheckPositive;
            bool result4 = predicate.Invoke(7);
            Console.WriteLine(result4);


            //we need to if declare input and out put weuse funcandthat is the most use 
            Func<int , string> func = TestBuildInDelegates.Casting;
            string result5 = func.Invoke(88);
            Console.WriteLine(result5);


            // if we need to return voidwe use action and delcare input only
            Action<string> result6 = TestBuildInDelegates.Print;
            result6.Invoke("Yomna");

            #endregion

            #region Anonymous objects

            // if we need to write method without write methodname we use anoromous object
            Predicate<int> predicate2 = delegate (int num)
            {
                
                    return num > 0;
                
            };
            bool result04 = predicate2.Invoke(7);
            Console.WriteLine(result4);


            //we need to if declare input and out put weuse funcandthat is the most use 
            Func<int, string> func2 = delegate (int num)
            {
                return num.ToString();
            };
            string result05 = func.Invoke(88);
            Console.WriteLine(result5);


            // if we need to return voidwe use action and delcare input only
            Action<string> result06 = delegate (string name)
            {
                Console.WriteLine($"hello {name}");
            };
            result6.Invoke("Yomna");

            #endregion

            #region Lambda Expression 

            // if we need to more easier for learn and write we use it and that common use in 
            // if we need to write method without write methodname we use anoromous object
            Predicate<int> predicate3 = num=>num > 0;
            bool result004 = predicate2.Invoke(7);
            Console.WriteLine(result4);


            //we need to if declare input and out put weuse funcandthat is the most use 
            Func<int, string> func3 =  num=>num.ToString();
            
            string result005 = func.Invoke(88);
            Console.WriteLine(result5);


            // if we need to return voidwe use action and delcare input only
            Action<string> result006 =  name=> Console.WriteLine($"hello {name}");
            result6.Invoke("Yomna");

            #endregion

            #region List with Lambda Expression

            List<int> list6 = Enumerable.Range(1, 10).ToList();
            bool res = list6.Exists(num => num % 2 == 0);
            int res2= list6.Find(num => num % 2 == 0);
            int res3 = list6.FindLast(num => num %4 ==0);
            int res4 = list6.FindIndex(num => num % 2 == 0);
            int res5 = list6.FindLastIndex(num => num % 4 == 0);
            List<int> res6 = list6.FindAll(num => num % 2 == 0);
            bool res7= list6.TrueForAll(num => num % 2 == 0);





            #endregion

            #region funcation return funcation
            Action action = Funcationreturndelegate.DelegateAction();
            action.Invoke();
            action();
            Funcationreturndelegate.DelegateAction().Invoke();

            bool flag00 = Funcationreturndelegate.DelegatePredicate().Invoke(90);
            Console.WriteLine(flag00);

            string str = Funcationreturndelegate.DelegateFunc().Invoke(new char[] { 'Y', 'o', 'm', 'n', 'a' });
            Console.WriteLine(str);
            #endregion
            #endregion













        }
    }
}
