namespace NetMauiProjekt
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            // Rozmiar startowy okna, żeby cały formularz był widoczny
            window.Width = 1100;
            window.Height = 820;
            window.MinimumWidth = 820;
            window.MinimumHeight = 600;

            return window;
        }
    }
}