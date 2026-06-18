class Program
{
    public static void Main(string[] args)
    {
        int[] numbers = new int[10];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                Console.Write(num + " ");
            }
        }
    }
}
