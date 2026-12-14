using ShopList.Maui.Views;

namespace ShopList.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(EditShopListItemPage), typeof(EditShopListItemPage));
            Routing.RegisterRoute(nameof(ItemDataPage), typeof(ItemDataPage));
        }
    }
}
