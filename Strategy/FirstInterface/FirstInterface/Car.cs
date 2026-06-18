namespace FirstInterface
{
    internal class Car : IVehiculo
    {
        private int _fuelAmount;

        public Car(int fuelAmount)
        {
            _fuelAmount = fuelAmount;
        }

        public void Drive()
        {
            if (_fuelAmount > 0)
            {
                Console.WriteLine("Driving");
            }
        }

        public bool Refuel(int fuelAmount)
        {
            _fuelAmount += fuelAmount;
            return true;
        }
    }
}
