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

                    //Stap 3:
                    //Als 1:
                    if (_keuze == 1)
                    {
                        //Stap 4: Vraag een geheel getal van 1 tot en met 10 + opslaan
                        Console.WriteLine("Geef een getal van 1 tot en met 10");
                        Console.Write("Het getal : ");
                        _geheelGetal = int.Parse(Console.ReadLine());

                        //Stap 5: Als het getal kleiner is dan 1 of groter dan 10: toon een foutmelding en keer terug naar het menu.
                        if (_geheelGetal < 1 || _geheelGetal > 10)
                        {
                            // Foutmelding
                        }
                        else
                        {
                            //Anders:
                            //Stap 6: Zet de som op 0
                            //Stap 7: Herhaal van 1 tot en met het ingegeven getal:
                            //Stap 8: Gooi een dobbelsteen(een willekeurig getal van 1 tot en met 6)
                            //Stap 9: Toon het volgnummer en de worp
                            //Stap 10: Tel de worp bij de som
                            //Stap 11: Toon de som
                            //Stap 12: Keer terug naar het menu
                        }
                    }
                    //Als 2:
                    else if (_keuze == 2)
                    {
                        //Stap 13: Toon een afsluittekst en sluit het programma af
                    }
                    //Als het iets anders is:
                    else
                    {
                        //Stap 14: Toon een foutmelding
                    }
                }
                catch
                {
                    //Stap 15: Bij een ongeldige invoer: toon een foutmelding en keer terug naar het menu

                }
            }
            //Stap 16: Als niet 2, terug naar stap 1
            while (_keuze != 2);
        }
    }
}
