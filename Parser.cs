using System;
using System.Globalization;

// Выражение разбирается рекурсивным спуском.
// Приоритет снизу вверх: + и -, затем * и /, затем степень справа налево,
// затем унарный знак, затем число, скобки или функция.
public sealed class ExpressionEvaluator
{
    string s;
    int i;

    public double Evaluate(string expression)
    {
        if (expression == null)
            throw new ArgumentException("Пустое выражение.");
        s = expression.Replace(',', '.');
        i = 0;
        Skip();
        if (i >= s.Length)
            throw new ArgumentException("Пустое выражение.");
        double value = ParseAdd();
        Skip();
        if (i < s.Length)
            throw new ArgumentException("Лишние символы в выражении.");
        return Calc.Fit(value);
    }

    double ParseAdd()
    {
        double left = ParseMul();
        while (true)
        {
            Skip();
            if (!Peek('+') && !Peek('-')) break;
            char op = s[i++];
            double right = ParseMul();
            left = op == '+' ? left + right : left - right;
        }
        return left;
    }

    double ParseMul()
    {
        double left = ParseUnary();
        while (true)
        {
            Skip();
            if (!Peek('*') && !Peek('/')) break;
            char op = s[i++];
            double right = ParseUnary();
            if (op == '/')
            {
                if (right == 0)
                    throw new DivideByZeroException("Деление на ноль.");
                left = left / right;
            }
            else left = left * right;
        }
        return left;
    }

    double ParseUnary()
    {
        Skip();
        if (Peek('+') || Peek('-'))
        {
            char op = s[i++];
            double value = ParseUnary();
            return op == '-' ? -value : value;
        }
        return ParsePower();
    }

    double ParsePower()
    {
        double left = ParsePrimary();
        Skip();
        if (!Peek('^')) return left;
        i++;
        double right = ParseUnary();
        return Math.Pow(left, right);
    }

    double ParsePrimary()
    {
        Skip();
        if (i >= s.Length)
            throw new ArgumentException("Ожидалось число или скобка.");
        if (Peek('('))
        {
            i++;
            double inner = ParseAdd();
            Skip();
            Expect(')');
            return inner;
        }
        if (char.IsLetter(s[i]))
            return ParseFunction();
        if (char.IsDigit(s[i]) || Peek('.'))
            return ReadNumber();
        throw new ArgumentException("Ожидалось число или скобка.");
    }

    double ParseFunction()
    {
        int start = i;
        while (i < s.Length && char.IsLetter(s[i])) i++;
        string name = s.Substring(start, i - start).ToLowerInvariant();
        Skip();
        Expect('(');
        double arg = ParseAdd();
        Skip();
        Expect(')');
        if (name == "sqrt")
        {
            if (arg < 0) throw new ArgumentException("Корень из отрицательного числа.");
            return Math.Sqrt(arg);
        }
        if (name == "abs") return Math.Abs(arg);
        if (name == "sin") return Math.Sin(arg);
        if (name == "cos") return Math.Cos(arg);
        if (name == "ln")
        {
            if (arg <= 0) throw new ArgumentException("Логарифм определен для положительных чисел.");
            return Math.Log(arg);
        }
        throw new ArgumentException("Неизвестная функция " + name + ".");
    }

    double ReadNumber()
    {
        int start = i;
        bool dot = false;
        while (i < s.Length && (char.IsDigit(s[i]) || (s[i] == '.' && !dot)))
        {
            if (s[i] == '.') dot = true;
            i++;
        }
        if (start == i || (dot && i == start + 1))
            throw new ArgumentException("Некорректное число.");
        return double.Parse(s.Substring(start, i - start), CultureInfo.InvariantCulture);
    }

    void Skip()
    {
        while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
    }

    bool Peek(char c)
    {
        return i < s.Length && s[i] == c;
    }

    void Expect(char c)
    {
        if (!Peek(c))
            throw new ArgumentException("Ожидался символ '" + c + "'.");
        i++;
    }
}
