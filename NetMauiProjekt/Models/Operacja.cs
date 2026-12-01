namespace NetMauiProjekt.Models
{
    public enum TypOperacji
    {
        Przyjecie,
        Wydanie
    }

    public class Operacja
    {
        public TypOperacji Typ { get; set; }
        public Produkt Produkt { get; set; }
        public int Ilosc { get; set; }
        public DateTime Data { get; set; }

        public Operacja(TypOperacji typ, Produkt produkt, int ilosc)
        {
            Typ = typ;
            Produkt = produkt;
            Ilosc = ilosc;
            Data = DateTime.Now;
        }

        public string ZnakIlosci{ 
            get {
                string znak;
                if (Typ == TypOperacji.Przyjecie)
                {
                    znak = "+";
                }
                else
                {
                    znak = "-";
                }
                return znak + Ilosc;
            } 
        }

        public string NazwaTypu {
            get {
                if (Typ == TypOperacji.Przyjecie)
                {
                    return "Przyjęcie";
                }
                else
                {
                    return "Wydanie";
                }
            }
        }

        public string Opis =>
            Data.ToString("HH:mm") + "  " + NazwaTypu + "   " +
            Produkt.Nazwa + "   " + ZnakIlosci + " " + Produkt.Jednostka;
    }
}
