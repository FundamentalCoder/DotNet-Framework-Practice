
using E.Project.IEnumerable;

StringEnumerable stringEnumerable = new StringEnumerable();

//Implizit
foreach (string color in stringEnumerable)
{
    Console.WriteLine(color);
}

//explizit
IEnumerator<string> colors = stringEnumerable.GetEnumerator();

    while (colors.MoveNext())
    {
        string color = colors.Current;
        Console.WriteLine(color);
    }
    colors.Dispose();