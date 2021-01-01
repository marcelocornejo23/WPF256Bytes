using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace XamlSamples
{
    // Learn more about making custom code visible in the Xamarin.Forms previewer
    // by visiting https://aka.ms/xamarinforms-previewer
    [DesignTimeVisible(false)]
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            List<MainPageViewModel> models = new List<MainPageViewModel>
            {
                new MainPageViewModel(typeof(HelloPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(XamlPlusCodePage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(GridDemoPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(AbsoluteDemoPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(SharedResourcePage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(StaticConstantsPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(RelativeLayoutPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(SliderBindingsPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(SliderTransformsPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(ListViewDemoPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(OneShotDateTimePage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(ClockPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(HslColorScrollPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(KeypadPage), NavigateTo, BrowseSource),
                new MainPageViewModel(typeof(StaticConstantsPage), NavigateTo, BrowseSource)
            };

            listView.ItemsSource = models;
        }

        async void NavigateTo(Type pageType)
        {
            // Get all the constructors of the page type.
            IEnumerable<ConstructorInfo> constructors =
                    pageType.GetTypeInfo().DeclaredConstructors;

            foreach (ConstructorInfo constructor in constructors)
            {
                // Check if the constructor has no parameters.
                if (constructor.GetParameters().Length == 0)
                {
                    // If so, instantiate it, and navigate to it.

                    Page page = (Page)constructor.Invoke(null);
                    await this.Navigation.PushModalAsync(page);
                    break;
                }
            }
        }

        async void BrowseSource(string pageName)
        {
            string xamlPage = "XamlSamples." + pageName + ".xaml";
            Assembly assembly = this.GetType().GetTypeInfo().Assembly;
            Stream stream = assembly.GetManifestResourceStream(xamlPage);
            if (stream != null)
            {
                using (stream)
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string xaml = reader.ReadToEnd();
                        await this.Navigation.PushModalAsync(new BrowserPage(xaml));
                    }
                }
            }
        }
    }
}
