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
}