class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the distance in meters:");
        float distanceMeters = Convert.ToSingle(Console.ReadLine());

        Console.WriteLine("Enter the hours:");
        float hours = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine("Enter the minutes:");
        float minutes = Convert.ToSingle(Console.ReadLine());
        Console.WriteLine("Enter the seconds:");
        float seconds = Convert.ToSingle(Console.ReadLine());

        float totalSeconds = (hours * 3600) + (minutes * 60) + seconds;
        float speedKmh = distanceMeters / 1000f / (totalSeconds / 3600f);
        Console.WriteLine($"Speed in km/h is {speedKmh:F6}");

        float speedMps = distanceMeters / totalSeconds;
        Console.WriteLine($"Speed in meters/sec is {speedMps:F6}");

        float speedMph = speedKmh / 1.609f;
        Console.WriteLine($"Speed in miles/h is {speedMph:F6}");
    }
}
