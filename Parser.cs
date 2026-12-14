using System;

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
        s = Dots(expression);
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
        return Num.Pow(left, right);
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
        if (IsLetter(s[i]))
            return ParseFunction();
        if (IsDigit(s[i]) || Peek('.'))
            return ReadNumber();
        throw new ArgumentException("Ожидалось число или скобка.");
    }

    double ParseFunction()
    {
        string name = "";
        while (i < s.Length && IsLetter(s[i]))
        {
            char ch = s[i];
            if (ch >= 'A' && ch <= 'Z') ch = (char)(ch - 'A' + 'a');
            name += ch;
            i++;
        }
        Skip();
        Expect('(');
        double arg = ParseAdd();
        Skip();
        Expect(')');
        if (name == "sqrt") return Num.Sqrt(arg);
        if (name == "abs") return Num.Abs(arg);
        if (name == "sin") return Num.Sin(arg);
        if (name == "cos") return Num.Cos(arg);
        if (name == "ln") return Num.Ln(arg);
        throw new ArgumentException("Неизвестная функция " + name + ".");
    }

    double ReadNumber()
    {
        int start = i;
        bool dot = false;
        while (i < s.Length && (IsDigit(s[i]) || (s[i] == '.' && !dot)))
        {
            if (s[i] == '.') dot = true;
            i++;
        }
        if (start == i || (dot && i == start + 1))
            throw new ArgumentException("Некорректное число.");
        string token = "";
        for (int k = start; k < i; k++) token += s[k];
        return Num.Parse(token);
    }

    static string Dots(string expression)
    {
        string result = "";
        for (int k = 0; k < expression.Length; k++)
        {
            char ch = expression[k];
            result += ch == ',' ? '.' : ch;
        }
        return result;
    }

    static bool IsLetter(char ch)
    {
        return (ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z');
    }

    static bool IsDigit(char ch)
    {
        return ch >= '0' && ch <= '9';
    }

    static bool IsSpace(char ch)
    {
        return ch == ' ' || ch == '\t';
    }

    void Skip()
    {
        while (i < s.Length && IsSpace(s[i])) i++;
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
