namespace Calculator;

public static class Calculator
{
    public static int Add(int a, int b) => a + b;

    public static int Subtract(int a, int b) => a - b;

    public static int Multiply(int a, int b) => a * b;

    public static double Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }

        return (double)a / b;
    }

    // Intentionally left without tests so coverage is below 100%.
    public static bool IsEven(int number) => number % 2 == 0;
}
