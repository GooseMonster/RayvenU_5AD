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
            decimal _totaalBedrag = 0;
            decimal _betaalBedrag = 0;
            decimal _teKort = 0;
            DateTime _datum = DateTime.Now;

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
            

                //Stap 2: Wis het scherm
                Console.Clear();

                //Stap 3: Kijk of het aantal geldig is
                if (_aantalIjsjes <= 0)
                {
                    //Wis het scherm
                    Console.Clear();

                    //Als het aantal kleiner dan of gelijk aan 0 is:
                    //Stap 4: Zeg dat het aantal ongeldig is
                    Console.WriteLine("Het aantal ijsjes dat u heeft ingegeven is ongeldig");
                    Console.WriteLine("\nDruk op enter om af te sluiten");

                    //Stap 5: Wacht op een toets en stop het programma
                    Console.ReadKey();

                }
                else
                {



                    //Stap 6: Bereken totaal = aantal x 2,50
                    _totaalBedrag = _ijsPrijs * _aantalIjsjes;

                    //Stap 7: Kijk of het aantal 5 of meer is
                    if (_aantalIjsjes >= 5)
                    {
                        //Als ja:
                        //Stap 8: Trek 1 van het totaal af
                        _totaalBedrag-=1;
                    }
                    //Stap 9: Kijk of de leeftijd kleiner is dan 12 of 65 of meer
                    if (_leeftijd < 12 || _leeftijd >= 65)
                    {
                        //Als ja:
                        //Stap 10: Trek 0,50 van het totaal af
                        _totaalBedrag = _totaalBedrag - 0.5m;
                    }

                    //Wis het scherm
                    Console.Clear();

                    //Stap 11: Toon het totaal en vraag hoeveel de klant betaalt + opslaan
                    Console.WriteLine($"Uw totaal bedrag is : {_totaalBedrag.ToString()} euro");
                    Console.Write("\nVoer hier het bedrag in dat u moet betalen : ");
                    _betaalBedrag = decimal.Parse(Console.ReadLine().Replace(".", ","));

                    do
                    {                    //Stap 12: Vergelijk het betaalde bedrag met het totaal
                        if (_betaalBedrag < _totaalBedrag)
                    {
                        //Wis het scherm
                        Console.Clear();

                        //Als het betaalde bedrag kleiner is:
                        //Stap 13: Toon het tekort(totaal - betaald)
                       
                            //Wis het scherm
                            Console.Clear();

                            Console.WriteLine($"U heeft te weinig betaald, u heeft nog {_totaalBedrag - _betaalBedrag} euro te betalen.");
                            Console.Write("\nGeef hier de rest van het te betalen bedrag in: ");
                            _teKort = decimal.Parse(Console.ReadLine().Replace(".", ","));

                            _betaalBedrag = _teKort + _betaalBedrag;
                       



                    }

                    else if (_betaalBedrag == _totaalBedrag || _betaalBedrag + _teKort == _totaalBedrag)
                    {
                        //Wis het scherm
                        Console.Clear();

                        //Als het betaalde bedrag gelijk is:
                        //Stap 14: Zeg exact betaald
                        Console.WriteLine("U heeft het exacte bedrag betaald, dankuwel!");

                        //Wis het scherm
                        Console.Clear();
                    }
                    else
                    {
                        //Wis het scherm
                        Console.Clear();

                        //Anders:
                        //Stap 15: Toon het wisselgeld(betaald - totaal)
                        Console.WriteLine($"Uw wissel geld is:{_betaalBedrag - _totaalBedrag} ");

                        //Wis het scherm
                        Console.Clear();
                    }

                    }
                    while (_betaalBedrag < _totaalBedrag) ;

                    //Stap 16: Toon de datum van vandaag
                    Random rdm = new Random();
                    int bestelNummer = rdm.Next(1, 501);
                    Console.WriteLine($"Bedankt voor uw aankoop. \nHier is uw bestellings info:");
                    Console.WriteLine($"\n    Bestellingsnummer : {bestelNummer}\n    Naam : {_naam}\n    Leeftijd : {_leeftijd}\n    Betaald Bedrag : {_betaalBedrag}\n    Datum en tijd van aankoop : {_datum}");

                    //Stap 17: Wacht op een toets en sluit af
                    Console.WriteLine("\nDruk op enter om af te sluiten.");
                    Console.ReadKey();
                }
            }
            catch
            {
                // Scherm wissen
                Console.Clear();

                // Foutmelding
                Console.WriteLine("Uw heeft iets fout ingegeven.");
                Console.WriteLine("\nDruk op enter om af te sluiten");
                Console.ReadKey();

            }
        }
    }
}
