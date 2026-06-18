class Program
{
    class Car
    {
        public string model;
        public int yearOfProduction;

        public Car(string model, int yearOfProduction)
        {
            this.model = model;
            this.yearOfProduction = yearOfProduction;
        }
    }

    public static void Main(string[] args)
    {
        int carsCount = 3;
        Car[] cars = new Car[carsCount];

        for (int i = 0; i < carsCount; i++)
        {
            string model = Console.ReadLine()!;
            int yearOfProduction = Convert.ToInt32(Console.ReadLine());
            cars[i] = new Car(model, yearOfProduction);
        }

        for (int i = 0; i < carsCount; i++)
        {
            for (int j = i + 1; j < carsCount; j++)
            {
                if (cars[i].yearOfProduction > cars[j].yearOfProduction)
                {
                    Car temp = cars[i];
                    cars[i] = cars[j];
                    cars[j] = temp;
                }
            }
        }

        foreach (Car car in cars)
        {
            Console.WriteLine($"Model: {car.model}, Year Of Production: {car.yearOfProduction}");
        }
    }
}