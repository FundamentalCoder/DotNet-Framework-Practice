namespace E.Projects.LinqWhere
{
    class Program
    {
        static void Main()
        {
            IEnumerable<ConsoleColor> enumerable =  new ColorEnumerable();

            IEnumerable<ConsoleColor> filtered =  enumerable.Where (color => color != ConsoleColor.Green);

            foreach (ConsoleColor color in filtered)
            {
                Console.WriteLine(color);
            }

            Console.WriteLine();

            enumerable = GetConsoleColors();

            filtered = enumerable.Where(color => color != ConsoleColor.Green);

            foreach (ConsoleColor color in filtered)
            {
                Console.WriteLine(color);
            }
            Console.WriteLine();

            enumerable = new ColorEnumerable();

            filtered = enumerable.Where(IsNotGreen, nameof(IsNotGreen));

            using (IEnumerator<ConsoleColor> colors = filtered.GetEnumerator())
            {
                while (colors.MoveNext())
                {
                    ConsoleColor color = colors.Current;
                    Console.WriteLine(color);
                }
            }
            Console.WriteLine();


            enumerable = GetConsoleColors();

            filtered = enumerable.Where(IsNotGreen, nameof(IsNotGreen));

            using (IEnumerator<ConsoleColor> colors = filtered.GetEnumerator())
            {
                while (colors.MoveNext())
                {
                    ConsoleColor color = colors.Current;
                    Console.WriteLine(color);
                }
            }

            Console.WriteLine();
            enumerable = new ColorEnumerable();

            filtered = enumerable.Where(color => color != ConsoleColor.Green, "color != ConsoleColor.Green");

            using (IEnumerator<ConsoleColor> colors = filtered.GetEnumerator())
            {
                while (colors.MoveNext())
                {
                    ConsoleColor color = colors.Current;
                    Console.WriteLine(color);
                }
            }
            Console.WriteLine();

            ConsoleColor filterColor = ConsoleColor.Green;

            filtered = enumerable.Where(color => color != filterColor, "color != ConsoleColor.Green");

            filterColor = ConsoleColor.Blue;

            using (IEnumerator<ConsoleColor> colors = filtered.GetEnumerator())
            {
                while (colors.MoveNext())
                {
                    ConsoleColor color = colors.Current;
                    Console.WriteLine(color);
                }
            }
            Console.WriteLine();

            filterColor = ConsoleColor.Red;

            using (IEnumerator<ConsoleColor> colors = filtered.GetEnumerator())
            {
                while (colors.MoveNext())
                {
                    ConsoleColor color = colors.Current;
                    Console.WriteLine(color);
                }
            }
            Console.WriteLine();
            filterColor = ConsoleColor.Green;

            filtered = enumerable.Where(color => color != filterColor, "color != ConsoleColor.Green").ToList();

            filterColor = ConsoleColor.Blue;

            using (IEnumerator<ConsoleColor> colors = filtered.GetEnumerator())
            {
                while (colors.MoveNext())
                {
                    ConsoleColor color = colors.Current;
                    Console.WriteLine(color);
                }
            }


            Console.ReadLine();


        }
        static bool IsNotGreen(ConsoleColor color)
        {
            return color != ConsoleColor.Green;
        }
        static IEnumerable<ConsoleColor> GetConsoleColors()
        {
            yield return (ConsoleColor.Red);
            yield return (ConsoleColor.Green);
            yield return (ConsoleColor.Blue)    ; 
        }

    }
}
