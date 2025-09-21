using Bdl256;
using Bdl256.ApiCamoyte;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256;
using static System.Net.WebRequestMethods;

namespace App256
{
    public partial class ucTesting0 : Wpf256.bcChildWindow
    {
        private string ApiUrl;
        private string ApiUserName;
        private string ApiPassword;
        public ucTesting0()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            addressTextBox.Text = "https://www.google.com/search?sca_esv=cdd4458fa27f824d&rlz=1C1CHBF_esAR1027AR1027&sxsrf=AE3TifOVNunzV1162pc2oA729I0cWosOgQ:1757988095047&udm=2&fbs=AIIjpHx4nJjfGojPVHhEACUHPiMQht6_BFq6vBIoFFRK7qchKEWEvuc0Hbw31oEI7c8o3y4MyqtV5m4rLCGDMco7dQbsONdCIMLjZ0gi6g9hpm4RRs3ExczHjQA8WiV4X1AFUY2a6CEe0GIKjGGw3t6GUt5Lj8WKggGxViK8qUvuVHuRcvfyphFivrexzCvKQZQG7vAmSnwxkxOHud4d11COeGZPJlJYZQ&q=piranesi+grabados&sa=X&ved=2ahUKEwimxLL_l9yPAxXhrJUCHZgKCIAQtKgLegQIIxAB&biw=1920&bih=919&dpr=1";
            ApiUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteTest"];
            ApiUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestUserName"];
            ApiPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteTestPassword"];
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
            ApiCamoyte_LoginApiCamoyte(ApiUrl, ApiUserName, ApiPassword);
        }

        private void ApiCamoyte_ProdButton_Click(object sender, RoutedEventArgs e)
        {
            string ApiProdUrl = System.Configuration.ConfigurationManager.AppSettings["apiUrlCamoyteProd"];
            string ApiProdUserName = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteProdUserName"];
            string ApiProdPassword = System.Configuration.ConfigurationManager.AppSettings["apiCamoyteProdPassword"];
            ApiCamoyte_LoginApiCamoyte(ApiProdUrl, ApiProdUserName, ApiProdPassword);
        }

        private async void ApiCamoyte_LoginApiCamoyte(string ApiUrl, string ApiUserName, string ApiPassword)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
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

        #region  ApiCamoyte - 2-ObtenerAutorizaciones Parámetros de la Solicitud (Query String) 3-ConfirmarAutorizaciones Cuerpo de la Solicitud (Request Body) 10-Notificaciones - Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_ObtenerAutorizaciones_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);  
            try
            {
                ApiCamoyte_ObtenerAutorizaciones(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_ObtenerAutorizaciones(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {

                    string Token = loginResponse.token;
                    string fcomu = "20250912"; //DateTime.Now.ToString("yyyyMMdd");

                    #region obtener autorizaciones
                    //Debido a que la api de camoyte ingnora completamente el body, los parametroes solo lo esperan por url
                    //(query string), por eso para usar PostAsync debo agregar los parametros en la endpoint
                    //si quiero enviar directamente la clase request tengo que usar PostWithQueryAsync que internamente
                    //modifica la url del endpoint
                    //Ignoran completamente el body es incorrecto según el estándar HTTP, 
                    //pero es común en sistemas heredados o mal implementados


                    //string endpoint = $"Autorizaciones/autorizaciones?fcomu={fcomu}&oper={Oper}";
                    //List<Bdl256.ApiCamoyte.AutorizacionResponse> coleccion = await apiService.PostAsync<object, List<AutorizacionResponse>>(endpoint, new { });

                    var request = new AutorizacionRequest
                    {
                        oper = 5,
                        fcomu = fcomu,
                    };
                    string endpoint = "Autorizaciones/autorizaciones";
                    List<AutorizacionResponse> coleccion = await apiService
                        .PostWithQueryAsync<AutorizacionRequest, List<AutorizacionResponse>>(endpoint, request);

                    string strcoleccion = "";
                    int items = 0;
                    List<Bdl256.ApiCamoyte.AutorizacionResponse> confirmar = new List<AutorizacionResponse>();
                    foreach (var data in coleccion.Where(x=>x.AlfaBeta1!=""))
                    {
                        strcoleccion += data.Convenio.ToString() + "-" + data.ID.ToString() + "-" +
                            data.NroAfiliado.ToString() + " - " + data.Farmacia.ToString() +
                            " - " + data.Archivo.ToString() + " - " 
                            + data.Troquel1.ToString() + data.Troquel2.ToString()
                            + Environment.NewLine;
                        items++;
                        confirmar.Add(data);
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("AUTORIZACIONES RECIBIDAS", strcoleccion);
                    #endregion

                    #region confirmar autorizaciones obtenidas
                    int[] ids = confirmar.Select(x => x.ID).ToArray();
                    var requestObj = new Bdl256.ApiCamoyte.AutorizacionConfirmarRequest() { ids = ids };
                    var requestList = new List<Bdl256.ApiCamoyte.AutorizacionConfirmarRequest> { requestObj };
                    endpoint = "Autorizaciones/confirmar";
                    List<Bdl256.ApiCamoyte.AutorizacionConfirmadaResponse> colconf =
                        await apiService.PostAsync<List<Bdl256.ApiCamoyte.AutorizacionConfirmarRequest>, List<Bdl256.ApiCamoyte.AutorizacionConfirmadaResponse>>(endpoint, requestList);
                    strcoleccion = "";
                    foreach (var data in colconf)
                    {
                        strcoleccion += data.ID.ToString() + "-" +
                            data.Receta.ToString() + " - " + data.Estado.ToString()
                            + Environment.NewLine;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("AUTORIZACIONES CONFIRMADAS", strcoleccion);
                    #endregion

                    #region Notificaciones
                    List<NotificacionRequest> requestNotif = new List<NotificacionRequest>();
                    items = 0;
                    foreach (var data in colconf)
                    {
                        NotificacionRequest item = new NotificacionRequest();
                        item.CodDrog=loginResponse.CodDrog;
                        item.Oper=Oper;
                        item.IdAutorizacion = data.ID;
                        item.Receta = data.Receta;
                        item.FechaTope = "20250811";
                        item.RP = 1;
                        int alfabeta=0;
                        int cantidad=0;
                        foreach (var auto in coleccion.Where(x=>x.Receta==item.Receta))
                        {
                            alfabeta = Convert.ToInt32(auto.AlfaBeta1.ToString());
                            cantidad = Convert.ToInt32(auto.Cantidad1.ToString());
                        }
                        item.AlfaBeta=alfabeta;
                        item.Cantidad = cantidad;
                        requestNotif.Add(item); 
                        items++;    
                        if (items > 5) break;
                    }
                    endpoint = "Notificaciones/NotificacionesAutorizadas";
                    List<NotificacionResponse> colnotif = await apiService.PostAsync<List<NotificacionRequest>, List<NotificacionResponse>>(endpoint, requestNotif);
                    strcoleccion = "";
                    items = 0;
                    foreach (var data in colnotif)
                    {
                        strcoleccion += data.Estado.ToString() + "-" + data.Id.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("NOTIFICACIONES", strcoleccion);
                    #endregion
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

        #region  ApiCamoyte - 4-Entregas Remitos - Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_EntregasRemitos_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);
            try
            {
                ApiCamoyte_EntregasRemitos(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_EntregasRemitos(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);
                if (loginResponse != null)
                {
                    string EndPoint = "Entregas/EntregasRemitos";
                    Bdl256.ApiCamoyte.Data oDal = new Data();
                    var requestList=oDal.GetRemitosEntregas(loginResponse.CodDrog.ToString(), Oper.ToString());
                    List<Bdl256.ApiCamoyte.RemitoEntregaResponse> coleccion =
                        await apiService.PostAsync<List<Bdl256.ApiCamoyte.RemitoEntregaRequest>, List<Bdl256.ApiCamoyte.RemitoEntregaResponse>>(EndPoint, requestList);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.Estado.ToString() + "-" +
                            data.Receta.ToString() + " - " + data.Remito.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("ENTREGA DE REMITOS", strcoleccion);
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

        #region  ApiCamoyte - 5-Anulaciones * Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_Anulaciones_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);
            try
            {
                ApiCamoyte_Anulaciones(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_Anulaciones(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);
                if (loginResponse != null)
                {
                    string EndPoint = "Entregas/Anulaciones";
                    Bdl256.ApiCamoyte.Data oDal = new Data();
                    var requestList = oDal.GetAnulaciones(loginResponse.CodDrog, Oper);
                    List<Bdl256.ApiCamoyte.AnulacionResponse> coleccion =
                        await apiService.PostAsync<List<Bdl256.ApiCamoyte.AnulacionRequest>, List<Bdl256.ApiCamoyte.AnulacionResponse>>(EndPoint, requestList);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.Estado.ToString() + "-" +
                            data.Receta.ToString() + " - " + data.RemitoAnulado.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("ANULACION DE REMITOS", strcoleccion);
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

        #region  ApiCamoyte - 6-Remitos Pendientes - Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_RemitosPendientes_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);
            try
            {
                ApiCamoyte_RemitosPendientes(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_RemitosPendientes(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
                    string FechaDesde = "2024-09-01";
                    string FechaHasta = "2024-09-17";
                    RemitoPendienteRequest request = new RemitoPendienteRequest()
                    {
                        CodDrog = 123,
                        Oper = 5,
                        FechaComunicacionDesde = FechaDesde,
                        FechaComunicacionHasta = FechaHasta
                    };
                    string endpoint = "Entregas/RemitosPendientesdeEntregas";
                    List<RemitoPendienteResponse> coleccion = await apiService.PostAsync<RemitoPendienteRequest, List<RemitoPendienteResponse>>(endpoint, request);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.Receta.ToString() + "-" +
                            data.NroAfiliado.ToString() + " - " + data.Afiliado.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("REMITOS PENDIENTE DE ENTREGA", strcoleccion);
                }
                else
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("LOGIN FAILED" +
                        Environment.NewLine + Environment.NewLine + "API: " + ApiUrl +
                        Environment.NewLine + "UserName: " + ApiUserName +
                        Environment.NewLine + "Password: " + ApiPassword);
                }
            }
            catch (ApiException ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }
        #endregion

        #region  ApiCamoyte - 7-Trazabilidad - Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_Trazabilidad_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);
            try
            {
                ApiCamoyte_Trazabilidad(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_Trazabilidad(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);
                if (loginResponse != null)
                {
                    string EndPoint = "Trazabilidad/TrazabilidadRegistros";
                    Bdl256.ApiCamoyte.Data oDal = new Data();
                    var requestList = oDal.GetTrazabilidad(loginResponse.CodDrog, Oper);
                    List<Bdl256.ApiCamoyte.TrazabilidadResponse> coleccion =
                        await apiService.PostAsync<List<Bdl256.ApiCamoyte.TrazabilidadRequest>, List<Bdl256.ApiCamoyte.TrazabilidadResponse>>(EndPoint, requestList);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.Estado.ToString() + "-" +
                            data.Receta.ToString() + " - " + data.Serie.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("TRAZABILIDAD", strcoleccion);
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

        #region  ApiCamoyte - 8-Trazabilidad Pendientes - Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_TrazabilidadPendientes_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);
            try
            {
                ApiCamoyte_TrazabilidadPendientes(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_TrazabilidadPendientes(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
                    string FechaDesde = "2024-09-01";
                    string FechaHasta = "2024-09-17";
                    TrazabilidadPendienteRequest request = new TrazabilidadPendienteRequest()
                    {
                        CodDrog = 123,
                        Oper = 5,
                        FechaComunicacionDesde = FechaDesde,
                        FechaComunicacionHasta = FechaHasta
                    };
                    string endpoint = "Trazabilidad/PendientesTrazabilidad";
                    List<TrazabilidadPendienteResponse> coleccion = await apiService.PostAsync<TrazabilidadPendienteRequest, List<TrazabilidadPendienteResponse>>(endpoint, request);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.Receta.ToString() + "-" +
                            data.Medicamento1.ToString() + " - " + data.Cantidad1.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    if (string.IsNullOrEmpty(strcoleccion)) strcoleccion = "NO SE OBTUBIERON REGISTROS";
                    Wpf256.CustomControls.TaskDialog.Show("TRAZABILIADA PENDIENTE", strcoleccion);
                }
                else
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("LOGIN FAILED" +
                        Environment.NewLine + Environment.NewLine + "API: " + ApiUrl +
                        Environment.NewLine + "UserName: " + ApiUserName +
                        Environment.NewLine + "Password: " + ApiPassword);
                }
            }
            catch (ApiException ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }
        #endregion

        #region  ApiCamoyte - 9-Imagenes - Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_Imagenes_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);
            try
            {
                ApiCamoyte_Imagenes(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_Imagenes(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
                    Bdl256.ApiCamoyte.Data oDal = new Data();
                    var requestList = oDal.GetImagenesRemitos(loginResponse.CodDrog, Oper);
                    string endpoint = "Imagenes/ImagenesRemitos";
                    ImagenResponse response = await apiService.PostAsync<List<ImagenRequest>, ImagenResponse>(endpoint, requestList);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in response.Respuesta)
                    {
                        strcoleccion += data.Estado.ToString() + "-" +
                            data.Receta.ToString() + " - " + data.NroComprobante.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("IMAGENES REMITOS", strcoleccion);
                }
                else
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("LOGIN FAILED" +
                        Environment.NewLine + Environment.NewLine + "API: " + ApiUrl +
                        Environment.NewLine + "UserName: " + ApiUserName +
                        Environment.NewLine + "Password: " + ApiPassword);
                }
            }
            catch (ApiException ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }
        #endregion

        #region  ApiCamoyte - 10-Notificaciones - Cuerpo de la Solicitud (Request Body)
        private void ApiCamoyte_Notificaciones_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            int Oper = Convert.ToInt32(((Button)btn).Tag);
            try
            {
                ApiCamoyte_Notificaciones(ApiUrl, ApiUserName, ApiPassword, Oper);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }

        private async void ApiCamoyte_Notificaciones(string ApiUrl, string ApiUserName, string ApiPassword, int Oper)
        {
            try
            {
                var apiService = new Bdl256.ApiService(ApiUrl);
                var loginResponse = await apiService.LoginAsync<Bdl256.ApiCamoyte.LoginResponse>(ApiUserName, ApiPassword);

                if (loginResponse != null)
                {
                    Bdl256.ApiCamoyte.Data oDal = new Data();
                    var requestList = oDal.GetNotificaciones(loginResponse.CodDrog, Oper);
                    string endpoint = "Notificaciones/NotificacionesAutorizadas";
                    List<NotificacionResponse> coleccion = await apiService.PostAsync<List<NotificacionRequest>, List<NotificacionResponse>>(endpoint, requestList);
                    string strcoleccion = "";
                    int items = 0;
                    foreach (var data in coleccion)
                    {
                        strcoleccion += data.Estado.ToString() + "-" + data.Id.ToString()
                            + Environment.NewLine;
                        items++;
                        if (items > 20) break;
                    }
                    Wpf256.CustomControls.TaskDialog.Show("NOTIFICACIONES", strcoleccion);
                }
                else
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("LOGIN FAILED" +
                        Environment.NewLine + Environment.NewLine + "API: " + ApiUrl +
                        Environment.NewLine + "UserName: " + ApiUserName +
                        Environment.NewLine + "Password: " + ApiPassword);
                }
            }
            catch (ApiException ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("PROCESS FAILED" +
                    Environment.NewLine + Environment.NewLine + "API: " + ApiUrl, ex);
            }
        }
        #endregion

        #region  ApiCamoyte - 11.1-Padron de Medicamentos - Parámetros de la Solicitud (Query String)
        private void ApiCamoyte_PadronMedicamentos_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string Filtro = btn.Tag.ToString();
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
                    List<Bdl256.ApiCamoyte.MedicamentoResponse> coleccion = new List<Bdl256.ApiCamoyte.MedicamentoResponse>();
                    string EndPoint = "";
                    if (String.IsNullOrEmpty(Filtro))
                        EndPoint = "Padrones/Medicamentos";
                    else
                        EndPoint = $"Padrones/Medicamentos/filtros?gtin={Filtro}";
                    coleccion = await apiService.GetAsync<List<Bdl256.ApiCamoyte.MedicamentoResponse>>(EndPoint);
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
        }
        #endregion

        #region  ApiCamoyte - 11.2-Padron de Farmacias - Parámetros de la Solicitud (Query String)
        private void ApiCamoyte_PadronFarmacias_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string Filtro = btn.Tag.ToString();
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
                    List<Bdl256.ApiCamoyte.FarmaciaResponse> coleccion = new List<Bdl256.ApiCamoyte.FarmaciaResponse>();
                    string EndPoint = "";
                    if (String.IsNullOrEmpty(Filtro))
                        EndPoint = "Padrones/Farmacias";
                    else
                        EndPoint = $"Padrones/Farmacias/filtros?gln={Filtro}";
                    coleccion = await apiService.GetAsync<List<Bdl256.ApiCamoyte.FarmaciaResponse>>(EndPoint);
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

        #region  ApiCamoyte - 11.3-Padron de Convenios - Parámetros de la Solicitud (Query String)
        private void ApiCamoyte_PadronConvenios_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string Filtro = btn.Tag.ToString();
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
                    List<Bdl256.ApiCamoyte.ConvenioResponse> coleccion = new List<Bdl256.ApiCamoyte.ConvenioResponse>();
                    string EndPoint = "";
                    if (String.IsNullOrEmpty(Filtro))
                        EndPoint = "Padrones/Convenios";
                    else
                        EndPoint = $"Padrones/Convenios/filtros?codOper={Filtro}";
                    coleccion = await apiService.GetAsync<List<Bdl256.ApiCamoyte.ConvenioResponse>>(EndPoint);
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