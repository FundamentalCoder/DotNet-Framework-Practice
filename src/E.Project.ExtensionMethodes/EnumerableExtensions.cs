using System;
using System.Collections.Generic;
using System.Text;

namespace E.Project.ExtensionMethodes
{
    static class EnumerableExtensions
    {
        public static void PrintToConsole<T>(this IEnumerable<T> enumerable)
        {
            foreach (T item in enumerable)
            {
                item.PrintToConsole();
            }
        }

        }
}
