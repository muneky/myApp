using MiPrimeraApp.ViewModels;
namespace MiPrimeraApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}
}
