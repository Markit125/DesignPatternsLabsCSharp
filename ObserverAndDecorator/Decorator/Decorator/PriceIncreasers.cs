namespace Decorator
{
    internal class PromotionalOffer : BikeDecorator
    {
        private IBike _bike;
        public int promotionalDiscount;

        public PromotionalOffer(IBike bike)
        {
            _bike = bike;
            promotionalDiscount = 500;
        }

        public override string GetBikeDetails()
        {
            return _bike.GetBikeDetails() + ", Promotional Offer";
        }

        public override int GetPrice()
        {
            return _bike.GetPrice() - promotionalDiscount;
        }
    }

    internal class TransportOfficeCharges : BikeDecorator
    {
        private IBike _bike;
        public int transportOfficeCharge;

        public TransportOfficeCharges(IBike bike)
        {
            _bike = bike;
            transportOfficeCharge = 200;
        }

        public override string GetBikeDetails()
        {
            return _bike.GetBikeDetails() + ", Transport Office Charges";
        }

        public override int GetPrice()
        {
            return _bike.GetPrice() + transportOfficeCharge;
        }
    }

    internal class AccessoriesPrice : BikeDecorator
    {
        private IBike _bike;
        public int accessoriesCharge;

        public AccessoriesPrice(IBike bike)
        {
            _bike = bike;
            accessoriesCharge = 1400;
        }

        public override string GetBikeDetails()
        {
            return _bike.GetBikeDetails() + ", Accessories Price";
        }

        public override int GetPrice()
        {
            return _bike.GetPrice() + accessoriesCharge;
        }
    }
}
