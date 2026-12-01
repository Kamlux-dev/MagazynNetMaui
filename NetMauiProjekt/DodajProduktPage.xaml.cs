using System.Collections.ObjectModel;
using System.Globalization;
using NetMauiProjekt.Models;

namespace NetMauiProjekt
{
    public partial class DodajProduktPage : ContentPage
    {
        private ObservableCollection<Produkt> produkty;
        private List<Lokalizacja> lokalizacje;

        public DodajProduktPage(ObservableCollection<Produkt> produkty, List<Lokalizacja> lokalizacje)
        {
            InitializeComponent();

            this.produkty = produkty;
            this.lokalizacje = lokalizacje;

            PickerJednostka.ItemsSource = new List<string> { "szt", "kg", "m" };
            PickerJednostka.SelectedIndex = 0;

            PickerLokalizacja.ItemsSource = lokalizacje;
        }

        private async void ButtonDodaj_Clicked(object sender, EventArgs e)
        {
            LabelBlad.Text = "";

            string sku = (EntrySku.Text ?? "").Trim();
            string nazwa = (EntryNazwa.Text ?? "").Trim();

            if (sku == "")
            {
                LabelBlad.Text = "Podaj SKU.";
                return;
            }

            // SKU musi być unikalne
            if (produkty.Any(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase)))
            {
                LabelBlad.Text = "Produkt o takim SKU już istnieje.";
                return;
            }

            if (nazwa == "")
            {
                LabelBlad.Text = "Podaj nazwę produktu.";
                return;
            }

            string cenaText = (EntryCena.Text ?? "").Replace(',', '.');
            if (!decimal.TryParse(cenaText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cena) || cena < 0)
            {
                LabelBlad.Text = "Podaj poprawną cenę (liczba ≥ 0).";
                return;
            }

            if (!int.TryParse(EntryPoziomMin.Text, out int poziomMin) || poziomMin < 0)
            {
                LabelBlad.Text = "Podaj poprawny poziom minimalny (liczba ≥ 0).";
                return;
            }

            if (PickerJednostka.SelectedItem == null)
            {
                LabelBlad.Text = "Wybierz jednostkę.";
                return;
            }

            if (PickerLokalizacja.SelectedItem == null)
            {
                LabelBlad.Text = "Wybierz lokalizację.";
                return;
            }

            string jednostka = (string)PickerJednostka.SelectedItem;
            Lokalizacja lokalizacja = (Lokalizacja)PickerLokalizacja.SelectedItem;

            Produkt nowy = new Produkt(sku, nazwa, cena, jednostka, 0, poziomMin, lokalizacja);
            produkty.Add(nowy);

            await Navigation.PopModalAsync();
        }

        private async void ButtonAnuluj_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}
