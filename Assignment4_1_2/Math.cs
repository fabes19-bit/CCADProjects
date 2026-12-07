using System;

namespace Assignment4_1_2;

/// <summary>
/// Concrete implementation of ICalculator providing arithmetic methods.
/// Note: Instantiated via Assignment4_1_2.Math or namespace-qualified to distinguish from System.Math.
/// </summary>
public class Math : ICalculator
{
    public double Add(double a, double b) => a + b;

    public double Subtract(double a, double b) => a - b;

    public double Multiply(double a, double b) => a * b;

    public double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }

        return a / b;
    }
}
