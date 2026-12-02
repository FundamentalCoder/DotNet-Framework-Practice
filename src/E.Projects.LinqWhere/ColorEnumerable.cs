using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace E.Projects.LinqWhere
{
    public class ColorEnumerable : IEnumerable<ConsoleColor>
    {
        public IEnumerator<ConsoleColor> GetEnumerator()
        {
            return new ColorEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
