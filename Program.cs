using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("Калькулятор");
        Console.WriteLine("Операции: +  -  *  /  ^    скобки: ( )");
        Console.WriteLine("Функции: sqrt  abs  sin  cos  ln");
        Console.WriteLine("sin и cos считаются в радианах. Пустая строка или exit — выход.");
        ExpressionEvaluator eval = new ExpressionEvaluator();
        while (true)
        {
            Console.Write("> ");
            string line = Console.ReadLine();
            if (line == null) break;
            string text = line.Trim();
            if (text.Length == 0 || text == "exit" || text == "выход") break;
            if (text == "help")
            {
                Console.WriteLine("Пример: (2+3)*4    2^3^2    sqrt(16)+abs(-2)");
                continue;
            }
            try
            {
                double value = eval.Evaluate(text);
                Console.WriteLine(value.ToString("0.##########", CultureInfo.CurrentCulture));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}
