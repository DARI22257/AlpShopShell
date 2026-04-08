using AlpShopShell;

namespace AlpShopShell
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(AddCategory), typeof(AddCategory));
            Routing.RegisterRoute(nameof(EditCategory), typeof(EditCategory));

            Routing.RegisterRoute(nameof(AddProduct), typeof(AddProduct));
            Routing.RegisterRoute(nameof(EditProduct), typeof(EditProduct));
            Routing.RegisterRoute(nameof(ProductDetails), typeof(ProductDetails));
        }
    }
}
