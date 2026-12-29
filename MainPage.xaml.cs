//using AndroidX.Lifecycle;
//needed to comment this out, not sure why!!! come back to this?

namespace RGProjectAttempt1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private GeographyViewModel _viewModel;
        public MainPage()
        {
            InitializeComponent();

            _viewModel = new GeographyViewModel();
            BindingContext = _viewModel;
        }

        private async void Settings_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("settings");
        }

        private async void MainView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is GeographyData selectedCountry)
            {
                var parameters = new Dictionary<string, object>
                {
                    { "GeographyData", selectedCountry }
                };

                await Shell.Current.GoToAsync(nameof(DetailsPage), parameters);
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}
