using FirstInterface;

class Program
{
    public static void Main(string[] args)
    {
        Car car = new Car(0);
        int refuelAmount = Convert.ToInt32(Console.ReadLine());
        car.Refuel(refuelAmount);
        car.Drive();
    }
}
