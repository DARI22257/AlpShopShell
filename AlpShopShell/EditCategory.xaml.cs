using System.Web;

namespace AlpShopShell;

[QueryProperty(nameof(CategoryId), "id")]
public partial class EditCategory : ContentPage
{
    private Category? _category;

    private string _originalName = "";
    private string _originalDescription = "";

    public string CategoryId { get; set; } = "";

    public EditCategory()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (string.IsNullOrWhiteSpace(CategoryId))
            return;

        var id = HttpUtility.UrlDecode(CategoryId);

        _category = await DB.GetCategoryByIdAsync(id);

        if (_category == null)
            return;

        _originalName = _category.Name;
        _originalDescription = _category.Description;

        NameEntry.Text = _category.Name;
        DescriptionEditor.Text = _category.Description;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_category == null) return;

        var name = NameEntry.Text?.Trim() ?? "";
        var description = DescriptionEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            InfoLabel.Text = "Введите название";
            return;
        }

        _category.Name = name;
        _category.Description = description;

        await DB.UpdateCategoryAsync(_category);

        await DisplayAlert("Готово", "Категория обновлена", "OK");
        await Shell.Current.GoToAsync("..");
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        NameEntry.Text = _originalName;
        DescriptionEditor.Text = _originalDescription;
    }
}