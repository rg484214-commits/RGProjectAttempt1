using AndroidX.Lifecycle;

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
    }
}
