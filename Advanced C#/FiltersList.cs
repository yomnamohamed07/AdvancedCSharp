using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C_
{
    public delegate bool filterdelegate<T>( T v1);
    public static class FiltersList 
    {
        public static List<T> FindElement<T>(List<T> list , filterdelegate<T> filterdelegate)
        {
            List<T> List = new List<T>();
            if (list?.Count > 0 && filterdelegate is not null)
            {
                for(int i=0; i < list.Count; i++)
                {
                    if (filterdelegate.Invoke(list[i]))
                    {
                        List.Add(list[i]);
                    }
                }
            }

            return List;
        }
    }
}
