using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256;


namespace App256
{
    public partial class ucTesting0 : Wpf256.bcChildWindow
    {
        public ucTesting0()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            Uri uri = new Uri(addressTextBox.Text, UriKind.Absolute);
            myBrowser.Source = uri;
        }

        private async void ApiButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
                string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
                string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
                var apiService = new Bdl256.ApiService(ApiUrl);

                var loginResponse = await apiService.LoginAsync<LoginResponseCamoyte>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
                    string codDrog = loginResponse.CodDrog;
                    MessageBox.Show($"Login OK. CodDrog: {codDrog}");
                    Wpf256.CustomControls.TaskDialog.ShowWarning("FALLO EL LOGIN EN LA API");
                }
                else
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("FALLO EL LOGIN EN LA API");
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
    }

    public class LoginResponseCamoyte : Bdl256.LoginResponse
    {
        public string CodDrog { get; set; }
    }
}