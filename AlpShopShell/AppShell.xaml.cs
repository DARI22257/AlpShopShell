namespace AlpShopShell;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        UserLabel.Text = string.IsNullOrWhiteSpace(AppSession.CurrentLogin)
            ? "Пользователь: не выбран"
            : AppSession.IsAdmin
                ? $"Администратор: {AppSession.CurrentLogin}"
                : $"Пользователь: {AppSession.CurrentLogin}";

        Routing.RegisterRoute(nameof(AddCategory), typeof(AddCategory));
        Routing.RegisterRoute(nameof(EditCategory), typeof(EditCategory));

        Routing.RegisterRoute(nameof(AddProduct), typeof(AddProduct));
        Routing.RegisterRoute(nameof(EditProduct), typeof(EditProduct));
        Routing.RegisterRoute(nameof(ProductDetails), typeof(ProductDetails));

        // обычному пользователю скрываем всё, кроме каталога
        if (!AppSession.IsAdmin)
        {
            CategoriesTab.IsVisible = false;
            CarouselTab.IsVisible = false;
        }
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        AppSession.CurrentLogin = "";
        AppSession.IsAdmin = false;

        Application.Current!.MainPage = new NavigationPage(new Login());
    }
}