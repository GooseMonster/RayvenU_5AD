using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25_RU_Oefenen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Rayven Uyttersprot
            // 4/12/2026
            // Project Oefenen 

            // Velden
            String _naam = null;
            Byte _leeftijd = 0;
            int _aantalIjsjes = 0;
            const decimal _ijsPrijs = 2.50m;
            decimal _bewerkingAantal = 0;


            // Programma

            try
            {

                //Stap 1: Vraag naam, leeftijd en aantal ijsjes + opslaan
                Console.Write("Geef uw naam: ");
                _naam = Console.ReadLine();

                Console.Write("\nGeef uw leeftijd: ");
                _leeftijd = Byte.Parse(Console.ReadLine());

                Console.Write("\nGeef het aantal ijsjes dat u wilt kopen (2,50 euro per ijsje): ");
                _aantalIjsjes = int.Parse(Console.ReadLine());
            }
            catch
            {
                // Scherm wissen
                Console.Clear();

                // Foutmelding
                Console.WriteLine("Uw heeft iets fout ingegeven.");
                Console.WriteLine("\nDruk op enter om terug te keren");
                Console.ReadKey();
                
            }

            //Stap 2: Wis het scherm
            Console.Clear();

            //Stap 3: Kijk of het aantal geldig is
            if (_aantalIjsjes <= 0)
            {
                //Als het aantal kleiner dan of gelijk aan 0 is:
                //Stap 4: Zeg dat het aantal ongeldig is
                Console.WriteLine("Het aantal ijsjes dat u heeft ingegeven is ongeldig");
                Console.WriteLine("\nDruk op enter om af te sluiten");

                //Stap 5: Wacht op een toets en stop het programma
                Console.ReadKey();
            }
            //Stap 6: Bereken totaal = aantal x 2,50
            //Stap 7: Kijk of het aantal 5 of meer is
            //Als ja:
            //Stap 8: Trek 1 van het totaal af
            //Stap 9: Kijk of de leeftijd kleiner is dan 12 of 65 of meer
            //Als ja:
            //Stap 10: Trek 0,50 van het totaal af
            //Stap 11: Toon het totaal en vraag hoeveel de klant betaalt + opslaan
            //Stap 12: Vergelijk het betaalde bedrag met het totaal
            //Als het betaalde bedrag kleiner is:
            //Stap 13: Toon het tekort(totaal - betaald)
            //Als het betaalde bedrag gelijk is:
            //Stap 14: Zeg exact betaald
            //Anders:
            //Stap 15: Toon het wisselgeld(betaald - totaal)
            //Stap 16: Toon het bestelnummer
            //Stap 17: Verhoog het bestelnummer met 1 en toon het volgende bestelnummer
            //Stap 18: Toon de datum van vandaag
            //Stap 19: Wacht op een toets en sluit af
        }
    }
}
