using Bendea_Darius_Lab7.Models;
using Plugin.LocalNotification;
namespace Bendea_Darius_Lab7;
using System.Linq;
using Microsoft.Maui.Devices.Sensors;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    // METODA NOUĂ PENTRU ȘTERGERE MAGAZIN
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        // Verifică dacă magazinul este nou (nu are ID)
        if (shop.ID == 0)
        {
            await DisplayAlert("Informație", "Acest magazin nu a fost salvat încă.", "OK");
            await Navigation.PopAsync();
            return;
        }

        // Confirmare ștergere
        bool answer = await DisplayAlert("Confirmare Ștergere",
            $"Ești sigur că vrei să ștergi magazinul '{shop.ShopName}'?",
            "Da, șterge",
            "Anulează");

        if (!answer)
            return;

        try
        {
            // Verifică dacă magazinul este folosit în liste de cumpărături
            var allShopLists = await App.Database.GetShopListsAsync();
            var shopListsUsingThisShop = allShopLists.Where(sl => sl.ShopID == shop.ID).ToList();

            if (shopListsUsingThisShop.Any())
            {
                string listNames = string.Join("\n", shopListsUsingThisShop.Select(sl => $"• {sl.Description}"));

                bool deleteAnyway = await DisplayAlert("Atenție",
                    $"Acest magazin este folosit în {shopListsUsingThisShop.Count} liste de cumpărături:\n{listNames}\n\nDoriți să îl ștergeți oricum?",
                    "Șterge oricum",
                    "Anulează");

                if (!deleteAnyway)
                    return;

                // Șterge legăturile din listele de cumpărături
                foreach (var shopList in shopListsUsingThisShop)
                {
                    shopList.ShopID = 0; // Setează ShopID la 0 (fără magazin)
                    await App.Database.SaveShopListAsync(shopList);
                }
            }

            // Șterge magazinul
            await App.Database.DeleteShopAsync(shop);
            await DisplayAlert("Succes", "Magazinul a fost șters!", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"A apărut o eroare la ștergere: {ex.Message}", "OK");
        }
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        var locations = await Geocoding.GetLocationsAsync(address);

        var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };
        var location = locations?.FirstOrDefault();
        // var myLocation = await Geolocation.GetLocationAsync(); 
        var myLocation = new Location(46.7731796289, 23.6213886738);

        if (location != null)
        {
            var distance = myLocation.CalculateDistance(location, DistanceUnits.Kilometers);

            if (distance < 4)
            {
                var request = new NotificationRequest
                {
                    Title = "Ai de facut cumparaturi in apropiere!",
                    Description = address,
                    Schedule = new NotificationRequestSchedule
                    {
                        NotifyTime = DateTime.Now.AddSeconds(1)
                    }
                };

                var result = await LocalNotificationCenter.Current.Show(request);

                if (result)
                {
                    System.Diagnostics.Debug.WriteLine("=== NOTIFICARE TRIMISĂ ===");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("=== EROARE NOTIFICARE ===");
                }
            }
            await Map.OpenAsync(location, options);
        }
        else
        {
            await DisplayAlert("Eroare", "Adresa nu a putut fi găsită pe hartă!", "OK");
        }
    }
}