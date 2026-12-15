const int korting_boven_honderd = 100;
const int korting_boven_vijftig = 100;
const double korting_percentage_vijftig = 0.05;
const double korting_percentage_honderd = 0.10;
const double btw_percentage = 0.21;

Console.WriteLine("=== Kassa ===");

Console.Write("Productnaam: ");
string productnaam = Console.ReadLine() ?? "";

Console.Write("Prijs per stuk: ");
decimal prijs_per_stuk = decimal.Parse(Console.ReadLine() ?? "");

Console.Write("Aantal: ");
int aantal = int.Parse(Console.ReadLine() ?? "");

decimal subtotaal = BerekenSubtotaal(prijs_per_stuk, aantal);
decimal korting = Berekenkorting(0, subtotaal);

decimal bedrag_excl = subtotaal - korting;

decimal bedrag_BTW = BerekenBTW(bedrag_excl);

decimal bedrag_totaal = BerekenTotaal(bedrag_excl, bedrag_BTW);


static decimal BerekenSubtotaal(decimal prijs_per_stuk, int aantal)
{
    return prijs_per_stuk * aantal;
}

static decimal Berekenkorting(decimal korting, decimal subtotaal)
{
    if (subtotaal >= korting_boven_honderd)
    {
        korting = subtotaal * Convert.ToDecimal(korting_percentage_honderd);
    }
    else if (subtotaal >= korting_boven_vijftig)
    {
        korting = subtotaal * Convert.ToDecimal(korting_percentage_vijftig);
    }

    return korting;
}

static decimal BerekenBTW(decimal bedrag_excl)
{
    return bedrag_excl * Convert.ToDecimal(btw_percentage);
}

static decimal BerekenTotaal(decimal bedrag_excl, decimal bedrag_BTW)
{
   return bedrag_excl + bedrag_BTW;
}

ToonKassabon(productnaam, prijs_per_stuk, aantal, subtotaal, korting, bedrag_BTW, bedrag_totaal);

static void ToonKassabon(string productnaam, decimal prijs_per_stuk, int aantal, decimal subtotaal, decimal korting, decimal bedrag_BTW, decimal bedrag_totaal)
{
    Console.WriteLine();
    Console.WriteLine("==========================");
    Console.WriteLine("         KASSABON");
    Console.WriteLine("==========================");
    Console.WriteLine("Product: " + productnaam);
    Console.WriteLine("Prijs per stuk: " + prijs_per_stuk.ToString("C"));
    Console.WriteLine("Aantal: " + aantal);
    Console.WriteLine("Subtotaal: " + subtotaal.ToString("C"));
    Console.WriteLine("Korting: " + korting.ToString("C"));
    Console.WriteLine("BTW: " + bedrag_BTW.ToString("C"));
    Console.WriteLine("--------------------------");
    Console.WriteLine("Te betalen: " + bedrag_totaal.ToString("C"));
    Console.WriteLine("==========================");
}
