
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopList.Maui.ViewsModels
{
    public partial class MainViewModel
    {
        public ObservableCollection<ShopListItem> Items { get; set; }

        public MainViewModel()
        {
            Items = new ObservableCollection<ShopListItem>();

            LoadItems();
        }

        private async Task LoadItems()
        {
           
            var allItems = await AppSQLiteDatabase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);
        }
        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(nameof(ItemDataPage),
                new Dictionary<string, object>
                {
                    { "Item", item }
                }) ;
        }
        [RelayCommand]
        private async Task ShowNewItemFormAsync() => await Shell.Current.GoToAsync(nameof(EditShopListItemPage),
                new Dictionary<string, object>
                {
                    { "Item", new ShopListItem() },
                    {"ParentRefreshAction", RefreshAddedAsync}
                }
                );

        public async Task RefreshAddedAsync(ShopListItem addedItem)
        {
            if (addedItem is not null)
            {
                Items.Add(addedItem);
            }
        }

    }

}
