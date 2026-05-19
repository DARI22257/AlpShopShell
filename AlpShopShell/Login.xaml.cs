using Microsoft.Extensions.Logging.Abstractions;

namespace AlpShopShell;

public partial class Login : ContentPage
{
    public Login()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        InfoLabel.Text = "";

        var login = LoginEntry.Text?.Trim() ?? "";
        var password = PasswordEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            InfoLabel.Text = "Введите логин и пароль.";
            return;
        }

        await DB.InitializeAsync();

        var user = DB.Users.FirstOrDefault(u =>
            u.Login.Equals(login, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

        if (user == null)
        {
            InfoLabel.Text = "Неверный логин или пароль.";
            return;
        }

        AppSession.CurrentLogin = user.Login;
        AppSession.IsAdmin = user.IsAdmin;

        Application.Current!.MainPage = new AppShell();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Register());
    }
}