using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть температуру:");
        double temp = double.Parse(Console.ReadLine());

        Console.WriteLine("Виберіть конвертацію:");
        Console.WriteLine("1 - Фаренгейт → Цельсій");
        Console.WriteLine("2 - Цельсій → Фаренгейт");
        int choice = int.Parse(Console.ReadLine());

        double result;
        string from, to;

        if (choice == 1)
        {
            result = (temp - 32) * 5.0 / 9.0;
            from = "°F";
            to = "°C";
        }
        else if (choice == 2)
        {
            result = temp * 9.0 / 5.0 + 32;
            from = "°C";
            to = "°F";
        }
        else
        {
            Console.WriteLine("Невірний вибір.");
            return;
        }

        Console.WriteLine($"{temp}{from} = {result:F2}{to}");
    }
}