namespace Hoofdstuk_11._19
{
    internal class Klant
    {
        private int id;
        private string naam;
        private int telefoonnummer;

        public Klant(int id, string naam, int telefoonnummer)
        {
            this.id = id;
            this.naam = naam;
            this.telefoonnummer = telefoonnummer;
        }

        public static List<Klant> Initialiseer()
        {
            List<Klant> klanten = new List<Klant>();
            klanten.Add(new Klant(1, "Marijke", 0612345));
            klanten.Add(new Klant(2, "Jan", 0612345677));
            klanten.Add(new Klant(3, "Tim", 0612345666));
            klanten.Add(new Klant(4, "Matt", 0612345555));
            klanten.Add(new Klant(5, "Jeff", 0612344444));
            
            return klanten;
        }
        
        public void ToonGegevens()
        {
            Console.WriteLine($"Klant ID: {id}");
            Console.WriteLine($"Naam: {naam}");
            Console.WriteLine($"Telefoonnummer: {telefoonnummer}");
        }

        public static void Naam_sorted()
        {
            List<Klant> klanten = Klant.Initialiseer();
            var gesorteerd = klanten.OrderBy(k => k.naam);

            foreach (Klant klant in gesorteerd)
            {
                Console.WriteLine(klant.naam);
            }
        }

        public static void First_klant()
        {
            List<Klant> klanten = Klant.Initialiseer();
            var gesorteerd = klanten.OrderBy(k => k.naam);
            
            string eersteNaam = gesorteerd.First().naam;

            Console.WriteLine(eersteNaam);
        }

        public static void Totaal_klanten()
        {
            List<Klant> klanten = Klant.Initialiseer();
            int i = 0;
            foreach (Klant klant in klanten)
            {
                i += 1;
            }

            Console.WriteLine($"totaal: {i}");
        }

        public static void telnr_sorted(int begin)
        {
            List<Klant> klanten = Initialiseer();

            string str_begin = begin.ToString();
            
            var gefilterd = klanten.Where(k => 
                k.telefoonnummer.ToString().StartsWith(str_begin));

            foreach (Klant klant in gefilterd)
            {
                klant.ToonGegevens();
                Console.WriteLine();
                
            }
        }
    }
}