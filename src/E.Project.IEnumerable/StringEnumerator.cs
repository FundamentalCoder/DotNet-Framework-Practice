using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace E.Project.IEnumerable
{
    public class StringEnumerator : IEnumerator<string>
    {
        int Counter = -1;
        ConsoleColor[] Colors = new ConsoleColor[] { ConsoleColor.Red, ConsoleColor.Green, ConsoleColor.Blue};

        public string Current 
        {
            get
            {
                return ("Color:" + Colors[Counter].ToString());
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
