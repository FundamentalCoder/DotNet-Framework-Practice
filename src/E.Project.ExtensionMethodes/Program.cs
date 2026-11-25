namespace E.Project.ExtensionMethodes
{
    class Program
    {
        static void Main()
        {
            string s = null;

            if(s.IsNotEmpty())
            {
                Console.WriteLine(s);
            }
            s = "Hallo";

            if(StringExtensions.IsNotEmpty(s))
            {
                Console.WriteLine(s);
            }
        }
    }
}