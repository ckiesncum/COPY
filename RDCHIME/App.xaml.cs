using MauiPageFullScreen;
using Microsoft.Extensions.DependencyInjection;

namespace RDCHIME
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {

            return new Window(new AppShell());

        }
    }
}