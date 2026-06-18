using WorkersInfo;

class Program
{
    public static void Main(string[] args)
    {
        Workers workers = new Workers();

        Console.WriteLine("Enter information about employees (Nmae; Surnam; Position; Salary)");
        string? str;

        while (true)
        {
            str = Console.ReadLine();
            if (string.IsNullOrEmpty(str))
            {
                break;
            }

            string[] data = str.Split(';');
            string name = data[0];
            string surname = data[1];
            string position = data[2];
            int salary = Convert.ToInt32(data[3]);

            Worker worker = new Worker(name, surname, position, salary);
            workers.AddWorker(worker);
        }
        
        Console.WriteLine("Average salary: " + workers.CalculateAverageSalary());
    }
}