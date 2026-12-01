using System.ComponentModel;

namespace NetMauiProjekt.Models
{
    //INotifyPropertyChanged - zgłaszanie UI co się zmieniło
    public class Produkt : INotifyPropertyChanged
    {
        public string Sku { get; set; }
        public string Nazwa { get; set; }
        public decimal Cena { get; set; }
        public string Jednostka { get; set; }
        public int PoziomMin { get; set; }
        public Lokalizacja Lokalizacja { get; set; }

        private int stan;
        public int Stan
        {
            get => stan;
            set
            {
                stan = value;
                //odświeżanie wszystkich pól tego elementu
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
            }
        }

        public decimal Wartosc => Stan * Cena;
        public bool NiskiStan => Stan <= PoziomMin;
        public Color KolorStanu => NiskiStan ? Colors.Red : Colors.White;
        public string Opis => Sku + "  " + Nazwa + "  —  " + Stan + " " + Jednostka + (NiskiStan ? "  ⚠" : "");

        public Produkt(string sku, string nazwa, decimal cena, string jednostka,
                       int stanPoczatkowy, int poziomMin, Lokalizacja lokalizacja)
        {
            Sku = sku;
            Nazwa = nazwa;
            Cena = cena;
            Jednostka = jednostka;
            stan = stanPoczatkowy;
            PoziomMin = poziomMin;
            Lokalizacja = lokalizacja;
        }

        public override string ToString()
        {
            return Nazwa + " (" + Sku + ")";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
