using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace E.Projects.LinqWhere
{
    [System.Diagnostics.DebuggerDisplay(nameof(ColorEnumerator))]
    internal class ColorEnumerator : IEnumerator<ConsoleColor>
    {
        
    
        int Counter = -1;
        ConsoleColor[] Colors = new ConsoleColor[] { ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Blue };

        public ConsoleColor Current
        {
            get
            {
                return Colors[Counter];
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
            Counter++;
            return Counter < Colors.Length;
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }
    }
}

    

