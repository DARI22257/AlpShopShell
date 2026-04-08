using System.Globalization;

namespace AlpShopShell;

public partial class AddProduct : ContentPage
{
    private string _imagePath = "";

    public AddProduct()
    {
        InitializeComponent();
        LoadCategories();
    }

    private void LoadCategories()
    {
        CategoryPicker.ItemsSource = null;
        CategoryPicker.ItemsSource = DB.Categories;
    }

    private async Task<string> PickImageAsync(Image preview)
    {
        var result = await FilePicker.PickAsync(new PickOptions
        {
            FileTypes = FilePickerFileType.Images
        });

        if (result == null)
            return "";

        var path = Path.Combine(FileSystem.AppDataDirectory, result.FileName);

        using var src = await result.OpenReadAsync();
        using var dst = File.Create(path);
        await src.CopyToAsync(dst);

        preview.Source = ImageSource.FromFile(path);

        return path;
    }

    private async void OnPickPhotoClicked(object sender, EventArgs e)
    {
        _imagePath = await PickImageAsync(PreviewImage);
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        InfoLabel.Text = "";

        var name = NameEntry.Text?.Trim() ?? "";
        var category = (CategoryPicker.SelectedItem as Category)?.Id ?? "";
        var priceText = PriceEntry.Text?.Trim().Replace(',', '.') ?? "";
        var description = DescriptionEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(category) ||
            string.IsNullOrWhiteSpace(priceText))
        {
            InfoLabel.Text = "Заполните обязательные поля.";
            return;
        }

        if (!decimal.TryParse(priceText, NumberStyles.Number,
            CultureInfo.InvariantCulture, out var price) || price <= 0)
        {
            InfoLabel.Text = "Введите правильную цену.";
            return;
        }

        await DB.AddProductAsync(new Product
        {
            Name = name,
            CategoryId = category,
            Price = price,
            Description = description,
            ImageFile = _imagePath
        });

        await DisplayAlert("Готово", "Товар добавлен.", "OK");
        await Shell.Current.GoToAsync("..");
    }
}