using MauiHomeDecor.Services;

namespace MauiHomeDecor
{
    public partial class App : Application
    {
        public App(AppState appState)
        {
            InitializeComponent();
            BindingContext = appState;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "MauiHomeDecor" };
        }
    }
}
