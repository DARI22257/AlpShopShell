using Microsoft.Extensions.Logging.Abstractions;

namespace AlpShopShell;

public partial class Register : ContentPage
{
    public Register()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        InfoLabel.Text = "";

        var login = LoginEntry.Text?.Trim() ?? "";
        var password = PasswordEntry.Text?.Trim() ?? "";
        var repeat = PasswordRepeatEntry.Text?.Trim() ?? "";

        if (login.Length < 3)
        {
            InfoLabel.Text = "Логин должен быть минимум 3 символа.";
            return;
        }

        if (password.Length < 4)
        {
            InfoLabel.Text = "Пароль должен быть минимум 4 символа.";
            return;
        }

        if (password != repeat)
        {
            InfoLabel.Text = "Пароли не совпадают.";
            return;
        }

        await DB.InitializeAsync();

        if (DB.Users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
        {
            InfoLabel.Text = "Такой логин уже занят.";
            return;
        }

        DB.Users.Add(new User
        {
            Login = login,
            Password = password,
            IsAdmin = false
        });

        await DB.SaveUsersAsync();

        await DisplayAlert("Готово", "Аккаунт создан. Теперь войдите.", "OK");
        await Navigation.PopAsync();
    }
}