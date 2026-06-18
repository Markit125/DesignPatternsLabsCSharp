using Decorator;

class Program
{
    public static void PrintBikeInfo(IBike bike)
    {
        Console.WriteLine($"Details: {bike.GetBikeDetails()}");
        Console.WriteLine($"Price: {bike.GetPrice()}");
    }

    public static void Main(string[] args)
    {
        IBike bikeOne = new RoyalEnfield();
        bikeOne = new PromotionalOffer(bikeOne);
        bikeOne = new TransportOfficeCharges(bikeOne);
        bikeOne = new AccessoriesPrice(bikeOne);

        PrintBikeInfo(bikeOne);

        IBike bikeTwo = new RoyalEnfield();
        PrintBikeInfo(bikeTwo);

        IBike bikeThree = new RoyalEnfield();
        bikeThree = new AccessoriesPrice(bikeThree);

        PrintBikeInfo(bikeThree);
    }
}
