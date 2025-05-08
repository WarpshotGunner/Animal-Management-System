namespace Livestock_Management_System.Pages;

public partial class HomePage : ContentPage
{
	private readonly MainViewModel vm;
	public HomePage(MainViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
        this.vm = vm;
    }

    private async void ViewOnClick(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///ViewPage");
    }

    private async void QueryOnClick(object sender, EventArgs e)
	{
        await Shell.Current.GoToAsync("///QueryPage"); 
    }
}