using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Markup;
using Microsoft.Web.WebView2.Core;

namespace Wpf256
{
    /// <summary>
    /// Clase Base Application
    /// </summary>
    public class bcApplication : System.Windows.Application
    {
        #region Properties
        public static bool AppTesting = System.Configuration.ConfigurationManager.AppSettings["apptesting"].ToLower() == "false" ? false : true;
        public static bool AppPdf = System.Configuration.ConfigurationManager.AppSettings["apppdf"].ToLower() == "false" ? false : true;
        public static bool DebugTesting = false;
        public static bool AfipTesting = false;
        public static bool IsLoadMenu = false;
        public static string _UserLog = "";
        public static string _Theme = "";
        public static string _ComputerName = "";
        public static string _PDFPrinterInstalled = null;
        public static Edl256.cmUser _oUserLog = new Edl256.cmUser();
        public static List<Edl256.edPermission> _oPermissions = new List<Edl256.edPermission>();
        public static List<Edl256.enKeyBinding> _oKeyBindings = new List<Edl256.enKeyBinding>();
        public static List<Edl256.edFileTypeMe> _oFileTypesMe = new List<Edl256.edFileTypeMe>();
        public static Edl256.Srv.Service Service = new Edl256.Srv.Service();
        public static int _OpenForms = 0;
        public static bool _ShowLogin = false;
        public static bool _Login = false;
        public static bool _Cascade = false;
        public static string Cuit = System.Configuration.ConfigurationManager.AppSettings["EmpresaCUIT"];
        public static int IvaID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["EmpresaIvaID"]);
        public static bool LastKeyEnter = false;
        public static bool IsValFocus = false;
        public static bool MenuTouchStyle = System.Configuration.ConfigurationManager.AppSettings["MenuTouchStyle"] == "false" ? false : true;
        public static int MenuTouchColumn = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MenuTouchColumn"]);
        public static double MenuFlyHeight = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyHeight"]);
        public static double PanelFlyHeight = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyHeight"]);
        public static double MenuFlyWidthL = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyWidthL"]);
        public static double MenuFlyWidthR = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyWidthR"]);
        public static double ReportFormWidth;
        public static double ReportFormHeight;
        public static List<Edl256.edScreenResolution> AllResolutions = new List<Edl256.edScreenResolution>();
        public static List<Edl256.edScreenResolution> ScreenResolutions = new List<Edl256.edScreenResolution>();
        public static int ScreenResolutionIndex = 0;
        public static double ReportHeaderColumnHeight = 220;
        public static double ReportTotalColumnHeight = 250;
        public static System.Drawing.Color ReportHeaderColumnBackColor = System.Drawing.Color.DimGray;
        public static System.Windows.Media.Brush ReportHeaderBackground = System.Windows.Media.Brushes.Black;
        public static System.Windows.Media.Brush ReportHeaderForeground = System.Windows.Media.Brushes.White;
        public static int MilliSecondHumanKeyPress = 60;
        public static string HelpDat = System.Configuration.ConfigurationManager.AppSettings["HelpDat"];
        public static string HelpInf = System.Configuration.ConfigurationManager.AppSettings["HelpInf"];
        public static string HelpIso = System.Configuration.ConfigurationManager.AppSettings["HelpIso"];
        public static string HelpApp = System.Configuration.ConfigurationManager.AppSettings["HelpApp"];
        public static double ScreenWorkAreaHeight;
        public static double ScreenWorkAreaWidth;
        public static int ScreenNumber;
        public static double WinBrowserWidth = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["WinBrowserWidth"]);
        public static double WinBrowserHeight = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["WinBrowserHeight"]);
        #endregion

        /// <summary>
        /// Al iniciar la apliacion seteara la imagen del splash y lo mostrara
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            #region SetCulture
            var vCulture = new CultureInfo("es-AR");
            Thread.CurrentThread.CurrentCulture = vCulture;
            Thread.CurrentThread.CurrentUICulture = vCulture;
            CultureInfo.DefaultThreadCurrentCulture = vCulture;
            CultureInfo.DefaultThreadCurrentUICulture = vCulture;
            FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));
            #endregion

            EventManager.RegisterClassHandler(typeof(TextBox),
                TextBox.GotFocusEvent,
                new RoutedEventHandler(TextBox_GotFocus));
            EventManager.RegisterClassHandler(typeof(TextBox),
                TextBox.MouseDoubleClickEvent,
                new RoutedEventHandler(TextBox_MouseDoubleClick));
            base.OnStartup(e);
            _ComputerName = System.Environment.GetEnvironmentVariable("COMPUTERNAME");
            ShowSplash();
        }

        #region Evento Global MouseDoubleClick TextBox
        /// <summary>
        /// Al hacer doble click en todos los textbox de la aplicacion 
        /// limpiara su contenido 
        /// alcanza tambien a los textbox contenido en un combobox
        /// maskedtextbox, datepicker, etc
        /// utilizo tab="0" en bctextboxinteger o bctextboxdecimal
        /// porque si utilizo "" da error de conversion
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextBox_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            try
            {

                TextBox txt = (TextBox)sender;
                if (!txt.IsReadOnly)
                {
                    string tag = "";
                    (sender as TextBox).Text = tag;
                    Binding myBinding = BindingOperations.GetBinding(txt, TextBox.TextProperty);
                    if (myBinding != null)
                    {
                        Edl256.InpcHelper.ResetProperty((Edl256.cmBaseINPC)txt.DataContext, myBinding.Path.Path);
                    }
                }
            }
            catch (Exception ex)
            {
                string toto = ex.Message;
            }
        }
        #endregion

        #region Evento Global GotFocus TextBox
        /// <summary>
        /// Al recibir el foco en todos los textbox de la aplicacion 
        /// seleccionara todo el texto
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (IsValFocus)
                {
                    e.Handled = true;
                }
                (sender as TextBox).SelectAll();
                IsValFocus = false;
            }
            catch { }
        }
        #endregion

        #region Evento Global TextChange TextBox
        /// <summary>
        /// Al recibir el foco en todos los textbox de la aplicacion 
        /// seleccionara todo el texto
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TextBox_TextChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                if (IsValFocus)
                {
                    e.Handled = true;
                }
                (sender as TextBox).SelectAll();
                IsValFocus = false;
            }
            catch { }
        }
        #endregion

        #region Splash
        private void ShowSplash()
        {
            try
            {
                if (Environment.UserDomainName.ToUpper() == System.Configuration.ConfigurationManager.AppSettings["testdomain"]
                || Environment.UserDomainName.ToUpper() == "WS01"
                || Environment.UserDomainName.ToUpper() == "WS02"
                || Environment.UserDomainName.ToUpper() == "DESKTOP-TBG0O6R")
                {
                    DebugTesting = true;
                    AppTesting = true;
                }
                string SQLconstring = System.Configuration.ConfigurationManager.AppSettings["SQLconstring"];
                if (!String.IsNullOrEmpty(SQLconstring) && SQLconstring.Contains("Database=256ERP"))
                {
                    AppTesting = false;
                    AfipTesting = false;
                }
                else
                    AfipTesting = AppTesting;
                if(System.Configuration.ConfigurationManager.AppSettings["appprodvpn"] =="true")
                {
                    AppTesting = false;
                    AfipTesting = false;
                }
                //if(System.Configuration.ConfigurationManager.AppSettings["appsplash"] != "")
                //{
                //    string EntryAssembly = Assembly.GetEntryAssembly().GetName().Name;
                //    SplashScreen sp = new SplashScreen("Resources/" + System.Configuration.ConfigurationManager.AppSettings["appsplash"]);
                //    sp.Show(false);
                //    Thread.Sleep(2000);
                //    sp.Close(new TimeSpan(0, 0, 3));
                //}
                //else
                //{
                //    string ExecutingAssembly = Assembly.GetExecutingAssembly().GetName().Name;
                //    var assembly = Assembly.Load(ExecutingAssembly);
                //    SplashScreen sp = new SplashScreen(assembly, "Resources/Splash256Bytes.png");
                //    sp.Show(false);
                //    Thread.Sleep(2000);
                //    sp.Close(new TimeSpan(0, 0, 3));
                //}
                string EntryAssembly = Assembly.GetEntryAssembly().GetName().Name;
                string ExecutingAssembly = Assembly.GetExecutingAssembly().GetName().Name;
                string SplashImage = System.Configuration.ConfigurationManager.AppSettings["appsplash"] != "" ?
                    System.Configuration.ConfigurationManager.AppSettings["appsplash"] : "Splash256Bytes.png";
                string AssemblyName = System.Configuration.ConfigurationManager.AppSettings["appsplash"] != "" ?
                    EntryAssembly : ExecutingAssembly;
                var assembly = Assembly.Load(AssemblyName);
                SplashScreen sp = new SplashScreen(assembly, "Resources/" + SplashImage);
                sp.Show(false);
                Thread.Sleep(2000);
                sp.Close(new TimeSpan(0, 0, 3));
            }
            catch (Exception) { }
        }
        #endregion

        public static string GetEnviromentUser()
        {
            return Environment.UserName.ToUpper() == "MARCELOCORNEJO" ? "MARCELO.CORNEJO" : Environment.UserName.ToUpper();
        }
    }
}
