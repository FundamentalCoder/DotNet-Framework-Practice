namespace E.Projects.LinqWhere
{
    class Program
    {
        static void Main()
        {
            Colors();

            Lists();

            Console.ReadLine();


        }
        #region
        static void Lists()
        {
            IEnumerable<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };

            IEnumerable<int> filtered = list.Where(IsDevisibleBy2, nameof(IsDevisibleBy2));

            filtered = filtered.Where(IsDevisibleBy3, nameof(IsDevisibleBy3));
            filtered = filtered.Where(IsDevisibleBy4, nameof(IsDevisibleBy4));
            using (IEnumerator<int> numbers = filtered.GetEnumerator())
            {
                while (numbers.MoveNext())
                {
                    int number = numbers.Current;
                    Console.WriteLine(number);
                }
            }
            Console.WriteLine();

            filtered = list.Where(IsDevisibleBy2, nameof(IsDevisibleBy2)).ToList();

            filtered = filtered.Where(IsDevisibleBy3, nameof(IsDevisibleBy3)).ToList();
            filtered = filtered.Where(IsDevisibleBy4, nameof(IsDevisibleBy4)).ToList();
            using (IEnumerator<int> numbers = filtered.GetEnumerator())
            {
                while (numbers.MoveNext())
                {
                    int number = numbers.Current;
                    Console.WriteLine(number);
                }
            }
            Console.WriteLine();
        }
        static bool IsDevisibleBy2(int zahl)
        {
            bool result = zahl % 2 == 0;
            Console.WriteLine($"Number: {zahl: D2} is divisible by 2: {result}");
            return result;
        }
        static bool IsDevisibleBy3(int zahl)
        {
            bool result = zahl % 3 == 0;
            Console.WriteLine($"Number: {zahl: D2} is divisible by 3: {result}");
            return result;
        }
        static bool IsDevisibleBy4(int zahl)
        {
            bool result = zahl % 4 == 0;
            Console.WriteLine($"Number: {zahl: D2} is divisible by 4: {result}");
            return result;
        }

        #endregion
        #region Colors
        private static void Colors()
        {
            IEnumerable<ConsoleColor> enumerable = new ColorEnumerable();

            IEnumerable<ConsoleColor> filtered = enumerable.Where(color => color != ConsoleColor.Green);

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
        #endregion
    }
}
