namespace E.Project.ExtensionMethodes
{
    class Program
    {
        static void Main()
        {
            string s = null;

            if (s.IsNotEmpty())
            {
                Console.WriteLine(s);
            }
            s = "Hallo";

            if (StringExtensions.IsNotEmpty(s))
            {
                Console.WriteLine(s);
            }
            s.PrintToConsole();
            //Expliziert Aufruf der Erweiterungsmethode
            ObjectExtension.PrintToConsole(s);
            //cast ?
            ((object)s).PrintToConsole();

            List<string> list = new List<string>() { "Hallo", "Welt", "tschau" };
            
            list.PrintToConsole();
            Car car =new Car();

            car.Drive();

            car.Stop();



        }
    }
}