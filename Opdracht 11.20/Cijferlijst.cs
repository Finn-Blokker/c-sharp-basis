using Hoofdstuk_11._19;

namespace Cijferlijst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cijfers cijfers = new Cijfers();

            Console.WriteLine("Voer cijfers in tussen 1.0 en 10.0.\n Type 'stop' om te stoppen");

            while (true)
            {
                Console.Write("Voer een cijfer in: ");
                string invoer = Console.ReadLine();
                if (invoer.ToLower() == "stop")
                {
                    break;
                }
                if (double.TryParse(invoer, out double cijfer)
                    && cijfer >= 1.0 && cijfer <= 10.0)
                {
                    cijfers.VoegCijferToe(cijfer);
                }
                else
                {
                    Console.WriteLine("Ongeldig cijfer! Voer een getal tussen 1.0 en 10.0 in.\n");
                }
            }

            Console.WriteLine("\nResultaten:");

            cijfers.Gemiddelde();
            cijfers.HoogsteEnLaagste();
            cijfers.Voldoende();
            cijfers.Hoog_Laag();
        }
    }
}