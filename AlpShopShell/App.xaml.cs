using AlpShopShell;

namespace AlpShopShell
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
            _ = StartAsync();
        }

        private async Task StartAsync()
        {
            await DB.InitializeAsync();
        }
    }
}