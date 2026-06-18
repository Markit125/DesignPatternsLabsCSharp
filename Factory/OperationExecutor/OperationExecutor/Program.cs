class Program
{
    private static bool ParseNumber(string strValue, ref float value)
    {
        if (!float.TryParse(strValue, out float firstValue))
        {
            Console.WriteLine("Unrecognized character");
            return false;
        }

        value = firstValue;

        return true;
    }

    public static void Main(string[] args)
    {
        float firstNumber = 0, secondNumber = 0;

        string? firstInput = Console.ReadLine();
        if (firstInput == null || !ParseNumber(firstInput, ref firstNumber))
        {
            return;
        }

        string[] operators = { "+", "-", "*", "/" };
        string? operatorInput = Console.ReadLine();
        if (operatorInput == null || !operators.Contains(operatorInput))
        {
            Console.WriteLine("Unrecognized character");
            return;
        }

        string? secondInput = Console.ReadLine();
        if (secondInput == null || !ParseNumber(secondInput, ref secondNumber))
        {
            return;
        }

        float result = 0;
        switch (operatorInput)
        {
            case "+":
                result = firstNumber + secondNumber; break;
            case "-":
                result = firstNumber - secondNumber; break;
            case "*":
                result = firstNumber * secondNumber; break;
            case "/":
                result = firstNumber / secondNumber; break;
        }

        Console.WriteLine($"{firstNumber}{operatorInput}{secondNumber}={result}");
    }
}
