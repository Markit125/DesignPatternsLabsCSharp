class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter animal name: ");
        string name = Console.ReadLine()!;

        Console.WriteLine("Enter the weight of the animal (in kg): ");
        float weight = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine("Enter the animal's age (in years): ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Animal: " + name);
        Console.WriteLine("Weight: " + weight + " kg");
        Console.WriteLine("Age: " + age + " year(s)/years");
        Console.WriteLine("Age in human years: " + age * 7);
    }
}
