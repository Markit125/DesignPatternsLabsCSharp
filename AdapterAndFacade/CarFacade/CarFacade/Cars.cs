namespace CarFacade
{
    internal interface ICar
    {
        void build();
    }

    internal class BMW : ICar
    {
        public void build()
        {
            Console.WriteLine("Build BMW");
        }
    }

    internal class Chevrolet : ICar
    {
        public void build()
        {
            Console.WriteLine("Build Chevrolet");
        }
    }

    internal class Renault : ICar
    {
        public void build()
        {
            Console.WriteLine("Build Renault");
        }
    }

    internal class FacadeForCar(ICar bmw, ICar chevrolet, ICar renault)
    {
        private ICar _bmw = bmw;
        private ICar _chevrolet = chevrolet;
        private ICar _renault = renault;

        public void buildBMW()
        {
            _bmw.build();
        }

        public void buildChevrolet()
        {
            _chevrolet.build();
        }

        public void buildRenault()
        {
            _renault.build();
        }
    }
}
