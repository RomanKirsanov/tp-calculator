using System;

class Tests
{
    static int passed;
    static int failed;
    static readonly ExpressionEvaluator Eval = new ExpressionEvaluator();

    static void Main()
    {
        Console.WriteLine("UNIT");
        Check("1 + 2 = 3", Near(Calc.Add(1, 2), 3));
        Check("1.5 + 2.5 = 4", Near(Calc.Add(1.5, 2.5), 4));
        Check("-1 + 1 = 0", Near(Calc.Add(-1, 1), 0));
        Check("-1 + -2 = -3", Near(Calc.Add(-1, -2), -3));
        Check("граница 10 знаков: 9999999998 + 1", Near(Calc.Add(9999999998, 1), 9999999999));
        Expect("11 знаков: 9999999999 + 1", delegate { Calc.Add(9999999999, 1); });
        Check("граница отрицательных: -9999999998 + -1", Near(Calc.Add(-9999999998, -1), -9999999999));
        Expect("11 отрицательных знаков", delegate { Calc.Add(-9999999999, -1); });
        Check("5 - 3 = 2", Near(Calc.Sub(5, 3), 2));
        Check("6 * 7 = 42", Near(Calc.Mul(6, 7), 42));
        Check("8 / 2 = 4", Near(Calc.Div(8, 2), 4));
        Expect("деление на ноль", delegate { Calc.Div(1, 0); });

        Console.WriteLine("EXPRESSIONS");
        Check("приоритет 2+3*4 = 14", Eq("2+3*4", 14));
        Check("скобки (2+3)*4 = 20", Eq("(2+3)*4", 20));
        Check("левая ассоциативность 10-3-2 = 5", Eq("10-3-2", 5));
        Check("левая ассоциативность 8/4/2 = 1", Eq("8/4/2", 1));
        Check("унарный минус слабее степени: -2^2 = -4", Eq("-2^2", -4));
        Check("скобки меняют степень: (-2)^2 = 4", Eq("(-2)^2", 4));
        Check("степень справа налево: 2^3^2 = 512", Eq("2^3^2", 512));
        Check("функции sqrt и abs", Eq("sqrt(16)+abs(-2)", 6));
        Check("sin(0) = 0", Eq("sin(0)", 0));
        Check("cos(0) = 1", Eq("cos(0)", 1));
        Check("ln(1) = 0", Eq("ln(1)", 0));
        Check("запятая как десятичный разделитель", Eq("1,5+2,5", 4));
        Check("пробелы не мешают", Eq("  ( 2 + 3 ) * 4 ", 20));
        Check("вложенные скобки", Eq("((2+3)*(4-1))", 15));
        Check("унарный плюс", Eq("+5", 5));
        Expect("деление на ноль в выражении", delegate { Eval.Evaluate("1/0"); });
        Expect("пустое выражение", delegate { Eval.Evaluate("   "); });
        Expect("оборванное выражение", delegate { Eval.Evaluate("2+"); });
        Expect("незакрытая скобка", delegate { Eval.Evaluate("(2+3"); });
        Expect("неизвестная функция", delegate { Eval.Evaluate("foo(1)"); });
        Expect("корень из отрицательного", delegate { Eval.Evaluate("sqrt(-1)"); });
        Expect("логарифм нуля", delegate { Eval.Evaluate("ln(0)"); });
        Expect("переполнение в выражении", delegate { Eval.Evaluate("9999999999+1"); });
        Check("корень Ньютона sqrt(2)", Eq("sqrt(2)", 1.41421356237));
        Check("синус ряда sin(pi/6)", Eq("sin(0.523598775598299)", 0.5));
        Check("логарифм ряда ln(e)", Eq("ln(2.718281828459045)", 1));
        Check("целая степень 2^10", Eq("2^10", 1024));

        Console.WriteLine("PASSED " + passed);
        Console.WriteLine("FAILED " + failed);
        if (failed > 0) Environment.Exit(1);
    }

    static bool Eq(string expression, double expected)
    {
        return Near(Eval.Evaluate(expression), expected);
    }

    static bool Near(double actual, double expected)
    {
        return Num.Abs(actual - expected) < 1e-8;
    }

    static void Check(string name, bool ok)
    {
        if (ok) { passed++; Console.WriteLine("OK  " + name); }
        else { failed++; Console.WriteLine("FAIL " + name); }
    }

    static void Expect(string name, Action action)
    {
        try
        {
            action();
            failed++;
            Console.WriteLine("FAIL " + name + " (исключения не было)");
        }
        catch (Exception)
        {
            passed++;
            Console.WriteLine("OK  " + name);
        }
    }
}
