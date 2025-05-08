namespace Livestock_Management_System.Pages;

public partial class ViewPage : ContentPage
{
    private readonly MainViewModel vm;
    public ViewPage(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        this.vm = vm;
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await this.FadeTo(0, 200);
        await Shell.Current.GoToAsync("///HomePage");
    }
    
}