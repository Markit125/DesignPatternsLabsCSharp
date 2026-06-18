class Program
{
    public static void Main(string[] args)
    {
        int countStrings = 5;
        List<string> stringList = new List<string>(countStrings);

        for (int i = 0; i < countStrings; i++)
        {
            stringList.Add(Console.ReadLine()!);
        }

        var filteredStringList = stringList.Where(s => s.StartsWith('a') || s.EndsWith('a'));

        foreach (string s in filteredStringList)
        {
            Console.WriteLine(s);
        }
    }
}
