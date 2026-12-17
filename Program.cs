using System;

class Program
{
    static void Main()
    {
        int positiveSum = 0;

        Console.Write("Введите число (0 — завершить): ");
        int number = int.Parse(Console.ReadLine() ?? "");

        while (number != 0)
        {
            if (number > 0)
            {
                positiveSum += number;
            }

            Console.Write("Введите следующее число (0 — завершить): ");
            number = int.Parse(Console.ReadLine() ?? "");
        }

        Console.WriteLine($"Сумма положительных чисел: {positiveSum}");
    }
}
