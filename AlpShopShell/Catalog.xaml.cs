namespace AlpShopShell;

public partial class Catalog : ContentPage
{
    private List<string> _filterCategories = new();

    public bool IsAdmin => AppSession.IsAdmin;

    public Catalog()
    {
        InitializeComponent();

        BindingContext = this;

        LoadCategoryFilter();
        ProductsView.ItemsSource = DB.Products;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await DB.InitializeAsync();
        LoadCategoryFilter();
        ApplyFilter();
    }

    private void LoadCategoryFilter()
    {
        _filterCategories.Clear();
        _filterCategories.Add("Все категории");

        foreach (var category in DB.Categories)
        {
            _filterCategories.Add(category.Name);
        }

        CategoryFilterPicker.ItemsSource = null;
        CategoryFilterPicker.ItemsSource = _filterCategories;

        if (CategoryFilterPicker.SelectedIndex == -1)
            CategoryFilterPicker.SelectedIndex = 0;
    }

    private void ApplyFilter()
    {
        if (CategoryFilterPicker.SelectedIndex <= 0)
        {
            ProductsView.ItemsSource = null;
            ProductsView.ItemsSource = DB.Products;
            return;
        }

        var selectedCategoryName = CategoryFilterPicker.SelectedItem?.ToString();

        var selectedCategory = DB.Categories
            .FirstOrDefault(c => c.Name == selectedCategoryName);

        if (selectedCategory == null)
        {
            ProductsView.ItemsSource = null;
            ProductsView.ItemsSource = DB.Products;
            return;
        }

        var filteredProducts = DB.Products
            .Where(p => p.CategoryId == selectedCategory.Id)
            .ToList();

        ProductsView.ItemsSource = null;
        ProductsView.ItemsSource = filteredProducts;
    }

    private void OnCategoryFilterChanged(object sender, EventArgs e)
    {
        ApplyFilter();
    }




    private async void OnCategoriesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//categories");
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (!AppSession.IsAdmin)
        {
            await DisplayAlert("Доступ запрещён", "Добавлять товары может только администратор.", "OK");
            return;
        }

        await Shell.Current.GoToAsync(nameof(AddProduct));
    }

    private async void OnOpenClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Product product)
        {
            await Shell.Current.GoToAsync($"{nameof(ProductDetails)}?id={product.Id}");
        }
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (!AppSession.IsAdmin)
        {
            await DisplayAlert("Доступ запрещён", "Редактировать товары может только администратор.", "OK");
            return;
        }

        if (sender is Button btn && btn.CommandParameter is Product product)
        {
            await Shell.Current.GoToAsync($"{nameof(EditProduct)}?id={product.Id}");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (!AppSession.IsAdmin)
        {
            await DisplayAlert("Доступ запрещён", "Удалять товары может только администратор.", "OK");
            return;
        }
        if (sender is Button btn && btn.CommandParameter is Product product)
        {
            var ok = await DisplayAlert("Удаление",
                $"Удалить товар «{product.Name}»?",
                "Удалить", "Отмена");

            if (!ok) return;

            var deleted = await DB.DeleteProductAsync(product.Id);

            if (!deleted)
            {
                await DisplayAlert("Ошибка", "Не удалось удалить товар.", "OK");
                return;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(product.ImageFile) && File.Exists(product.ImageFile))
                    File.Delete(product.ImageFile);
            }
            catch { }

            RefreshProducts();
        }
    }

    private void RefreshProducts()
    {
        ProductsView.ItemsSource = null;
        ProductsView.ItemsSource = DB.Products;
        ApplyFilter();
    }
}