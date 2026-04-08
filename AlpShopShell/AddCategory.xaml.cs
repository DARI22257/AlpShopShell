namespace AlpShopShell;

public partial class AddCategory : ContentPage
{
	public AddCategory()
	{
		InitializeComponent();
	}
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        InfoLabel.Text = "";

        var name = NameEntry.Text?.Trim() ?? "";
        var description = DescriptionEditor.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            InfoLabel.Text = "Введите название категории.";
            return;
        }

        await DB.AddCategoryAsync(new Category
        {
            Name = name,
            Description = description
        });

        await DisplayAlert("Готово", "Категория добавлена.", "OK");
        await Shell.Current.GoToAsync("..");
    }
}