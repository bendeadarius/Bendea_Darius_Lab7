using Bendea_Darius_Lab7.Models;
using System.Linq;

namespace Bendea_Darius_Lab7;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();

       
        if (BindingContext == null)
            BindingContext = new ShopList();
    }

   
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlert("Eroare", "Trebuie să introduci descrierea listei!", "OK");
            return;
        }

        slist.Date = DateTime.UtcNow;
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }

   
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        var shopList = (ShopList)BindingContext;
        if (shopList == null)
        {
            await DisplayAlert("Eroare", "Nu există lista selectată!", "OK");
            return;
        }

        await Navigation.PushAsync(new ProductPage(shopList));
    }

    
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var selectedProduct = listView.SelectedItem as Product;
        if (selectedProduct != null)
        {
            var shopList = (ShopList)BindingContext;

            
            var listProducts = await App.Database.GetListProductLinksAsync(shopList.ID);

            
            var lpToDelete = listProducts
                .Where(lp => lp.ProductID == selectedProduct.ID)
                .FirstOrDefault();

            if (lpToDelete != null)
            {
                await App.Database.DeleteListProductAsync(lpToDelete);
            }

            
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
        }
    }

    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        var shopList = (ShopList)BindingContext;
        if (shopList != null)
        {
            listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
        }
    }
}
