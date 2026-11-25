using System;
using System.Collections.Generic;
using System.Text;

namespace E.Project.ExtensionMethodes
{
    static class CarExtensions
    {
        public static void Drive(this Car car)
        {
            Console.WriteLine("Drive to Los Angeles");
        }

        public static void Stop(this Car car)
        {
            Console.WriteLine("Crashing!");
        }
    }
}
