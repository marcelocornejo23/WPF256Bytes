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
    public class bcLogonWindow : Window
    {
        private static ResourceDictionary currentResourceDictionary;

        #region Constructor
        public bcLogonWindow()
        {
            Loaded += OnLoaded;
            GetResources();
            Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            if (bcApplication.AppTesting)
                Title += " (MODO DE PRUEBA)";
        }
        #endregion

        #region Resources
        private void GetResources()
        {
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesBaseControl.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesListView.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesExpander.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(currentResourceDictionary =
                new ResourceDictionary { Source = new Uri(@"/Wpf256;component/Themes/Styles/StylesButton.xaml", UriKind.Relative) });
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
        public void OnLoaded(object sender, RoutedEventArgs e)
        {
            string themeXamlFileName = System.Configuration.ConfigurationManager.AppSettings["apptheme"];
            ResourceDictionary skin = new ResourceDictionary();
            skin.Source = new Uri(@"/Wpf256;component/Themes/Skins/Skin" + themeXamlFileName + ".xaml", UriKind.Relative);
            Application.Current.Resources.MergedDictionaries[0] = skin;
            bcApplication._Theme = themeXamlFileName;
            ResourceDictionary them = new ResourceDictionary();
            them.Source = new Uri(@"/Wpf256;component/Themes/ThemeBase.xaml", UriKind.Relative);
            Application.Current.Resources.MergedDictionaries[1] = them;
            CreateShortcut();
        }
        #endregion

        #region DesktopShortCut
        private void CreateShortcut()
        {
            try
            {
                string AppName = System.Configuration.ConfigurationManager.AppSettings["AppShortCut"];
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
    }
}
