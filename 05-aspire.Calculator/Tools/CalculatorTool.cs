using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Calculator.Tools;

[McpServerToolType]
public class CalculatorTool
{
    [McpServerTool, Description("Adds two numbers")]
    public double Add(double a, double b) => a + b;

    [McpServerTool, Description("Subtracts the second number from the first")]
    public double Subtract(double a, double b) => a - b;

    [McpServerTool, Description("Multiplies two numbers")]
    public double Multiply(double a, double b) => a * b;

    [McpServerTool, Description("Divides the first number by the second")]
    public double Divide(double a, double b)
    {
        if (b == 0) throw new ArgumentException("Cannot divide by zero.");
        return a / b;
    }

    [McpServerTool, Description("Finds the next 5 prime numbers after the given number")]
    public List<long> NextFivePrimeNumbers(long startNumber)
    {
        var result = new List<long>(5);
        long number = startNumber;
        
        while (result.Count < 5)
        {
            number++;
            if (IsPrime(number))
            {
                result.Add(number);
            }
        }
        
        return result;
    }
    
    // Helper method to efficiently check if a number is prime
    private static bool IsPrime(long number)
    {
        if (number <= 1) return false;
        if (number <= 3) return true;
        if (number % 2 == 0 || number % 3 == 0) return false;
        
        // Check divisibility using the 6k±1 optimization
        for (long i = 5; i * i <= number; i += 6)
        {
            if (number % i == 0 || number % (i + 2) == 0)
            {
                return false;
            }
        }
        
        return true;
    }
}