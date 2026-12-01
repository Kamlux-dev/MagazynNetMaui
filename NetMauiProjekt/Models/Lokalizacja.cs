namespace NetMauiProjekt.Models
{
    public class Lokalizacja
    {
        public string Symbol { get; set; }
        public string Opis { get; set; }

        public Lokalizacja(string symbol, string opis)
        {
            Symbol = symbol;
            Opis = opis;
        }

        public override string ToString()
        {
            return Symbol;
        }
    }
}
