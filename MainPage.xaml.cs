//needed to comment this out, not sure why!!! come back to this?
//using AndroidX.ConstraintLayout.Core.Motion.Utils;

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

        private async void MainView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is GeographyData selectedCountry)
            {
                var parameters = new Dictionary<string, object>
                {
                    { "Country", selectedCountry }
                };

                await Shell.Current.GoToAsync(nameof(DetailsPage), parameters);
                ((CollectionView)sender).SelectedItem = null;
            }
        }

        //for if we want to appear without the button
        //should implement some loading bars
        //protected override async void OnAppearing()
        //{
        //    base.OnAppearing();
        //    await Task.Delay(50);
        //    if (!_viewModel.IsLoaded)
        //    {
        //        await _viewModel.DownloadGeographyData("https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json");
        //    }
        //}

        //leaving the title in, it makes me smile
    }
}
