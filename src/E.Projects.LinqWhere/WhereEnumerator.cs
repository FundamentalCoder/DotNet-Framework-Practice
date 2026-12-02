using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace E.Projects.LinqWhere
{
    [System.Diagnostics.DebuggerDisplay(nameof(WhereEnumerator<T>) + " {Name}")]
    public class WhereEnumerator<T> : IEnumerator<T>
    {
        IEnumerator<T> Source;

        Func<T, bool> Predicate;

        string Name;
        public WhereEnumerator(IEnumerator<T> source, Func<T, bool> predicate, string name)
        {
            Source = source;
            Predicate = predicate;
            Name = name;
        }

        public T Current
        {
            get {
                return Source.Current;
            }
        
        }

        object IEnumerator.Current 
        {
            get
            {
                return Current;
            }
        }

        public void Dispose()
        {
            Console.WriteLine("Disposed");
        }

        public bool MoveNext()
        {
            while (Source.MoveNext())
            {
                if (Predicate(Source.Current))
                {
                    return true;
                }
            }
            return false;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}
