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
        await this.FadeTo(0, 200);
        await Shell.Current.GoToAsync("///ViewPage");
       
    }

    private async void QueryOnClick(object sender, EventArgs e)
    {
        await this.FadeTo(0, 200);
        await Shell.Current.GoToAsync("///QueryPage");

    }
   
}