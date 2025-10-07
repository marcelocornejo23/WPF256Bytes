using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Globalization;
using System.Threading;
using System.Drawing;
using System.Windows.Threading;
using System.Deployment.Application;
using System.Windows.Navigation;
using System.Security.AccessControl;
using System.Management;
using System.Management.Instrumentation;
using IWshRuntimeLibrary;

namespace Wpf256
{
    public class bcMainWindow : Window
    {
        //public static DispatcherTimer _Timer = new DispatcherTimer();
        private static ResourceDictionary currentResourceDictionary;
        public bool SetScreenLogin = false;
        public List<Edl256.cmDocLink> ColDocLinks = new List<Edl256.cmDocLink>();
        private bool btnApp = false;

        #region Constructor
        /// <summary>
        /// Establece Enventos y Propiedad de la Ventana.
        /// Coleccion de Recursos, Tema del Usuario.
        /// Titulo de la aplicacion, Version, Icono.
        /// </summary>
        public bcMainWindow()
        {
            var timer = new DispatcherTimer
                (
                    TimeSpan.FromMinutes(0.1),
                    DispatcherPriority.ApplicationIdle,
                    (s, e) => { TimerApplication(); },
                    Application.Current.Dispatcher
                );

            //MouseMove += bcMainWindow_MouseMove;
            //_Timer.Tick += Timer_Tick;
            //_Timer.Interval = TimeSpan.FromMinutes(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["apptimer"]));
            Loaded += OnLoaded;
            MouseLeftButtonDown += OnMouseLeftButtonDown;
            GetResources();
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.IO.FileInfo fileInfo = new System.IO.FileInfo(assembly.Location);
            DateTime lastModified = fileInfo.LastWriteTime;
            SetTitle();
            Tag = System.Configuration.ConfigurationManager.AppSettings["companyname"];
            GetThemeByUser(bcApplication.GetEnviromentUser());
            SetService(Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("ServiceID")));
        }
        #endregion

        #region Resources
        /// <summary>
        /// Obtiene los Archivos de Recursos de la Aplicacion
        /// </summary>
        private void GetResources()
        {
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesBaseControl.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesListView.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesButton.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesExpander.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesCheckBox.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesComboBox.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesListBox.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesDataGrid.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesDatePicker.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesLabel.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesProgressBar.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesTabControl.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesTextBlock.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesTextBox.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesToolTip.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesCustomControls.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesFlyout.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesScrollViewer.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesWindow.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesWindowChild.xaml", UriKind.Relative) });
        }
        #endregion

        #region Loaded
        /// <summary>
        /// Establece la dimension de la ventana y muestra la ventan de login
        /// </summary>
        public void OnLoaded(object sender, RoutedEventArgs e)
        {
            string helpappbutton = System.Configuration.ConfigurationManager.AppSettings["HelpApp"].ToString().ToLower();
            Button btn = (Button)this.Template.FindName("btnHelpApp", this);
            if (btn != null)
            {
                btn.Visibility = helpappbutton != "true" ? Visibility.Collapsed : Visibility.Visible;
                btnApp = helpappbutton != "true" ? false : true;
            }
            CreateShortcut();
            int tooltipduration = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["tooltipduration"]);
            ToolTipService.ShowDurationProperty.OverrideMetadata(
                typeof(DependencyObject), new FrameworkPropertyMetadata(Int32.MaxValue));
            ScreenHelper.SetScreenResolutions();
            ScreenHelper.SetWindowResolution(this);
            DisplayLoginScreen();
        }
        #endregion

        #region GetThemeByUser
        /// <summary>
        /// Obtiene el Tema establecido por el usuario
        /// </summary>
        /// <param name="UserLog">Nombre de Usuario Logueado en la Aplicacion</param>
        private void GetThemeByUser(string UserLog)
        {
            string themeXamlFileName = @"";
            Brl256.brThemes oBrl = new Brl256.brThemes();
            try
            {
                string RetVal = oBrl.GetThemeByUser(UserLog).Trim();
                themeXamlFileName = (RetVal.IndexOf("*") > 0 ? RetVal.Substring(0, RetVal.IndexOf("*") - 1) : "").Trim();
                bcApplication._oUserLog.Resolution = RetVal.IndexOf("*") + 1 != RetVal.LastIndexOf("*") ?
                    RetVal.Substring(RetVal.IndexOf("*") + 1, RetVal.LastIndexOf("*") - RetVal.IndexOf("*") - 1) : "";
                bcApplication._oUserLog.FormZoom = BaseHelper.ConvertToInt32(RetVal.Substring(RetVal.LastIndexOf("*") + 1, 3));
            }
            catch
            {
                themeXamlFileName = "";
            }
            finally
            {
                oBrl = null;
            }
            if (themeXamlFileName.Length == 0 || System.Configuration.ConfigurationManager.AppSettings["apptesting"] == "true")
                themeXamlFileName = System.Configuration.ConfigurationManager.AppSettings["apptheme"];
            ResourceDictionary skin = new ResourceDictionary();
            skin.Source = new Uri(@"/Wpf256;component/Themes/Skins/Skin" + themeXamlFileName + ".xaml", UriKind.Relative);
            Application.Current.Resources.MergedDictionaries[0] = skin;
            bcApplication._Theme = themeXamlFileName;
            ResourceDictionary them = new ResourceDictionary();
            them.Source = new Uri(@"/Wpf256;component/Themes/ThemeBase.xaml", UriKind.Relative);
            Application.Current.Resources.MergedDictionaries[1] = them;
        }
        #endregion

        #region Servicio
        private void SetService(int ServiceID)
        {
            if (ServiceID != 0)
            {
                Brl256.Srv.brServices oSrv = new Brl256.Srv.brServices();
                try
                {
                    bcApplication.Service.ServiceID = ServiceID;
                    oSrv.GetServiceParams(bcApplication.Service, bcApplication._UserLog);
                    if (bcApplication.AppTesting)
                        bcApplication.Service.Testing = bcApplication.AppTesting;
                }
                catch (Exception ex)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(ex);
                }
                finally
                {
                    oSrv = null;
                }
            }
        }
        #endregion

        #region GetUser
        private void GetUser(string UserLog)
        {
            string themeXamlFileName = @"";
            Brl256.brUsers oBrl = new Brl256.brUsers();
            try
            {
                bcApplication._oUserLog = oBrl.GetData(UserLog);
                SetTitle();
                themeXamlFileName = bcApplication._oUserLog.ThemeSkin;
                if (themeXamlFileName.Length == 0 || System.Configuration.ConfigurationManager.AppSettings["apptesting"] == "true")
                    themeXamlFileName = System.Configuration.ConfigurationManager.AppSettings["apptheme"];
                ResourceDictionary skin = new ResourceDictionary();
                skin.Source = new Uri(@"/Wpf256;component/Themes/Skins/Skin" + themeXamlFileName + ".xaml", UriKind.Relative);
                Application.Current.Resources.MergedDictionaries[0] = skin;
                bcApplication._Theme = themeXamlFileName;
                ResourceDictionary them = new ResourceDictionary();
                them.Source = new Uri(@"/Wpf256;component/Themes/ThemeBase.xaml", UriKind.Relative);
                Application.Current.Resources.MergedDictionaries[1] = them;
                if (btnApp) HelpApp();
            }
            catch (Exception exCmd)
            {
                throw exCmd;
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region WindowMouseMove
        public void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                this.DragMove();
            }
            catch { }
        }
        #endregion

        #region Menu
        /// <summary>
        /// Construye el Menu
        /// </summary>
        /// <param name="UserLog">Nombre del Usuario Logueado en la Aplicacion</param>
        /// <returns></returns>
        public bool BuildMenu(string UserLog)
        {
            var Men = (ucMenuTop)this.FindName("ucMainMenu");
            if (Men != null)
            {
                return Men.Build(UserLog);
            }
            else
            {
                return true;
            }
        }
        #endregion

        #region Timer
        //public void bcMainWindow_MouseMove(object sender, MouseEventArgs e)
        //{
        //    Timer_Reset();
        //}
        //private void Timer_Tick(object sender, EventArgs eo)
        //{
        //    DisplayLoginScreen();
        //}
        //public static void Timer_Reset()
        //{
        //    _Timer.Stop();
        //    _Timer.Start();
        //}
        //public static void Timer_Stop()
        //{
        //    _Timer.Stop();
        //}
        //public static void Timer_Start()
        //{
        //    _Timer.Start();
        //}

        private void TimerApplication()
        {
            var idleTime = IdleTimeDetector.GetIdleTimeInfo();

            if (idleTime.IdleTime.TotalMinutes >= Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["apptimer"])
                & !bcApplication._ShowLogin)
            {
                DisplayLoginScreen();
            }
        }
        #endregion

        #region DisplayKeysScreen
        public void DisplayKeysScreen()
        {
            try
            {
                KeyBindings Keys = new KeyBindings();
                Keys.Owner = this;
                Keys.ShowDialog();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region DisplayLoginScreen
        /// <summary>
        /// Muestra la Ventana de Login y Valida si el usuario tiene permisos para ingresar a la Aplicacion
        /// </summary>
        public void DisplayLoginScreen()
        {
            try
            {
                Login Login = new Login();
                Login.Owner = this;
                Login.ShowDialog();
                if (Login.DialogResult.HasValue && Login.DialogResult.Value)
                {
                    if (BuildMenu(bcApplication._UserLog) == false)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning("USTED NO ESTA AUTORIZADO PARA INGRESAR A ESTE SISTEMA");
                        this.Close();
                    }
                    else
                    {
                        if (bcApplication._Login == false)
                        {
                            GetUser(bcApplication._UserLog);
                            if (!bcApplication._oUserLog.Enabled || !bcApplication._oUserLog.Active)
                            {
                                Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE USUARIO SE ENCUENTRA DESHABILITADO PARA INGRESAR A ESTE SISTEMA");
                                this.Close();
                            }
                            ScreenHelper.SetWindowResolution(this);
                            bcApplication._Login = true;
                        }
                    }
                }
                else
                    this.Close();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                this.Close();
            }
        }
        #endregion

        #region DesktopShortCut
        private void CreateShortcut()
        {
            try
            {
                string AppName = System.Configuration.ConfigurationManager.AppSettings["AppName"];
                string PathFolder = System.Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
                try
                {
                    // otorga permiso de full control sobre el escritorio publico para poder grabar
                    System.IO.DirectoryInfo directoryInfo = new System.IO.DirectoryInfo(PathFolder);
                    DirectorySecurity directorysecurity = directoryInfo.GetAccessControl();
                    string userdomainname = System.Environment.UserDomainName;
                    string username = System.Environment.UserName;
                    if (!string.IsNullOrEmpty(userdomainname))
                    {
                        username = userdomainname + "\\" + username;
                    }
                    directorysecurity.AddAccessRule(new FileSystemAccessRule(username, FileSystemRights.FullControl, AccessControlType.Allow));
                    directoryInfo.SetAccessControl(directorysecurity);
                    // intenta crear el acceso directo en el escritorio publico
                    SaveShortCut(PathFolder, AppName);
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                    // si falla por no tener permisos para acceder al escritorio publico
                    // instalara el acceso directo en el escritorio del usuario
                    object shDesktop = (object)"Desktop";
                    WshShell shell = new WshShell();
                    PathFolder = (string)shell.SpecialFolders.Item(ref shDesktop);
                    SaveShortCut(PathFolder, AppName);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SaveShortCut(string PathFolder, string AppName)
        {
            try
            {
                string PathFile = PathFolder + @"\" + AppName + ".lnk";
                if (!System.IO.File.Exists(PathFile))
                {
                    string ExeName = Application.ResourceAssembly.GetName().Name;
                    string TargePath = "";
                    if (Environment.UserDomainName.ToUpper() == System.Configuration.ConfigurationManager.AppSettings["testdomain"]
                        || Environment.UserDomainName.ToUpper() == "WS01" || Environment.UserDomainName.ToUpper() == "WS02"
                        || Environment.UserDomainName.ToUpper() == "DESKTOP-TBG0O6R" ||
                            String.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["AppPathUpdate"]))
                        TargePath = System.AppDomain.CurrentDomain.BaseDirectory + @"\" + ExeName + ".exe";
                    else
                        TargePath = System.Configuration.ConfigurationManager.AppSettings["AppPathUpdate"] + "\\" + ExeName + "\\" + ExeName + ".application";
                    WshShell shell = new WshShell();
                    IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(PathFile);
                    shortcut.Description = AppName;
                    shortcut.Hotkey = System.Configuration.ConfigurationManager.AppSettings["AppHotKey"];
                    shortcut.IconLocation = System.AppDomain.CurrentDomain.BaseDirectory + @"\" + ExeName + ".exe";
                    shortcut.TargetPath = TargePath;
                    shortcut.Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetTitle
        private void SetTitle()
        {
            string AppVersion = "";
            try
            {
                if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
                {
                    AppVersion = ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
                    //AppVersion = AppVersion + " " + lastModified.ToString("yyMMddHHmm");
                }
            }
            catch { }
            Title = System.Configuration.ConfigurationManager.AppSettings["appname"] +
                (String.IsNullOrEmpty(AppVersion) ? "" : " (Version: " + AppVersion.Replace("1.1.1.", "") + ")") +
                (String.IsNullOrEmpty(bcApplication._UserLog) ? "" : " Usuario: " + bcApplication._UserLog);
            if (bcApplication.AppTesting)
                Title += " (M O D O  D E  P R U E B A)";
        }
        #endregion

        #region HelpApp
        public void HelpApp()
        {
            Brl256.brDocLinks oBrl = new Brl256.brDocLinks();
            try
            {
                bool helpDatExist = false;
                string LinkID = "AppWPF";
                ColDocLinks = oBrl.GetApps(LinkID, bcApplication._UserLog);
                if (ColDocLinks.Count > 0)
                {
                    if (!String.IsNullOrEmpty(ColDocLinks[0].UrlAddress)) helpDatExist = true;
                }
                Button btn = (Button)this.Template.FindName("btnHelpApp", this);
                if (btn != null)
                {
                    if (!helpDatExist)
                    {
                        if ((bool)bcApplication._oUserLog.DocAdmin)
                        {
                            btn.Style = (Style)FindResource("btnHelpAppGrayStyle");
                        }
                        else btn.Visibility = Visibility.Collapsed;
                    }
                }
            }
            catch (Exception) { }
            finally { oBrl = null; }
        }
        #endregion
    }

    public class bcEditWindow : Window
    {
        public cnINPC oINPC;
        public bcEditWindow(UserControl uc, string sTitle, double LeftMargin, double TopMargin, cnINPC oInpc)
        {
            Title = sTitle;
            Content = uc;
            SizeToContent = SizeToContent.WidthAndHeight;
            ResizeMode = ResizeMode.NoResize;
            Left = LeftMargin;
            Top = TopMargin;
            oINPC = oInpc;
        }
    }
}
