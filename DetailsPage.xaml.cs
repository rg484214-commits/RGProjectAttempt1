namespace RGProjectAttempt1;

[QueryProperty(nameof(CountryProps), "Country")]
public partial class DetailsPage : ContentPage
{
    public GeographyData CountryProps { get; set; }
    //needed to make GeographyData public for this, didn't come up before
    public DetailsPage()
	{
		InitializeComponent();
	}
    //boots up the country's properties on startup of the page
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(50);
        BindingContext = CountryProps;
    }

    //moves back home after clicking the button
    private async void Button_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}