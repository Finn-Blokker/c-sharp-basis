namespace Hoofdstuk_11._19
{
    internal class Cijfers
    {
        private List<double> cijfers = new List<double>();

        public void VoegCijferToe(double cijfer)
        {
            cijfers.Add(cijfer);
        }

        public void Gemiddelde()
        {
            Console.WriteLine($"Gemiddelde: {cijfers.Average():F2}");
        }

        public void HoogsteEnLaagste()
        {
            Console.WriteLine($"Hoogste cijfer: {cijfers.Max()}");
            Console.WriteLine($"Laagste cijfer: {cijfers.Min()}");
        }

        public void Voldoende()
        {
            int aantal = cijfers.Where(c => c >= 5.5).Count();
            Console.WriteLine($"Aantal voldoendes: {aantal}");
        }

        public void Hoog_Laag()
        {
            Console.WriteLine("Cijfers van hoog naar laag:");

            var gesorteerd = cijfers.OrderByDescending(c => c);

            foreach (double cijfer in gesorteerd)
            {
                Console.WriteLine(cijfer);
            }
        }
    }
}