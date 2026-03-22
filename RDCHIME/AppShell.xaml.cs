using System.Diagnostics;

namespace RDCHIME
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }


        private async void ExitApp(object sender, EventArgs e)
        {
            var response = await DisplayAlert("Exit RDCHIME", "Are you sure you want to close the app?", "Yes", "No");
            if (response == true) 
            {
                Application.Current.Quit();
            }
        }
     
    }
}
