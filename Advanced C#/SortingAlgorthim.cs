using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C_
{
    public delegate bool Sortingdelegate<T>(T v1, T v2);
    public static class SortingAlgorthim
    {
        public static void BubbleSort<T>(T[] arr , Sortingdelegate<T> sortingdelegate)
        {
            if (arr?.Length > 0  && sortingdelegate is not null)
            {
                for (int i =0; i<arr.Length; i++)
                {
                    for(int j =0; j<arr.Length-1; j++)
                    {
                        if (sortingdelegate.Invoke(arr[j], arr[j+1]))
                        {
                            SWAP(ref arr[j], ref arr[j + 1]);
                        }
               
                    }
                }
            }
        }

        private static void SWAP<T>(ref T v1, ref T v2)
        {
            T temp = v1;
            v1 = v2;
            v2 = temp;
        }
    }
}
