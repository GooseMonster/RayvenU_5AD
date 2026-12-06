using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _29_RU_Compleet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Rayven Uyttersprot
            // 6/12/2026
            // Project Compleet

            // Velden
            Byte _keuze = 0;
            uint _aantalKeer = 0;
            int _berekeningen = 5;
            double _getal1 = 0;
            double _getal2 = 0;

            // Programma

            do
            {
                // Scherm wissen
                Console.Clear();

                //Stap 1: Toon het hoofdmenu(1 rekenen, 2 dobbelstenen, 3 datum en tijd, 4 afsluiten)
                Console.WriteLine("maak uw keuze uit onderstaand menu");
                Console.WriteLine("\n   1) rekenen\n   2) dobbelstenen\n   3) datum en tijd\n   4) afsluiten");

                try
                {
                    //Stap 2: Vraag de keuze + opslaan
                    Console.Write("\nUw keuze : ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    // Scherm wissen
                    Console.Clear();

                    //Stap 3: Als de keuze 1 tot en met 3 is: verhoog de teller "aantal keer gebruikt" met 1
                    if (_keuze == 1 || _keuze == 2 || _keuze == 3)
                    {
                        _aantalKeer++;


                        //Als 1(rekenen):
                        if (_keuze == 1)
                        {
                            //Stap 4: Als er geen berekeningen meer over zijn: toon dat en keer terug naar het menu. Anders:

                            if (_berekeningen > 0)
                            {

                                try
                                {
                                    //Stap 5: Vraag twee gehele getallen +opslaan
                                    Console.WriteLine("Geef mij twee gehele getallen");
                                    Console.Write("Getal 1 : ");
                                    _getal1 = double.Parse(Console.ReadLine());
                                    Console.Write("Getal 2 : ");
                                    _getal2 = double.Parse(Console.ReadLine());

                                    // Scherm wissen
                                    Console.Clear();

                                    //Stap 6: Toon de som, het verschil en het product
                                    Console.WriteLine($"De som van de twee getallen is : {Convert.ToString(_getal1 + _getal2)}\nHet verschil van de twee getallen is : {Convert.ToString(_getal1 - _getal2)}\nHet product van de twee getallen is : {Convert.ToString(_getal1 * _getal2)} ");

                                    // Scherm wissen
                                    Console.WriteLine("\nDruk op enter om verder te gaan");
                                    Console.ReadKey();
                                    Console.Clear();

                                    if (_getal2 != 0)
                                    {
                                        //Stap 7: Als het tweede getal niet 0 is: toon het gehele deel van de deling, de rest en de deling afgerond op 2 cijfers.
                                        Console.WriteLine($"Het gehele deel van de deling is : {Convert.ToString(Math.Floor(_getal1 / _getal2))}\nDe rest is : {Convert.ToString(_getal1 % _getal2)}\nDe deling afgerond op 2 cijfers is : {Convert.ToString(Math.Round(_getal1 / _getal2, 2))}");

                                        // Scherm wissen
                                        Console.WriteLine("\nDruk op enter om verder te gaan");
                                        Console.ReadKey();
                                        Console.Clear();
                                    }
                                    //Anders: toon dat delen door 0 niet kan
                                    else
                                    {
                                        // Scherm wissen
                                        Console.Clear();

                                        Console.WriteLine("Je kan niet delen door 0");

                                        // Scherm wissen
                                        Console.WriteLine("\nDruk op enter om terug te keren");
                                        Console.ReadKey();
                                        Console.Clear();
                                    }
                                    //Stap 8: Toon het grootste en het kleinste getal
                                    Console.WriteLine($"Het grootste getal van de twee is {Math.Max(_getal1, _getal2)}");

                                    //Stap 9: Toon het kwadraat van het eerste getal
                                    Console.WriteLine($"Het kwadraat van het eerste getal is {Math.Pow(_getal1, 2)}");

                                    //Stap 10: Als het eerste getal 0 of groter is: toon de vierkantswortel afgerond op 1 cijfer na de komma.
                                    if (_getal1 >= 0)
                                    {
                                        Console.WriteLine($"De vierkantswortel van het eerste getal is : {Convert.ToString(Math.Round(Math.Sqrt(_getal1), 1))}");
                                    }
                                    //Anders: toon de absolute waarde en het teken
                                    else
                                    {
                                        Console.WriteLine($"De absolute waarde van het eerste getal is : {Convert.ToString(Math.Abs(_getal1))} en het teken van het eerste getal is {Convert.ToString(Math.Sign(_getal1))}");
                                    }
                                    //Stap 11: Verlaag het aantal beschikbare berekeningen met 1 en toon hoeveel er nog over zijn
                                    _berekeningen--;

                                    Console.WriteLine($"\nU heeft nog {Convert.ToString(_berekeningen)} berekeningen over ");

                                    //Stap 12: Keer terug naar het menu

                                    
                                    Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                                    Console.ReadKey();
                                    


                                }
                                catch
                                {
                                    // Foutmelding
                                }
                            }
                            else
                            {
                                // Scherm wissen
                                Console.Clear();

                                Console.WriteLine("U berekeningen zijn op, herstart het programma om opnieuw 5 berekeningen te krijgen");

                                // Scherm wissen
                                Console.WriteLine("\nDruk op enter om terug te keren");
                                Console.ReadKey();
                               
                            }

                            
                        }
                        //Als 2(dobbelstenen):
                        else if (_keuze == 2)
                        {
                            //Stap 13: Vraag het aantal worpen +opslaan
                            //Stap 14: Als het aantal kleiner is dan 1 of groter dan 20: toon een foutmelding en keer terug naar het menu.Anders:
                            //Stap 15: Zet de som op 0, de hoogste worp op 0, de laagste worp op 7, het aantal zessen op 0 en "zes gegooid" op onwaar
                            //Stap 16: Herhaal voor elke worp:
                            //Stap 17: Gooi een dobbelsteen(1 tot en met 6)
                            //Stap 18: Toon de worp
                            //Stap 19: Tel de worp bij de som
                            //Stap 20: Bewaar de hoogste en de laagste worp
                            //Stap 21: Als de worp 6 is: verhoog het aantal zessen met 1 en zet "zes gegooid" op waar
                            //Stap 22: Toon de som, de hoogste en de laagste worp
                            //Stap 23: Toon het gemiddelde afgerond op 2 cijfers, naar boven en naar beneden
                            //Stap 24: Als er een 6 gegooid werd: toon hoeveel keer.Anders: toon dat er geen 6 gegooid werd
                            //Stap 25: Bereken en toon de totale kost(aantal worpen maal 0,50 euro), afgerond op 2 cijfers
                            //Stap 26: Keer terug naar het menu
                        }
                        //Als 3(datum en tijd):
                        else if (_keuze == 3)
                        {
                            //Stap 27: Toon het submenu(1 vandaag bekijken, 2 datum verschuiven, 3 terug naar het hoofdmenu)
                            //Stap 28: Vraag de subkeuze + opslaan
                            //Als subkeuze 1(vandaag bekijken):
                            //Stap 29: Haal de datum en tijd van nu op
                            //Stap 30: Toon de datum voluit en kort, en de tijd zonder seconden
                            //Stap 31: Toon de dag, de maand en het jaar apart
                            //Stap 32: Toon de dag van de week(als getal) en de dag van het jaar
                            //Stap 33: Als het uur kleiner is dan 12: toon "Goeiemorgen".Anders als het uur kleiner is dan 18: toon "Goeiemiddag".Anders: toon "Goeienavond"
                            //Stap 34: Keer terug naar het submenu
                            //Als subkeuze 2(datum verschuiven):
                            //Stap 35: Vraag een aantal dagen +opslaan
                            //Stap 36: Bereken de nieuwe datum(nu plus het aantal dagen)
                            //Stap 37: Toon de nieuwe datum voluit en in een eigen formaat
                            //Stap 38: Toon nu plus 36 uur
                            //Stap 39: Toon het verschil in dagen tussen de nieuwe datum en vandaag
                            //Stap 40: Als het jaar van de nieuwe datum niet gelijk is aan het huidige jaar: toon dat het een ander jaar is.Anders: toon dat het hetzelfde jaar is
                            //Stap 41: Keer terug naar het submenu
                            //Als subkeuze 3:
                            //Stap 42: Keer terug naar het hoofdmenu
                            //Als het iets anders is:
                            //Stap 43: Toon een foutmelding
                            //Stap 44: Herhaal het submenu tot de gebruiker 3 kiest
                        }
                        //Als 4(afsluiten):
                        else if (_keuze == 4)
                        {
                            //Stap 45: Toon een afsluittekst en hoeveel keer het hoofdmenu gebruikt werd
                        }
                        //Als het iets anders is:
                        else
                        {
                            //Stap 46: Toon een foutmelding
                        }
                    }
                }
                //Stap 47: Bij een ongeldige invoer: toon een foutmelding en keer terug naar het menu
                catch
                {


                }


                
                
            }
            //Stap 48: Als niet 4, terug naar stap 1
            while (_keuze != 4);
            
        }
    }
}
