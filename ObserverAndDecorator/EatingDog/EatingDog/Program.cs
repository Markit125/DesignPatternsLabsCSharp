using EatingDog;

class Program
{
    static void Main(string[] args)
    {
        string name = Console.ReadLine()!;
        Animal dog = new Dog();
        dog.SetName(name);

        Console.WriteLine(dog.GetName());
        dog.Eat();
    }
}
