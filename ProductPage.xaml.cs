using Bendea_Darius_Lab7.Models;
using System.Linq;

namespace Bendea_Darius_Lab7
{
    public partial class ProductPage : ContentPage
    {
        ShopList currentShopList;

        public ProductPage(ShopList slist)
        {
            InitializeComponent();
            currentShopList = slist;
            LoadProducts();
        }

        
        private async Task LoadProducts()
        {
            listView.ItemsSource = await App.Database.GetProductsAsync();
        }

        
        async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var product = (Product)BindingContext;
            if (!string.IsNullOrWhiteSpace(product.Description))
            {
                await App.Database.SaveProductAsync(product);
                await DisplayAlert("Succes", "Produs salvat!", "OK");

                
                BindingContext = new Product();

                
                await LoadProducts();
            }
            else
            {
                await DisplayAlert("Eroare", "Introdu descrierea produsului!", "OK");
            }
        }

        
        async void OnDeleteButtonClicked(object sender, EventArgs e)
        {
            if (listView.SelectedItem != null)
            {
                var product = listView.SelectedItem as Product;
                await App.Database.DeleteProductAsync(product);
                await LoadProducts();
                await DisplayAlert("Succes", "Produs șters!", "OK");
            }
            else
            {
                await DisplayAlert("Eroare", "Selectează un produs pentru ștergere!", "OK");
            }
        }

        
        async void OnAddToShopListClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.BindingContext is Product selectedProduct)
            {
                
                var existingProducts = await App.Database.GetListProductsAsync(currentShopList.ID);
                bool alreadyExists = existingProducts.Any(p => p.ID == selectedProduct.ID);

                if (alreadyExists)
                {
                    await DisplayAlert("Info", "Produsul este deja în listă!", "OK");
                    return;
                }

                
                var listProduct = new ListProduct
                {
                    ShopListID = currentShopList.ID,
                    ProductID = selectedProduct.ID
                };

                await App.Database.SaveListProductAsync(listProduct);
                await DisplayAlert("Succes", $"'{selectedProduct.Description}' adăugat în listă!", "OK");

               
                await LoadProducts();
            }
        }

        
        async void OnBackButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadProducts();

            
            if (BindingContext == null)
                BindingContext = new Product();
        }

    }
}