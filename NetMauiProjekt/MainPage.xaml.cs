using System.Collections.ObjectModel;
using NetMauiProjekt.Models;

namespace NetMauiProjekt
{
    public partial class MainPage : ContentPage
    {
        private List<Lokalizacja> lokalizacje = new()
        {
            new Lokalizacja("A-01-1", "Hala A, regał 1, półka 1"),
            new Lokalizacja("A-02-3", "Hala A, regał 2, półka 3"),
            new Lokalizacja("A-03-2", "Hala A, regał 3, półka 2"),
        };

        private ObservableCollection<Produkt> produkty;
        private ObservableCollection<Operacja> historia = new();

        public MainPage()
        {
            InitializeComponent();

            produkty = new ObservableCollection<Produkt>
            {
                new Produkt("P001", "Śruba M8", 0.35m, "szt", 120, 50, lokalizacje[0]),
                new Produkt("P002", "Farba biała 5L", 89.90m, "szt", 8, 10, lokalizacje[1]),
                new Produkt("P003", "Deska sosnowa 2m", 24.50m, "szt", 340, 100, lokalizacje[2]),
                new Produkt("P004", "Klej montażowy", 18.00m, "szt", 0, 5, lokalizacje[0]),
            };

            ListaProduktow.ItemsSource = produkty;
            ListaHistorii.ItemsSource = historia;
            PickerProdukt.ItemsSource = produkty;

            PickerTyp.ItemsSource = new List<string> { "Przyjęcie", "Wydanie" };
            PickerTyp.SelectedIndex = 0;

            PrzeliczPodsumowanie();
        }

        //Po powrocie z okna "Nowy produkt" odświeżanie wartość i alerty
        protected override void OnAppearing()
        {
            base.OnAppearing();
            PrzeliczPodsumowanie();
        }

        //Nowe okno
        private async void ButtonNowyProdukt_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new DodajProduktPage(produkty, lokalizacje));
        }

        private async void ButtonUsunProdukt_Clicked(object sender, EventArgs e)
        {
            Button przycisk = (Button)sender;
            Produkt produkt = (Produkt)przycisk.BindingContext;

            if (produkt.Stan > 0)
            {
                await DisplayAlert("Nie można usunąć",
                    "Produkt \"" + produkt.Nazwa + "\" ma na stanie " + produkt.Stan + " " + produkt.Jednostka +
                    ". Najpierw wydaj cały stan.", "OK");
                return;
            }

            bool potwierdzone = await DisplayAlert("Usuwanie produktu",
                "Usunąć \"" + produkt.Nazwa + "\" z katalogu?", "Usuń", "Anuluj");
            if (!potwierdzone)
                return;

            produkty.Remove(produkt);
            PrzeliczPodsumowanie();
        }

        private void ButtonZatwierdz_Clicked(object sender, EventArgs e)
        {
            LabelBlad.Text = "";

            if (PickerProdukt.SelectedItem == null)
            {
                LabelBlad.Text = "Wybierz produkt.";
                return;
            }

            if (!int.TryParse(EntryIlosc.Text, out int ilosc) || ilosc <= 0)
            {
                LabelBlad.Text = "Podaj poprawną ilość (liczba większa od 0).";
                return;
            }

            Produkt produkt = (Produkt)PickerProdukt.SelectedItem;
            bool przyjecie = PickerTyp.SelectedIndex == 0;

            if (przyjecie)
            {
                produkt.Stan += ilosc;
            }
            else
            {
                if (ilosc > produkt.Stan)
                {
                    LabelBlad.Text = "Brak towaru! Na stanie: " + produkt.Stan + " " + produkt.Jednostka + ".";
                    return;
                }
                produkt.Stan -= ilosc;
            }

            TypOperacji typOp = przyjecie ? TypOperacji.Przyjecie : TypOperacji.Wydanie;
            historia.Insert(0, new Operacja(typOp, produkt, ilosc));

            EntryIlosc.Text = "";

            PrzeliczPodsumowanie();
        }

        private void PrzeliczPodsumowanie()
        {
            decimal wartosc = produkty.Sum(p => p.Wartosc);
            LabelWartosc.Text = "Wartość: " + wartosc.ToString("F2") + " zł";

            var niskie = produkty.Where(p => p.NiskiStan).ToList();
            if (niskie.Count == 0)
            {
                LabelAlerty.Text = "✔ Wszystkie stany powyżej minimum.";
            }
            else
            {
                string lista = string.Join(", ", niskie.Select(p => p.Nazwa + " (" + p.Stan + "/" + p.PoziomMin + ")"));
                LabelAlerty.Text = "⚠ NISKIE STANY — do zamówienia: " + lista;
            }
        }
    }
}
