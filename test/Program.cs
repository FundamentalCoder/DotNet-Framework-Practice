IEnumerable<int> Zahlen()
{
    yield return 1;
    yield return 2;
    yield return 3;
}

foreach (int zahl in Zahlen())
{
    Console.WriteLine(zahl);
}