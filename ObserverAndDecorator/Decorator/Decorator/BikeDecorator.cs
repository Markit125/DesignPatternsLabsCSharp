namespace Decorator
{
    internal abstract class BikeDecorator : IBike
    {
        public abstract string GetBikeDetails();

        public abstract int GetPrice();
    }
}
