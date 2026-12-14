using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;

namespace ShopList.Maui.ViewsModels
{
    public partial class EditShopListItemViewModel
        : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListItem _item;
        protected Func<ShopListItem, Task> ParentRefreshAction { get; set; }
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListItem)item;
            }
            if (query.TryGetValue("ParentRefreshAction", out var parentrefreshAction))
            {
                ParentRefreshAction = (Func<ShopListItem, Task>) parentrefreshAction;
            }
        }
        [RelayCommand]
        public async Task SaveAsync()
        {
            //aqui vsmos a guardar el item en la base de datos
            await AppSQLiteDatabase.AddAsync(Item);

            await ParentRefreshAction(Item);

            //regresamos a la pagina anterior
            await Shell.Current.GoToAsync("..");


        }
    }
}
