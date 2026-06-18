using CarFacade;

class Program
{
    public static void Main(string[] args)
    {
        ICar bmw = new BMW();
        ICar chevrolet = new Chevrolet();
        ICar renault = new Renault();

        FacadeForCar cars = new FacadeForCar(bmw, chevrolet, renault);
        cars.buildBMW();
        cars.buildChevrolet();
        cars.buildRenault();
    }
}
