using Iterator;

class Program
{
    public static void Main(string[] args)
    {
        int countStrings = 5;
        List<string> list = new List<string>();

        for (int i = 0; i < countStrings; i++)
        {
            list.Add(i.ToString());
        }

        MyAggregate aggregate = new MyAggregate(list);
        IIterator iterator = aggregate.GetIterator();

        Console.WriteLine("Items:");
        while (!iterator.IsDone())
        {
            Console.WriteLine(iterator.NextItem());
        }

        Console.WriteLine("First Item: " + iterator.FirstItem());
    }
}
