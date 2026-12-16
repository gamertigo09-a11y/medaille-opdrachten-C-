using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Getallen 1 t/m 10:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("");

        Console.WriteLine("Tafel van 5:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("5 x " + i + " = " + (5 * i));
        }

        Console.WriteLine("");

        Console.WriteLine("Welke tafel wil je zien?");
        int tafel = int.Parse(Console.ReadLine());

        Console.WriteLine("Tot hoeveel wil je rekenen?");
        int tot = int.Parse(Console.ReadLine());

        for (int i = 1; i <= tot; i++)
        {
            Console.WriteLine(tafel + " x " + i + " = " + (tafel * i));
        }

        Console.ReadLine();
    }
}