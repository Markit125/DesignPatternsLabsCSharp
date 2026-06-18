class Program
{
    public static void Main(string[] args)
    {
        int groupsCount = 2;
        int pupilsCount = 5;
        int[,] grades = new int[groupsCount, pupilsCount];

        for (int i = 0; i < groupsCount; i++)
        {
            for (int j = 0; j < pupilsCount; j++)
            {
                grades[i, j] = Convert.ToInt16(Console.ReadLine());
            }
        }

        for (int i = 0; i < groupsCount; i++)
        {
            float sum = 0;
            for (int j = 0; j < pupilsCount; j++)
            {
                sum += grades[i, j];    
            }

            Console.WriteLine($"Group {i + 1}: {sum / pupilsCount}");
        }
        
    }
}
