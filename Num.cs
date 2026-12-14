using System;

// Арифметика, которой нет среди операций языка: модуль, корень, степень,
// синус, косинус, логарифм, округление и сортировка. Всё считается циклами.
public static class Num
{
    const double Pi = 3.141592653589793;
    const double TwoPi = 6.283185307179586;
    const double Ln2 = 0.6931471805599453;

    public static double Abs(double x)
    {
        return x < 0 ? -x : x;
    }

    public static double Min(double a, double b)
    {
        return a < b ? a : b;
    }

    public static double Max(double a, double b)
    {
        return a > b ? a : b;
    }

    public static int Min(int a, int b)
    {
        return a < b ? a : b;
    }

    public static int Max(int a, int b)
    {
        return a > b ? a : b;
    }

    public static bool IsBad(double x)
    {
        return Unordered(x, x) || x > 1e300 || x < -1e300;
    }

    static bool Unordered(double a, double b)
    {
        return a != b;
    }

    public static int Round(double x)
    {
        if (x >= 0) return (int)(x + 0.5);
        return (int)(x - 0.5);
    }

    public static double Sqrt(double x)
    {
        if (x < 0) throw new ArgumentException("Корень из отрицательного числа.");
        if (x == 0) return 0;
        double g = x < 1 ? 1 : x;
        for (int i = 0; i < 80; i++)
            g = 0.5 * (g + x / g);
        return g;
    }

    public static double Pow(double a, double b)
    {
        if (b == 0) return 1;
        if (a == 0) return 0;
        if (IsWhole(b))
            return PowInt(a, (int)b);
        if (a < 0)
            throw new ArgumentException("Дробная степень отрицательного числа.");
        return Exp(b * Ln(a));
    }

    public static double Sin(double x)
    {
        x = Reduce(x);
        double term = x;
        double sum = x;
        double x2 = x * x;
        for (int n = 1; n < 24; n++)
        {
            term = -term * x2 / ((2 * n) * (2 * n + 1));
            sum += term;
        }
        return sum;
    }

    public static double Cos(double x)
    {
        x = Reduce(x);
        double term = 1;
        double sum = 1;
        double x2 = x * x;
        for (int n = 1; n < 24; n++)
        {
            term = -term * x2 / ((2 * n - 1) * (2 * n));
            sum += term;
        }
        return sum;
    }

    public static double Ln(double x)
    {
        if (x <= 0) throw new ArgumentException("Логарифм определен для положительных чисел.");
        if (Abs(x - 1) < 1e-15) return 0;
        double extra = 0;
        while (x > 2)
        {
            x *= 0.5;
            extra += Ln2;
        }
        while (x < 1)
        {
            x *= 2;
            extra -= Ln2;
        }
        double y = (x - 1) / (x + 1);
        double y2 = y * y;
        double term = y;
        double sum = 0;
        for (int n = 0; n < 40; n++)
        {
            sum += term / (2 * n + 1);
            term *= y2;
        }
        return 2 * sum + extra;
    }

    public static double Exp(double x)
    {
        if (x < 0) return 1.0 / Exp(-x);
        int n = 0;
        while (x > Ln2)
        {
            x -= Ln2;
            n++;
            if (n > 2000) return 1e300;
        }
        double term = 1;
        double sum = 1;
        for (int i = 1; i < 40; i++)
        {
            term *= x / i;
            sum += term;
        }
        double scale = 1;
        for (int i = 0; i < n; i++) scale *= 2;
        return sum * scale;
    }

    public static double Parse(string text)
    {
        int i = 0;
        int sign = 1;
        if (text.Length > 0 && text[0] == '-') { sign = -1; i++; }
        else if (text.Length > 0 && text[0] == '+') i++;
        double whole = 0;
        bool any = false;
        while (i < text.Length && text[i] >= '0' && text[i] <= '9')
        {
            whole = whole * 10 + (text[i] - '0');
            i++;
            any = true;
        }
        double frac = 0;
        double div = 1;
        if (i < text.Length && text[i] == '.')
        {
            i++;
            while (i < text.Length && text[i] >= '0' && text[i] <= '9')
            {
                frac = frac * 10 + (text[i] - '0');
                div *= 10;
                i++;
                any = true;
            }
        }
        if (!any) throw new ArgumentException("Некорректное число.");
        return sign * (whole + frac / div);
    }

    public static void SortAscending(double[] keys, int[] items)
    {
        for (int i = 1; i < keys.Length; i++)
        {
            double key = keys[i];
            int item = items[i];
            int j = i - 1;
            while (j >= 0 && keys[j] > key)
            {
                keys[j + 1] = keys[j];
                items[j + 1] = items[j];
                j--;
            }
            keys[j + 1] = key;
            items[j + 1] = item;
        }
    }

    public static void Reverse(double[] a)
    {
        int i = 0;
        int j = a.Length - 1;
        while (i < j)
        {
            double t = a[i];
            a[i] = a[j];
            a[j] = t;
            i++;
            j--;
        }
    }

    public static void Reverse(int[] a)
    {
        int i = 0;
        int j = a.Length - 1;
        while (i < j)
        {
            int t = a[i];
            a[i] = a[j];
            a[j] = t;
            i++;
            j--;
        }
    }

    static bool IsWhole(double b)
    {
        if (Abs(b) > 1000000000) return false;
        int n = (int)b;
        if (b < 0 && n != b) n--;
        return Abs(b - n) < 1e-10;
    }

    static double PowInt(double a, int e)
    {
        if (e < 0)
        {
            if (a == 0) throw new DivideByZeroException("Деление на ноль.");
            return 1.0 / PowInt(a, -e);
        }
        double result = 1;
        double baseValue = a;
        int exp = e;
        while (exp > 0)
        {
            if ((exp % 2) == 1) result *= baseValue;
            baseValue *= baseValue;
            exp /= 2;
        }
        return result;
    }

    static double Reduce(double x)
    {
        while (x > Pi) x -= TwoPi;
        while (x < -Pi) x += TwoPi;
        return x;
    }
}
