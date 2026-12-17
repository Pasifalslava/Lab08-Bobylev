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
