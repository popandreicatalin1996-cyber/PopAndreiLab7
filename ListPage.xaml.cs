using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using PopAndreiLab7.Models; 
namespace PopAndreiLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent(); // This requires ListPa
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
}