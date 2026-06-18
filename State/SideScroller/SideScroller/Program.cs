using SideScroller;

class Program
{
    public static void Main(string[] args)
    {
        Hero hero = new Hero("Jumper");
        Console.WriteLine(hero.GetState());
        hero.HandleInput("w");
        Console.WriteLine(hero.GetState());
    }
}