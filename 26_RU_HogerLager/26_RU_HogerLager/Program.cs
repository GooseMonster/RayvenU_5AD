using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _26_RU_HogerLager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Rayven Uyttersprot
            // 5/12/2026
            // Project HogerLager

            // Velden
            Byte _keuze = 0;
            Byte _gok = 0;
            

            // Programma

            do
            {
                // Scherm wissen
                Console.Clear();

                //Stap 1: keuze menu maken: 1) raden  2) afsluiten)
                Console.WriteLine("Welkom, maak uw keuze uit het onderstaand menu.");
                Console.WriteLine("\n   1) HogerLager Spel\n   2) Afsluiten");
                try
                {
                    //Stap 2: Vraag keuze +opslaan
                    Console.Write("\nUw keuze:");
                    _keuze = Byte.Parse(Console.ReadLine());

                    // Scherm wissen
                    Console.Clear();


                    //Stap 3: maak een random getal
                    Random rdm = new Random();
                    Byte getal = Convert.ToByte(rdm.Next(0, 101));


                    //Stap 4: 
                    //Als 1 : laat de gebruiker een gok doen
                    if (_keuze == 1)
                    {
                        _gok = 101;

                        do
                        {
                            try
                            {
                                // Scherm wissen
                                Console.Clear();


                                Console.Write("Doe een gok naar het getal:");
                                _gok = Byte.Parse(Console.ReadLine());


                                //Stap 5:
                                //Als getal hoger: Zeg dat het te raden getal hoger is
                                if (_gok < getal)
                                {
                                    // Scherm wissen
                                    Console.Clear();


                                    Console.WriteLine("Het te raden getal ligt hoger");
                                    Console.WriteLine("\nDruk op enter om het opnieuw te proberen");
                                    Console.ReadKey();

                                }
                                //Als getal lager: Zeg dat het te raden getal lager is
                                else if (_gok > getal)
                                {
                                    // Scherm wissen
                                    Console.Clear();


                                    Console.WriteLine("Het te raden getal ligt lager");
                                    Console.WriteLine("\nDruk op enter om het opnieuw te proberen");
                                    Console.ReadKey();

                                }
                            }
                            catch
                            {
                                // Scherm wissen
                                Console.Clear();

                                Console.WriteLine("U gaf geen geldig getal in als gok");
                                Console.WriteLine("\nDruk op enter om het opnieuw te proberen");
                                Console.ReadKey();
                            }
                        }
                        while (_gok != getal);

                        // Scherm wissen
                        Console.Clear();

                        //Stap 6: Zeg dat het getal gevonden is

                        Console.WriteLine("U heeft het getal gevonden");
                        Console.WriteLine($"Het te raden getal was {getal}");

                        //Stap 7: Keer terug naar het menu
                        Console.WriteLine("\nDruk op enter om terug te keren naar het menu.");
                        Console.ReadKey();
                    }
                    else if (_keuze == 2)
                    {
                        // Scherm wissen
                        Console.Clear();

                        Console.WriteLine("Bedankt en tot een volgende keer");
                        Console.WriteLine("\nDruk op enter om af te sluiten");
                        Console.ReadKey();
                        

                    }
                    else
                    {
                        Console.WriteLine("U gaf geen geldige keuze in");
                        Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                        Console.ReadKey();

                    }
                    
                }
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    Console.WriteLine("U heeft iets fout ingegeven.");
                    Console.WriteLine("\nDruk op enter om terug te keren naar het menu.");
                    Console.ReadKey();
                }
                //Stap 8: 
            }
            //Als 2: Sluit het programma af
            while (_keuze != 2);

        }
    }
}
