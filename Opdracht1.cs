
using System;

public class UserInfo
{
    static void Main()
    {
        Console.WriteLine("Wat is je naam?");
        string naam = Console.ReadLine();

        Console.WriteLine("Hoe oud ben je?");
        int leeftijd = int.Parse(Console.ReadLine());

        Console.WriteLine("Hoi " + naam + ", je bent " + leeftijd + " jaar oud!");
    }
}

