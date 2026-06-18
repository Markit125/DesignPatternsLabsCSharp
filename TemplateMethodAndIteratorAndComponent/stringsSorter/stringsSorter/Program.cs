using StringsSorter;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter a list of strings separated by a symbol ';':");

        string[] strings = Console.ReadLine()!.Split(";");
        List<ComparableString> stringsList = new List<ComparableString>(strings.Length);

        for (int i = 0; i < strings.Length; i++)
        {
            stringsList.Add(new ComparableString(strings[i]));
        }

        Console.WriteLine("Select a sort condition:\n1 - Ascending string length\n2 - Descending string length");

        int sortCondition = Convert.ToInt32(Console.ReadLine());
        if (sortCondition == 1)
        {
            ComparableString.CurrentSortCondition = SortCondition.Ascending;
        }
        else if (sortCondition == 2)
        {
            ComparableString.CurrentSortCondition = SortCondition.Descending;
        }
        else
        {
            Console.WriteLine("Wrong input");
            return;
        }

        stringsList.Sort();

        foreach (ComparableString str in stringsList)
        {
            Console.WriteLine(str.Value);
        }
    }
}
