using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Welkom bij Tips voor het weer!");
        Console.WriteLine("");
        Console.WriteLine("Wat voor weer is het?");
        Console.WriteLine("- zonnig");
        Console.WriteLine("- regen");
        Console.WriteLine("- bewolkt");
        string weer = Console.ReadLine().ToLower();

        Console.WriteLine("Hoeveel graden is het?");
        string invoer = Console.ReadLine();

        int temperatuur;

        if (int.TryParse(invoer, out temperatuur))
        {
            if (weer == "zonnig")
            {
                if (temperatuur >= 30)
                {
                    Console.WriteLine("Zo! ga lekker een ijsje halen en zwemmen");
                }
                if (temperatuur >= 20)
                {
                    Console.WriteLine("Je hebt geen jas nodig vandaag, geniet lekker van de zon!");
                }
                else if (temperatuur >= 10)
                {
                    Console.WriteLine("Je hebt echt wel een jas nodig vandaag.. Maar zonnebrand kan alsnog verstandig zijn!");
                }
                else
                {
                    Console.WriteLine("Het is zonnig maar echt koud, trek een dikke jas en een muts aan!");
                }
            }
            else if (weer == "regen")
            {
                if (temperatuur >= 15)
                {
                    Console.WriteLine("Het regent maar het is wel warm, een paraplu is genoeg!");
                }
                else
                {
                    Console.WriteLine("Pak je regenjas en paraplu, het is nat en koud vandaag!");
                }
            }
            else if (weer == "bewolkt")
            {
                if (temperatuur >= 20)
                {
                    Console.WriteLine("Bewolkt maar warm, een t-shirt is prima vandaag!");
                }
                else if (temperatuur >= 10)
                {
                    Console.WriteLine("Neem een vestje mee, want het kan fris worden.");
                }
                else
                {
                    Console.WriteLine("Bewolkt en koud, doe een warme jas aan!");
                }
            }
            else
            {
                Console.WriteLine("Dat weer ken ik niet, kies zonnig, regen of bewolkt!");
            }
        }
        else
        {
            Console.WriteLine("Dat is geen nummer! Start het programma opnieuw en vul een getal in.");
        }

        Console.ReadLine();
    }
}