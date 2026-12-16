using System;

class Program
{
    static int BerekenLeeftijd(int jaar, int maand, int dag)
    {
        int leeftijd = DateTime.Now.Year - jaar;

        if (DateTime.Now.Month < maand)
        {
            leeftijd = leeftijd - 1;
        }
        else if (DateTime.Now.Month == maand && DateTime.Now.Day < dag)
        {
            leeftijd = leeftijd - 1;
        }

        return leeftijd;
    }

    static bool MagStemmen(int leeftijd)
    {
        if (leeftijd >= 18)
        {
            return true;
        }
        return false;
    }
    static string LeukeTekst(int leeftijd)
    {
        if (MagStemmen(leeftijd) == false)
        {
            return "nog even wachten dan ben je volwassen!";
        }

        if (leeftijd < 30)
        {
            return "je bent lekker jong, geniet ervan!";
        }
        else if (leeftijd < 60)
        {
            return "je zit midden in het leven!";
        }
        else
        {
            return "je hebt al veel meegemaakt, geniet van de rust!";
        }
    }

    static void Main()
    {
        Console.WriteLine("Leeftijd berekenaar");

        Console.WriteLine("wat is je geboortejaar?");
        int jaar = int.Parse(Console.ReadLine());

        Console.WriteLine("geboortemaand? (1 t/m 12)");
        int maand = int.Parse(Console.ReadLine());

        Console.WriteLine("geboortedag?");
        int dag = int.Parse(Console.ReadLine());

        int leeftijd = BerekenLeeftijd(jaar, maand, dag);
        Console.WriteLine("je bent " + leeftijd + " jaar.");

        if (MagStemmen(leeftijd) == true)
        {
            Console.WriteLine("je mag stemmen!");
        }
        else
        {
            Console.WriteLine("je mag nog niet stemmen.");
        }

        Console.WriteLine(LeukeTekst(leeftijd));

        Console.ReadLine();
    }
}