using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MOBILETRAIN4
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MyPages.MainPage())
            {
                BackgroundColor = Color.Orange,
            };
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
