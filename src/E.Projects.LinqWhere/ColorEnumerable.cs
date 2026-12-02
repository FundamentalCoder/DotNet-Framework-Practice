using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace E.Projects.LinqWhere
{
    [System.Diagnostics.DebuggerDisplay(nameof(ColorEnumerable))]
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
