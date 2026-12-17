using System;

class Program
{
    static void Main()
    {
        int i = 20;

        while (i >= 10)
        {
            Console.WriteLine(i);
            i--;
        }

        Console.WriteLine("Готово!");
    }
}

using System;

class Program
{
    static void Main()
    {
        int i = 1;
        int count = 0;

        while (i <= 30)
        {
            if (i % 2 == 0)
            {
                count++;
            }

            i++;
        }

        Console.WriteLine($"Количество чисел: {count}");
    }
}

using System;

class Program
{
    static void Main()
    {
        int positiveCount = 0;

        Console.Write("Введите число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine() ?? "");

        while (number != 0)
        {
            if (number > 0)
            {
                positiveCount++;
            }

            Console.Write("Введите следующее число (0 — завершить): ");
            number = int.Parse(Console.ReadLine() ?? "");
        }

        Console.WriteLine($"Количество положительных чисел: {positiveCount}");
    }
}

using System;

class Program
{
    static void Main()
    {
        int sum = 0;

        Console.Write("Введите целое число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine() ?? "");

        while (number != 0)
        {
            sum += number;

            Console.Write("Введите следующее число (0 — завершить): ");
            number = int.Parse(Console.ReadLine() ?? "");
        }

        Console.WriteLine($"Сумма введённых чисел: {sum}");
    }
}
