using Microsoft.Extensions.DependencyInjection;

namespace RGProjectAttempt1
{

    public partial class App : Application
    {
        public static HttpClient Http { get; } = new HttpClient();
        public App()
        {
            InitializeComponent();
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("MyMauiApp/1.0");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }


    }
}