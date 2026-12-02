namespace E.Projects.LinqWhere
{
    class program
    {
        static void Main()
        {
            IEnumerable<ConsoleColor> enumerable = GetConsoleColors();

            IEnumerable<ConsoleColor> filtered =  enumerable.Where (color => color != ConsoleColor.Green);

            foreach (ConsoleColor color in filtered)
            {
                Console.WriteLine(color);
            }

            
            Console.ReadLine();
        }

        static IEnumerable<ConsoleColor> GetConsoleColors()
        {
            yield return (ConsoleColor.Red);
            yield return (ConsoleColor.Green);
            yield return (ConsoleColor.Blue)    ; 
        }

    }
}
