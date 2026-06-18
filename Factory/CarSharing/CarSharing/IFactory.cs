namespace CarSharing
{
    internal interface IFactory
    {
        void Drive(int kilometers);
    }

    internal class Scooter : IFactory
    {
        public void Drive(int kilometers)
        {
            Console.WriteLine($"Scooter has driven {kilometers} km");
        }
    }

    internal class Bike : IFactory
    {
        public void Drive(int kilometers)
        {
            Console.WriteLine($"Bike has driven {kilometers} km");
        }
    }
}
