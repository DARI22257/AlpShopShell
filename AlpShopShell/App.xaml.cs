using AlpShopShell;

namespace AlpShopShell;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new Login());
        _ = StartAsync();
    }

    private async Task StartAsync()
    {
        await DB.InitializeAsync();
    }
}