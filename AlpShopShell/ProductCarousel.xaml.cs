namespace AlpShopShell;

public partial class ProductCarousel : ContentPage
{
    public ProductCarousel()
    {
        InitializeComponent();
        ProductsCarousel.ItemsSource = DB.Products;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await DB.InitializeAsync();

        ProductsCarousel.ItemsSource = null;
        ProductsCarousel.ItemsSource = DB.Products;
    }
}