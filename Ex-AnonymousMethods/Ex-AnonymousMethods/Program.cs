using System.Reflection.Metadata;

class Program
{
    static void Main(string[] args)
    {
        PerformOperation(10, 20, (a, b) => a + b);
        PerformOperation(10, 20, (a, b) => a - b);
        PerformOperation(10, 20, (a, b) => a * b);
        PerformOperation(10, 20, (a, b) => a / b);

        //PerformOperation(10, 20, new JD((a, b) =>  a / b));
        PerformOperation(10, 20, (a, b) => a / b);



    }

    delegate double JD(double a, double b);
    public static double PerformOperation(double a, double b, Func<double, double, double> operation)
    {
        Console.WriteLine($"Performing operation: {a} and {b}");
        double result = operation(a, b);
        Console.WriteLine($"Result of operation: {result}");
        return result;
    }
}