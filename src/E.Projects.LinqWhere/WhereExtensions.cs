using System;
using System.Collections.Generic;
using System.Text;

namespace E.Projects.LinqWhere
{
    static class WhereExtensions
    {
        public static IEnumerable<T> Where<T>(this IEnumerable<T> source, Func<T, bool> predicate, string name)
        {
            return new WhereEnumerable<T>(source, predicate, name);
        }
    }
}
