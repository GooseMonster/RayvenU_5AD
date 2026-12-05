using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27_RU_Kassa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Rayven Uyttersprot
            // 5/12/2026
            // Project Kassa

            // Velden
            Byte _keuze = 0;
            Decimal _prijs = 0;
            int _aantal = 0;
            Decimal _totaal = 0;
            Decimal _korting = 0;
            Decimal _nieuwTotaal = 0;
            

            // Programma
            do
            {
                // Scherm wissen
                Console.Clear();

                //Stap 1: Toon het keuzemenu(1 prijs berekenen, 2 afsluiten)
                Console.WriteLine("Maak uw keuze uit het onderstaand menu.");
                Console.WriteLine("\n   1) prijs berekenen\n   2) afsluiten");
                try
                {
                    //Stap 2: Vraag de keuze + opslaan
                    Console.Write("\nUw keuze : ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    // Scherm wissen
                    Console.Clear();

                    //Stap 3:
                    //Als 1:
                    if (_keuze == 1)
                    {
                        try
                        {
                            // Scherm wissen
                            Console.Clear();

                            //Stap 4: Vraag de prijs + opslaan
                            Console.Write("Geef de prijs per eenheid van het product : ");
                            _prijs = decimal.Parse(Console.ReadLine().Replace(".", ","));




                            // Scherm wissen
                            Console.Clear();

                            //Stap 5: Vraag het aantal + opslaan
                            Console.Write("Geef het aantal van het product : ");
                            _aantal = int.Parse(Console.ReadLine());


                            // Scherm wissen
                            Console.Clear();

                            //Stap 6: Bereken het totaal(prijs maal aantal)
                            _totaal = _prijs * _aantal;


                            //Stap 7: Als het totaal 50 of meer is: bereken de korting(10 % van het totaal).Anders: de korting is 0
                            if (_totaal >= 50)
                            {
                                _korting = _totaal / 10;


                            }
                            else
                            {
                                _korting = 0;

                            }

                            //Stap 8: Bereken het te betalen bedrag(totaal min korting)

                            _nieuwTotaal = _totaal - _korting;
                            
                            //Stap 9: Toon het totaal, de korting en het te betalen bedrag, afgerond op 2 cijfers na de komma
                            Console.WriteLine($"Het totaal is {Math.Round(_totaal, 2)} euro\nDe korting is {Math.Round(_korting, 2)} euro\nHet te betalen bedrag is {Math.Round(_nieuwTotaal,2)} euro");

                            //Stap 10: Keer terug naar het menu
                            Console.WriteLine("\nDruk op een toets om terug te keren naar het menu.");
                            Console.ReadKey();
                        }
                        catch
                        {
                            // Scherm wissen
                            Console.Clear();

                            Console.WriteLine("U heeft geen geldig getal ingegeven.");
                            Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                            Console.ReadKey();

                        }
                    }
                    //Als 2:
                    else if (_keuze == 2)
                    {
                        // Scherm wissen
                        Console.Clear();

                        //Stap 11: Toon een afsluittekst en sluit het programma af
                        Console.WriteLine("Bedankt en tot een volgende keer.");
                        Console.WriteLine("\nDruk op enter om af te sluiten");
                        Console.ReadKey();
                    }
                    //Als het iets anders is:
                    else
                    {
                        // Scherm wissen
                        Console.Clear();

                        //Stap 12: Bij een ongeldige invoer: toon een foutmelding en keer terug naar het menu
                        Console.WriteLine("Uw gaf geen geldige keuze in.");
                        Console.WriteLine("\nDruk op enter om terug te keren naar het menu.");
                        Console.ReadKey();
                    }
                }
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    Console.WriteLine("Uw gaf geen geldige keuze in.");
                    Console.WriteLine("\nDruk op enter om terug te keren naar het menu.");
                    Console.ReadKey();

                }
            }
            while (_keuze != 2);
        }
    }
}
