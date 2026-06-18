namespace CarSharing
{
    internal abstract class VehicleFactory
    {
        public abstract IFactory GetVehicle(string vehicle);
    }

    internal class ConcreteVehicleFactory : VehicleFactory
    {
        public override IFactory GetVehicle(string vehicle)
        {
            if (vehicle == "Scooter")
            {
                return new Scooter();
            }
            if (vehicle == "Bike")
            {
                return new Bike();
            }

            return null;
        }
    }
}
