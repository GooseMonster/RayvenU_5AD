using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _30_RU_ForOefen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Rayven Uyttersprot
            // 6/12/2026
            // Project ForOefen

            // Velden
            Byte _keuze = 0;
            int _geheelGetal = 0;
            int _som = 0;
            // Programma

            do
            {
                // Scherm wissen
                Console.Clear();

                //Stap 1: Toon het keuzemenu(1 for-lus, 2 afsluiten)
                Console.WriteLine("Maak uw keuze uit onderstaand menu");
                Console.WriteLine("\n   1) For lus\n   2) afsluiten");

                try
                {
                    //Stap 2: Vraag de keuze + opslaan
                    Console.Write("\nU keuze : ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    // Scherm wissen
                    Console.Clear();

                    //Stap 3:
                    //Als 1:
                    if (_keuze == 1)
                    {
                        try
                        {
                            //Stap 4: Vraag een geheel getal van 1 tot en met 10 + opslaan
                            Console.WriteLine("Geef een getal van 1 tot en met 10");
                            Console.Write("Het getal : ");
                            _geheelGetal = int.Parse(Console.ReadLine());

                            // Scherm wissen
                            Console.Clear();

                            //Stap 5: Als het getal kleiner is dan 1 of groter dan 10: toon een foutmelding en keer terug naar het menu.
                            if (_geheelGetal < 1 || _geheelGetal > 10)
                            {
                                // Scherm wissen
                                Console.Clear();

                                // Foutmelding
                                Console.WriteLine("U getal was groter dan 10 of kleiner dan 1");
                                Console.WriteLine("Druk op enter om terug te gaan naar het menu ");
                                Console.ReadKey();
                            }
                            else
                            {
                                //Anders:

                                //Stap 6: Zet de som op 0
                                _som = 0;


                                //Stap 7: Herhaal van 1 tot en met het ingegeven getal:
                                for (int i = 1; i <= _geheelGetal; i++)
                                {
                                    

                                    //Stap 8: Gooi een dobbelsteen(een willekeurig getal van 1 tot en met 6)
                                    Random rdm = new Random();
                                    Byte Dobbelsteen = Convert.ToByte(rdm.Next(1, 7));

                                    //Stap 9: Toon het volgnummer en de worp
                                    Console.WriteLine($"De dobbelsteen gooit {Convert.ToString(Dobbelsteen)}");
                                    Console.WriteLine($"Dit is Worp {Convert.ToString(i)}");

                                    //Stap 10: Tel de worp bij de som
                                    _som += Dobbelsteen;

                                    // Scherm wissen
                                    Console.WriteLine("\nDruk op enter om opnieuw te werpen");
                                    Console.ReadKey();
                                    Console.Clear();
                                }

                                //Stap 11: Toon de som
                                Console.WriteLine($"De som van alle worpen is {Convert.ToString(_som)}");

                                //Stap 12: Keer terug naar het menu
                               
                                Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                                Console.ReadKey();
                            }
                        }
                        catch
                        {
                            // Scherm wissen
                            Console.Clear();

                            // Foutmelding
                            Console.WriteLine("U gaf geen geldig getal in.");
                            Console.WriteLine("Druk op enter om terug te gaan naar het menu ");
                            Console.ReadKey();

                        }
                    }
                    //Als 2:
                    else if (_keuze == 2)
                    {

                        //Stap 13: Toon een afsluittekst en sluit het programma af
                        Console.WriteLine("Bedankt en tot een volgende keer");
                        Console.WriteLine("\nDruk op enter om het programma af te sluiten");
                        Console.ReadKey();
                    }
                    //Als het iets anders is:
                    else
                    {
                        //Stap 14: Toon een foutmelding
                        Console.WriteLine("U gaf geen geldige keuze in");
                        Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                        Console.ReadKey();
                    }
                }
                catch
                {

                    // Scherm wissen
                    Console.Clear();

                    //Stap 15: Bij een ongeldige invoer: toon een foutmelding en keer terug naar het menu

                    Console.WriteLine("U gaf geen juiste waarde in");
                    Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                    Console.ReadKey();

                }
            }
            //Stap 16: Als niet 2, terug naar stap 1
            while (_keuze != 2);
        }
    }
}
