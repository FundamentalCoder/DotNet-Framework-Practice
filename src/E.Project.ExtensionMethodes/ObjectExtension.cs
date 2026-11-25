using System;
using System.Collections.Generic;
using System.Text;

namespace E.Project.ExtensionMethodes
{
    static class ObjectExtension
    {
        public static void PrintToConsole(this object o)
        {
            Console.WriteLine(o);
        }
    }
}
