namespace RGProjectAttempt1;

[QueryProperty(nameof(CountryProperties), "Country")]
public partial class DetailsPage : ContentPage
{
    public GeographyData CountryProperties { get; set; }
    public DetailsPage()
	{
		InitializeComponent();
	}
    //boots up the 
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(50);
        BindingContext = CountryProperties;
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}