using System;
using System.Collections.Generic;
using System.Text;

namespace E.Projects.LinqWhere
{
    internal class WhereEnumerable<T> : IEnumerable<T>
    {
        [System.Diagnostics.DebuggerDisplay(nameof(WhereEnumerator<T>) + "{Name}")]
        IEnumerable<T> Source;
        Func<T, bool> Predicate;
        string Name;
        public WhereEnumerable(IEnumerable<T> source, Func<T, bool> predicate, string name)
        {
            Source = source;
            Predicate = predicate;
            Name = name;
        }
        public IEnumerator<T> GetEnumerator()
        {
            return new WhereEnumerator<T>(Source.GetEnumerator(), Predicate, Name);
        }
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    {
    }
}
