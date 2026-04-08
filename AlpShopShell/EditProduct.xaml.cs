using System.Globalization;
using System.Web;

namespace AlpShopShell;

[QueryProperty(nameof(ProductId), "id")]
public partial class EditProduct : ContentPage
{
    private Product? _product;

    public string ProductId { get; set; } = "";

    public EditProduct()
    {
        InitializeComponent();
        CategoryPicker.ItemsSource = DB.Categories;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (string.IsNullOrWhiteSpace(ProductId))
            return;

        var id = HttpUtility.UrlDecode(ProductId);

        _product = await DB.GetProductByIdAsync(id);

        if (_product == null)
            return;

        NameEntry.Text = _product.Name;
        PriceEntry.Text = _product.Price.ToString(CultureInfo.InvariantCulture);
        DescriptionEditor.Text = _product.Description;



        CategoryPicker.SelectedItem =
            DB.Categories.FirstOrDefault(c => c.Id == _product.CategoryId);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_product == null) return;

        var name = NameEntry.Text?.Trim() ?? "";
        var category = CategoryPicker.SelectedItem as Category;
        var priceText = PriceEntry.Text?.Trim().Replace(',', '.') ?? "";
        var description = DescriptionEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name) ||
            category == null ||
            string.IsNullOrWhiteSpace(priceText))
        {
            InfoLabel.Text = "Заполните поля";
            return;
        }

        if (!decimal.TryParse(priceText, NumberStyles.Number,
            CultureInfo.InvariantCulture, out var price))
        {
            InfoLabel.Text = "Цена должна быть числом";
            return;
        }

        _product.Name = name;
        _product.CategoryId = category.Id;
        _product.Price = price;
        _product.Description = description;


        await DB.UpdateProductAsync(_product);

        await DisplayAlert("Готово", "Товар обновлён", "OK");
        await Shell.Current.GoToAsync("..");
    }
}