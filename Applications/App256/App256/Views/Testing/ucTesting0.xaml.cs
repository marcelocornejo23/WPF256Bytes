using Bdl256;
using Bdl256.ApiCamoyte;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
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

        #region GoButton
        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(addressTextBox.Text.ToString()))
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE INGRESAR UNA DIRECCION PARA NAVEGAR");
            }
            else
            {
                Uri uri = new Uri(addressTextBox.Text, UriKind.Absolute);
                myBrowser.Source = uri;
            }
        }
        #endregion

        #region ApiPublico
        private void ApiPublButton_Click(object sender, RoutedEventArgs e)
        {
           
        }
        #endregion

        #region APICamoyte - 1-Login
        private void ApiCamoyte_TestButton_Click(object sender, RoutedEventArgs e)
        {
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
            ApiCamoyte_LoginApiCamoyte(ApiUrl, ApiUserName, ApiPassword);
        }

        private void ApiCamoyte_ProdButton_Click(object sender, RoutedEventArgs e)
        {
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteProd"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteProdUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteProdPassword"];
            ApiCamoyte_LoginApiCamoyte(ApiUrl, ApiUserName, ApiPassword);
        }

        private async void ApiCamoyte_LoginApiCamoyte(string ApiUrl, string ApiUserName, string ApiPassword)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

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

        #region  ApiCamoyte - 2-ObtenerAutorizaciones
        private void ApiCamoyte_ObtenerAutorizaciones_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string Filtro = btn.Tag.ToString();
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
            try
            {
                ApiCamoyte_ObtenerAutorizaciones(ApiUrl, ApiUserName, ApiPassword, Filtro);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_ObtenerAutorizaciones(string ApiUrl, string ApiUserName, string ApiPassword, string Filtro)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
                    string codDrog = loginResponse.CodDrog;
                    string Token = loginResponse.token;
                    string fcomu = "20250912";
                        //DateTime.Now.ToString("yyyyMMdd");
                    string endpoint = $"Autorizaciones/autorizaciones?fcomu={fcomu}&oper={Filtro}";
                    List<Bdl256.ApiCamoyte.Autorizacion> coleccion = await apiService.PostAsync<object, List<Autorizacion>>(endpoint, new { });
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.Convenio.ToString() + "-" +
                            data.NroAfiliado.ToString() + " - " + data.Farmacia.ToString() +
                            " - " + data.Archivo.ToString() + " - " 
                            + data.Troquel1.ToString() + data.Troquel2.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("AUTORIZACIONES", strcoleccion);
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
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }
        #endregion

        #region  ApiCamoyte - 11.1-Padron de Medicamentos
        private void ApiCamoyte_PadronMedicamentos_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string Filtro = btn.Tag.ToString();
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
            try
            {
                ApiCamoyte_PadronMedicamentos(ApiUrl, ApiUserName, ApiPassword, Filtro);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_PadronMedicamentos(string ApiUrl, string ApiUserName, string ApiPassword, string Filtro)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);
                if (loginResponse != null)
                {
                    List<Bdl256.ApiCamoyte.Medicament> coleccion = new List<Bdl256.ApiCamoyte.Medicament>();
                    string EndPoint = "";
                    if (String.IsNullOrEmpty(Filtro))
                        EndPoint = "Padrones/Medicamentos";
                    else
                        EndPoint = $"Padrones/Medicamentos/filtros?gtin={Filtro}";
                    coleccion = await apiService.GetAsync<List<Bdl256.ApiCamoyte.Medicament>>(EndPoint);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.GTIN.ToString()+ "-" +
                            data.Medicamento.ToString() + " - " + data.Presentacion.ToString() +
                            " - " + data.GTIN.ToString() + " - " + data.Troquel.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("MEDICAMENTOS", strcoleccion);
                }
                else
                {
                    ShowError(ApiUrl);
                }
            }
            catch (Exception ex)
            {
                ShowError(ApiUrl, ex);
            }
            //try
            //{
            //    var apiService = new Bdl256.ApiService(ApiUrl);
            //    var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

            //    if (loginResponse != null)
            //    {
            //        List<Bdl256.ApiCamoyte.Medicament> coleccion = await apiService.GetAsync<List<Bdl256.ApiCamoyte.Medicament>>("Padrones/Medicamentos");
            //        int items = 0;
            //        string strcoleccion = "";
            //        foreach (var medicamento in coleccion)
            //        {
            //            strcoleccion += medicamento.Medicamento.ToString() + " - " + medicamento.Presentacion.ToString() +
            //                " - " + medicamento.GTIN.ToString() + " - " + medicamento.Troquel.ToString()
            //                + Environment.NewLine;
            //            items++;
            //            if (items > 10) break;
            //        }
            //        Wpf256.CustomControls.TaskDialog.Show("MEDICAMENTOS", strcoleccion);
            //    }
            //    else
            //    {
            //        Wpf256.CustomControls.TaskDialog.ShowWarning("LOGIN FAILED" +
            //            Environment.NewLine + Environment.NewLine + "API: " + ApiUrl +
            //            Environment.NewLine + "UserName: " + ApiUserName +
            //            Environment.NewLine + "Password: " + ApiPassword);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
            //        Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            //}
        }
        #endregion

        #region  ApiCamoyte - 11.2-Padron de Farmacias
        private void ApiCamoyte_PadronFarmacias_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string Filtro = btn.Tag.ToString();
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
            try
            {
                ApiCamoyte_PadronFarmacias(ApiUrl, ApiUserName, ApiPassword, Filtro);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }
        private async void ApiCamoyte_PadronFarmacias(string ApiUrl, string ApiUserName, string ApiPassword, string Filtro)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);
                if (loginResponse != null)
                {
                    List<Bdl256.ApiCamoyte.Farmacia> coleccion = new List<Bdl256.ApiCamoyte.Farmacia>();
                    string EndPoint = "";
                    if (String.IsNullOrEmpty(Filtro))
                        EndPoint = "Padrones/Farmacias";
                    else
                        EndPoint = $"Padrones/Farmacias/filtros?gln={Filtro}";
                    coleccion = await apiService.GetAsync<List<Bdl256.ApiCamoyte.Farmacia>>(EndPoint);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.codFar.ToString() + " - " + data.gln.ToString() +
                            " - " + data.convenio.ToString() + " - " + data.farmacia.ToString()
                            +Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("FARMACIAS", strcoleccion);
                }
                else
                {
                    ShowError(ApiUrl);
                }
            }
            catch (Exception ex)
            {
                ShowError(ApiUrl, ex);
            }
        }
        #endregion

        #region  ApiCamoyte - 11.3-Padron de Convenios
        private void ApiCamoyte_PadronConvenios_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string Filtro = btn.Tag.ToString();
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
            string ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
            string ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
            try
            {
                ApiCamoyte_PadronConvenios(ApiUrl, ApiUserName, ApiPassword, Filtro);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }
        private async void ApiCamoyte_PadronConvenios(string ApiUrl, string ApiUserName, string ApiPassword, string Filtro)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);
                if (loginResponse != null)
                {
                    List<Bdl256.ApiCamoyte.Convenio> coleccion = new List<Bdl256.ApiCamoyte.Convenio>();
                    string EndPoint = "";
                    if (String.IsNullOrEmpty(Filtro))
                        EndPoint = "Padrones/Convenios";
                    else
                        EndPoint = $"Padrones/Convenios/filtros?codOper={Filtro}";
                    coleccion = await apiService.GetAsync<List<Bdl256.ApiCamoyte.Convenio>>(EndPoint);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.cod_Oper.ToString() + " - " + data.convenio.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("CONVENIOS", strcoleccion);
                }
                else
                {
                    ShowError(ApiUrl);
                }
            }
            catch (Exception ex)
            {
                ShowError(ApiUrl, ex);
            }
        }
        #endregion

        #region ShowError
        private void ShowError(string ApiUrl, Exception ex = null)
        {
            if (ex == null)
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl);
            else
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
        }
        #endregion
    }
}