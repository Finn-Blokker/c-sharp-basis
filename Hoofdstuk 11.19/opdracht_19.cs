namespace Hoofdstuk_11._19;

internal class Program
{
    static void Main(string[] args)
    {
        List<Klant> klanten = Klant.Initialiseer();
        Console.WriteLine("19.1:");
        Klant.Naam_sorted();
        Console.WriteLine("\n19.2");
        Klant.telnr_sorted(0612345);
        Console.WriteLine("\n19.3");
        Klant.Totaal_klanten();
        Console.WriteLine("\n19.4");
        Klant.First_klant();
    }
}