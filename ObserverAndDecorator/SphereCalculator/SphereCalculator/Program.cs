using Sphere;

class Program
{
    static void Main(string[] args)
    {
        double radius = Convert.ToDouble(Console.ReadLine());
        double surface = SphereCalculator.CalculateSurfaceArea(radius);
        double volume = SphereCalculator.CalculateVolume(radius);

        Console.WriteLine($"Surface: {Math.Round(surface, 2)}");
        Console.WriteLine($"Volume: {Math.Round(volume, 2)}");
    }
}
