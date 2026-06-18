using PersonList;

class Program
{
    static void Main(string[] args)
    {
        var personList = new List<Person>();
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Write name:");
            string name = Console.ReadLine()!;
            Console.WriteLine("Write age:");
            uint age = Convert.ToUInt32(Console.ReadLine());
            personList.Add(new Person(name, age));
        }

        foreach (var person in personList)
        {
            Console.WriteLine(person.ToString());
        }
    }
}
