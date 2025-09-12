using Bdl256;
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

        #region APICamoyte
        private void ApiTestButton_Click(object sender, RoutedEventArgs e)
        {
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
            LoginApiCamoyte(ApiUrl,ApiUserName, ApiPassword);
        }

        private void ApiProdButton_Click(object sender, RoutedEventArgs e)
        {
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteProd"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteProdUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteProdPassword"];
            LoginApiCamoyte(ApiUrl, ApiUserName, ApiPassword);
        }

        private async void LoginApiCamoyte(string ApiUrl, string ApiUserName, string ApiPassword)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<LoginResponseCamoyte>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
                    string codDrog = loginResponse.CodDrog;
                    Wpf256.CustomControls.TaskDialog.Show("LOGIN SUCCESS", "API: " + ApiUrl +
                        Environment.NewLine + "UserName: " + ApiUserName +
                        Environment.NewLine + "Password: " + ApiPassword +
                        Environment.NewLine + "Token:" + loginResponse.token);
                }
                else
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("LOGIN FAILED" +
                        Environment.NewLine + Environment.NewLine + "API: " + ApiUrl +
                        Environment.NewLine + "UserName: " + ApiUserName +
                        Environment.NewLine + "Password: " + ApiPassword);
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("LOGIN FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl +
                    Environment.NewLine + "UserName: " + ApiUserName +
                    Environment.NewLine + "Password: " + ApiPassword, ex);
            }
        }
        #endregion

        private void ApiPublButton_Click(object sender, RoutedEventArgs e)
        {
           

        }
    }

    public class LoginResponseCamoyte : Bdl256.LoginResponse
    {
        public string CodDrog { get; set; }
    }
}