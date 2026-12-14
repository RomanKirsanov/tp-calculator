using System;

public static class Calc
{
    // 10 знаков: модуль результата должен быть строго меньше 10^10.
    public const double Limit = 10000000000.0;

    public static double Add(double a, double b)
    {
        return Fit(a + b);
    }

    public static double Sub(double a, double b)
    {
        return Fit(a - b);
    }

    public static double Mul(double a, double b)
    {
        return Fit(a * b);
    }

    public static double Div(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Деление на ноль.");
        return Fit(a / b);
    }

    public static double Fit(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || Math.Abs(value) >= Limit)
            throw new OverflowException("Превышено 10 знаков.");
        return value;
    }
}
