using System.Web;
using System.Xml;

namespace AlpShopShell;

[QueryProperty(nameof(ProductId), "id")]
public partial class ProductDetails : ContentPage
{
    private Product? _product;

    public string ProductId { get; set; } = "";

    public ProductDetails()
    {
        InitializeComponent();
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

        LoadData();
    }

    private void LoadData()
    {
        if (_product == null) return;

        NameLabel.Text = _product.Name;
        PriceLabel.Text = $"{_product.Price} ?";
        DescriptionLabel.Text = _product.Description;

        CategoryLabel.Text = DB.GetCategoryName(_product.CategoryId);


        if (!string.IsNullOrWhiteSpace(_product.ImageFile))
            ProductImage.Source = _product.ImageFile;
    }
}