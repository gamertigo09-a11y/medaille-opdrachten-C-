using System;

class Program
{
    static void Main()
    {
        string kamer = "keuken";
        bool spelen = true;

        while (spelen == true)
        {
            Console.WriteLine("");
            Console.WriteLine("Je bent nu in de " + kamer);
            Console.WriteLine("Waar wil je heen?");

            if (kamer == "keuken")
            {
                Console.WriteLine("gang, woonkamer of tuin");
            }
            else if (kamer == "gang")
            {
                Console.WriteLine("keuken, wc of trap");
            }
            else if (kamer == "woonkamer")
            {
                Console.WriteLine("keuken of trap");
            }
            else if (kamer == "tuin")
            {
                Console.WriteLine("keuken of schuur");
            }
            else if (kamer == "trap")
            {
                Console.WriteLine("gang, woonkamer of zolder");
            }
            else if (kamer == "schuur")
            {
                Console.WriteLine("tuin of gang");
            }

            string keuze = Console.ReadLine().ToLower();

            bool goed = false;

            if (keuze == "killer zoeken")
            {
                Console.WriteLine("Je hoort iets achter je...");
                Console.WriteLine("De killer zit ergens in het huis.");
                goed = true;
            }
            else if (kamer == "keuken")
            {
                if (keuze == "gang" || keuze == "woonkamer" || keuze == "tuin")
                {
                    kamer = keuze;
                    goed = true;
                }
            }
            else if (kamer == "gang")
            {
                if (keuze == "keuken" || keuze == "trap")
                {
                    kamer = keuze;
                    goed = true;
                }
                else if (keuze == "wc")
                {
                    Console.WriteLine("OH NEE DE KILLER!");
                    Console.WriteLine("Je bent gepakt en dood gegaan.");
                    spelen = false;
                    goed = true;
                }
            }
            else if (kamer == "woonkamer")
            {
                if (keuze == "keuken" || keuze == "trap")
                {
                    kamer = keuze;
                    goed = true;
                }
            }
            else if (kamer == "tuin")
            {
                if (keuze == "keuken" || keuze == "schuur")
                {
                    kamer = keuze;
                    goed = true;
                }
            }
            else if (kamer == "trap")
            {
                if (keuze == "gang" || keuze == "woonkamer")
                {
                    kamer = keuze;
                    goed = true;
                }
                else if (keuze == "zolder")
                {
                    Console.WriteLine("Je hebt de zolder gevonden!");
                    Console.WriteLine("JE HEBT GEWONNEN!");
                    spelen = false;
                    goed = true;
                }
            }
            else if (kamer == "schuur")
            {
                if (keuze == "tuin" || keuze == "gang")
                {
                    kamer = keuze;
                    goed = true;
                }
            }

            if (goed == false)
            {
                Console.WriteLine("Je hebt de verkeerde kamer gekozen!");
                Console.WriteLine("De killer heeft je gevonden.");
                Console.WriteLine("de killer pakt je van achter, JE HEBT VERLOREN!");
                spelen = false;
            }
        }

        Console.WriteLine("");
        Console.WriteLine("Het spel is afgelopen");
        Console.ReadKey();
    }
}