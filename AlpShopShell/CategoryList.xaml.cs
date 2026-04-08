namespace AlpShopShell;

public partial class CategoryList : ContentPage
{
    public CategoryList()
    {
        InitializeComponent();
        CategoriesListView.ItemsSource = DB.Categories;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await DB.InitializeAsync();
        RefreshCategories();
    }

    private async void OnAddCategoryClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddCategory));
    }

    private async void OnEditCategoryClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Category category)
        {
            await Shell.Current.GoToAsync($"{nameof(EditCategory)}?id={category.Id}");
        }
    }

    private async void OnDeleteCategoryClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Category category)
        {
            var ok = await DisplayAlert("Удаление",
                $"Удалить категорию «{category.Name}»?",
                "Удалить", "Отмена");

            if (!ok) return;

            var deleted = await DB.DeleteCategoryAsync(category.Id);

            if (!deleted)
            {
                await DisplayAlert(
                    "Удаление запрещено",
                    "Нельзя удалить категорию, потому что с ней связаны товары.",
                    "OK");
                return;
            }

            RefreshCategories();
        }
    }

    private void RefreshCategories()
    {
        CategoriesListView.ItemsSource = null;
        CategoriesListView.ItemsSource = DB.Categories;
    }
}