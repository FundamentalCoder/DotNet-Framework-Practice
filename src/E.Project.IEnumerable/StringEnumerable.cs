using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace E.Project.IEnumerable
{
    public class StringEnumerable : IEnumerable<string>
    {
        public IEnumerator<string> GetEnumerator()
        {
            return new StringEnumerator();
        }

        IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
