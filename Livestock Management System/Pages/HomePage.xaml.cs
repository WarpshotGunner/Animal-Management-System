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
        await pageContent.FadeTo(0, 200); 
        await Task.Delay(50);
        await Shell.Current.GoToAsync("///ViewPage");
        pageContent.Opacity = 1;
    }

    private async void QueryOnClick(object sender, EventArgs e)
    {
        await pageContent.FadeTo(0, 200); 
        await Task.Delay(50);
        await Shell.Current.GoToAsync("///QueryPage");
        pageContent.Opacity = 1;
    }
    private async void TweakOnClick(object sender, EventArgs e)
    {
        await pageContent.FadeTo(0, 200);
        await Task.Delay(50);
        await Shell.Current.GoToAsync("///TweakPage");
        pageContent.Opacity = 1;
    }

    private async void StatsOnClick(object sender, EventArgs e)
    {
        await pageContent.FadeTo(0, 200);
        await Task.Delay(50);
        await Shell.Current.GoToAsync("///StatisticsPage");
        pageContent.Opacity = 1;
    }
}