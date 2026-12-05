using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _28_RU_MiniTafels
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Rayven Uyttersprot
            // 5/12/2026
            // Project MiniTafels

            // Velden
            Byte _keuze = 0;
            int _getal = 0;
            int _som = 0;
            String _woord = null;

            // Programma

            do
            {
                // Scherm wissen
                Console.Clear();

                //Stap 1: Toon het keuzemenu(1 maaltafel, 2 woord bekijken, 3 afsluiten)
                Console.WriteLine("Maak een keuze uit het onderstaand menu");
                Console.WriteLine("\n   1) maaltafel\n   2) woord bekijken\n   3) afsluiten");

                try
                {
                    //Stap 2: Vraag de keuze + opslaan 
                    Console.Write("\nUw keuze : ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    Console.WriteLine("\nDruk op enter om verder te gaan");
                    Console.ReadKey();
                    Console.Clear();

                    //Stap 3:
                    //Als 1:
                    if (_keuze == 1)
                    {

                        try
                        {
                            
                            
                            //Stap 4: Vraag een geheel getal +opslaan
                            Console.Write("Geef een geheel getal : ");
                            _getal = int.Parse(Console.ReadLine());

                            // Scherm wissen
                            Console.Clear();

                            //Stap 5: Zet de som op 0
                            _som = 0;

                            //Stap 6: Herhaal voor 1 tot en met 5:
                            for (int i = 1; i <= 5; i++)
                            {
                                //Stap 7: Bereken en toon de rij van de maaltafel
                                Console.WriteLine($" {i} x {_getal} = {i * _getal} ");

                                //Stap 8: Tel de uitkomst bij de som
                                _som += i * _getal;

                            }

                            //Stap 9: Toon de som
                            Console.WriteLine($"\nDe som van alle maaltafels is {_som}");

                            //Stap 10: Keer terug naar het menu
                            Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                            Console.ReadKey();
                            
                            
                        }
                        catch
                        {
                            // Scherm wissen
                            Console.Clear();

                            // Foutmelding
                            Console.WriteLine("Er werd geen geldig getal ingegeven");

                            Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                            Console.ReadKey();
                            Console.Clear();
                        }
                    }
                    // Als 2:
                    else if (_keuze == 2)
                    {
                        try
                        {
                            do
                            {
                                // Scherm wissen
                                Console.Clear();

                                //Stap 11: Vraag een woord + opslaan
                                Console.Write("Geef een willekeurig woord : ");
                                _woord = Console.ReadLine();

                                Console.WriteLine("\nDruk op enter om verder te gaan");
                                Console.ReadKey();
                                Console.Clear();

                                //Stap 12: Verwijder de spaties voor en achter het woord
                                _woord = _woord.Trim();
                            
                                //Stap 13: Als het woord korter is dan 3 letters: toon dat het te kort is.
                                if (_woord.Length < 3)
                                {
                                    Console.WriteLine("Het woord dat u heeft ingegeven is te kort");

                                
                                    Console.WriteLine("\nDruk op enter om het opnieuw te proberen");
                                    Console.ReadKey();

                                }
                            
                                //Anders: toon het aantal letters en het woord in hoofdletters
                                else
                                {
                                    Console.WriteLine($"Het ingegeven woord bevat {_woord.Length} letters");
                                    Console.WriteLine($"\nDit is het ingegeven woord in hoofdletters : {_woord.ToUpper()}");


                                    //Stap 14: Keer terug naar het menu
                                    Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                                    Console.ReadKey();
                                }
                                }
                            while (_woord.Length < 3);
                        }
                        catch
                        {
                            // Scherm wissen
                            Console.Clear();

                            // Foutmelding
                            Console.WriteLine("Er werd geen geldig woord ingegeven");

                            Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                            Console.ReadKey();
                            Console.Clear();
                        }
                    }
                    //Als 3:
                    else if (_keuze == 3)
                    {
                        //Stap 15: Toon een afsluittekst en sluit het programma af
                        Console.WriteLine("Bedankt en hopelijk tot een volgende keer");

                        Console.WriteLine("\nDruk op enter om het programma af te sluiten");
                        Console.ReadKey();

                    }
                    //Als het iets anders is:
                    else
                    {
                        //Stap 16: Toon een foutmelding
                        Console.WriteLine("Er is geen geldige keuze ingegeven");

                        Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                        Console.ReadKey();

                    }
                }
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    //Stap 17: Bij een ongeldige invoer: toon een foutmelding en keer terug naar het menu
                    Console.WriteLine("Er is geen geldige keuze ingegeven");

                    Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                    Console.ReadKey();

                }

                
            }
            while (_keuze != 3);
        }
    }
}
