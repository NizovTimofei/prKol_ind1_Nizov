using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Проверка, является ли строка s2 обратной s1 ===\n");
        Console.Write("Введите строку s1: ");
        string s1 = Console.ReadLine() ?? "";
        Console.Write("Введите строку s2: ");
        string s2 = Console.ReadLine() ?? "";
        Console.WriteLine();
        Console.WriteLine($"Вы ввели:");
        Console.WriteLine($"s1 = \"{s1}\"");
        Console.WriteLine($"s2 = \"{s2}\"");
        bool result = IsReverseUsingLINQ(s1, s2);
        Console.WriteLine($"\nРезультат: {result}");
        if (result)
        {
            Console.WriteLine($"Строка \"{s2}\" является обратной строке \"{s1}\"");
        }
        else
        {
            Console.WriteLine($"Строка \"{s2}\" НЕ является обратной строке \"{s1}\"");
        }
        string reversedS1 = new string(s1.Reverse().ToArray());
        Console.WriteLine($"\nОбратная строка s1 = \"{reversedS1}\"");
    }

    static bool IsReverseUsingLINQ(string s1, string s2)
    {
        if (s1.Length != s2.Length)
            return false;
        return s1.Reverse().SequenceEqual(s2);
    }
}