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

decimal bedrag_BTW = BerekenBTW(bedrag_excl, korting);

decimal bedrag_totaal = BerekenTotaal(bedrag_excl, bedrag_BTW);


static decimal BerekenSubtotaal(decimal prijs_per_stuk, int aantal)
{
    return prijs_per_stuk * aantal;
}

static decimal Berekenkorting(decimal korting, decimal subtotaal)
{
    if (subtotaal >= 100)
    {
        korting = subtotaal * 0.10m;
    }
    else if (subtotaal >= 50)
    {
        korting = subtotaal * 0.05m;
    }

    return korting;
}

static decimal BerekenBTW(decimal bedrag_excl, decimal korting)
{
    return bedrag_excl * 0.21m;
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
