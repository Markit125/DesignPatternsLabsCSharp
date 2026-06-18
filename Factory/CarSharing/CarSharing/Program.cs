using CarSharing;

class Program
{
    public static void Main(string[] args)
    {
        VehicleFactory factory = new ConcreteVehicleFactory();
        IFactory scooter = factory.GetVehicle("Scooter");
        IFactory bike = factory.GetVehicle("Bike");

        scooter.Drive(16);
        bike.Drive(42);
    }
}
