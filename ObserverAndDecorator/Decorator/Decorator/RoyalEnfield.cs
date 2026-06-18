namespace Decorator
{
    internal class RoyalEnfield : IBike
    {
        public string GetBikeDetails()
        {
            return "Royal Enfield *bike description*";
        }

        public int GetPrice()
        {
            return 5000;
        }
    }
}
