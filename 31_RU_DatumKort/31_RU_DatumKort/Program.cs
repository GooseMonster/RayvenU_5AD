using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _31_RU_DatumKort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Rayven Uyttersprot
            // 6/12/2026
            // Project DatumKort

            // Velden
            Byte _keuze = 0;
            DateTime _datum = DateTime.Today;
            int _dagen = 0;
            DateTime _nieuweDatum = DateTime.MinValue;

            // Programma

            do
            {
                // Scherm wissen
                Console.Clear();

                //Stap 1: Toon het keuzemenu(1 datum, 2 afsluiten)
                Console.WriteLine("Maak uw keuze uit onderstaand menu");
                Console.WriteLine("\n   1) datum\n   2) afsluiten");

                try
                {
                    //Stap 2: Vraag de keuze + opslaan
                    Console.Write("\nGeef u keuze : ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    // Scherm wissen
                    Console.Clear();

                    //Stap 3:
                    //Als 1:
                    if (_keuze == 1)
                    {
                        try
                        {
                            //Stap 4: Vraag een aantal dagen +opslaan
                            Console.Write("Geef een aantal dagen : ");
                            _dagen = int.Parse(Console.ReadLine());

                            // Scherm wissen
                            Console.Clear();

                            //Stap 5: Haal de datum van vandaag op en toon die voluit
                            Console.WriteLine($"Vandaag zijn we {Convert.ToString(_datum.ToLongDateString())}");

                            //Stap 6: Bereken de nieuwe datum(vandaag plus het aantal dagen)
                            _nieuweDatum = _datum.AddDays(_dagen);

                            //Stap 7: Toon de nieuwe datum in een eigen formaat(dag / maand / jaar)
                            Console.WriteLine($"\nDe nieuwe datum met jou toegevoegde of weggenomen dagen is : {Convert.ToString(_nieuweDatum.ToString("dd/MM/yyyy"))}");

                            //Stap 8: Toon de dag van de week(als getal) en de dag van het jaar van de nieuwe datum
                            Console.WriteLine($"\nDe dag van de week van de nieuwe datum is {Convert.ToInt16(_nieuweDatum.DayOfWeek)}\n\nDe dag van het jaar is {Convert.ToInt16(_nieuweDatum.DayOfYear)}");

                            //Stap 9: Als de maand én het jaar van de nieuwe datum gelijk zijn aan die van vandaag: toon "Dezelfde maand".
                            if (_datum.Month == _nieuweDatum.Month && _datum.Year == _nieuweDatum.Year)
                            {
                                Console.WriteLine("\nDe datum van vandaag en de nieuwe datum liggen in dezelfde maand");
                            }
                            //Anders: toon "Andere maand"
                            else
                            {
                                Console.WriteLine("\nDe datum van vandaag en de nieuwe datum liggen in een andere maand");

                            }
                            //Stap 10: Keer terug naar het menu
                            Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                            Console.ReadKey();
                        }
                        catch
                        {
                            // Scherm wissen
                            Console.Clear();

                            // Foutmelding
                            Console.WriteLine("U gaf geen geldig aantal dagen in.");
                            Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                            Console.ReadKey();
                        }
                    }
                    //Als 2:
                    else if (_keuze == 2)
                    {
                        //Stap 11: Toon een afsluittekst en sluit het programma af
                        Console.WriteLine("Bedankt en tot een volgende keer");
                        Console.WriteLine("\nDruk op enter om het programma af te sluiten");
                        Console.ReadKey();
                    }
                    //Als het iets anders is:
                    else
                    {
                        //Stap 12: Toon een foutmelding
                        Console.WriteLine("U gaf geen geldige keuze in");
                        Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                        Console.ReadKey();
                    }
                }
                //Stap 13: Bij een ongeldige invoer: toon een foutmelding en keer terug naar het menu
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    // Foutmelding
                    Console.WriteLine("U gaf geen geldige keuze in");
                    Console.WriteLine("\nDruk op enter om terug te keren naar het menu");
                    Console.ReadKey();

                }
            }
            //Stap 14: Als niet 2, terug naar stap 1
            while (_keuze != 2);
        }
    }
}
