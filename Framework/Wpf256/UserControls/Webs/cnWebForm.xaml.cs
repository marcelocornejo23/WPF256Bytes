using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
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

namespace Wpf256
{
    public partial class cnWebForm : UserControl
    {
        private Edl256.cmHelpUrl objDat;
        public cnWebForm()
        {
            objDat=new Edl256.cmHelpUrl();

            DataContext = new Edl256.cmHelpUrl();
            InitializeComponent();
            objDat = (Edl256.cmHelpUrl)DataContext;
            Loaded += OnLoaded;

        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objDat.HelpUrl=WebView.Source.ToString();
        }
        #endregion

        #region HelpUrl_RaiseKeyDownEnter
        private void HelpUrl_RaiseKeyDownEnter(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(objDat.HelpUrl))
                {
                    if(!objDat.HelpUrl.Contains("https://"))
                    {
                        objDat.HelpUrl = "https://" + objDat.HelpUrl;
                    }
                    Uri uri = new Uri(objDat.HelpUrl, UriKind.Absolute);
                    WebView.Source = uri;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("LA DIRECCION DE NAVEGACION NO ES VALIDA", exCmd);
            }
        }
        #endregion

        private void BtnAtras_Click(object sender, RoutedEventArgs e)
        {
            if (WebView.CanGoBack)
                WebView.GoBack();
        }

        private void BtnAdelante_Click(object sender, RoutedEventArgs e)
        {
            if (WebView.CanGoForward)
                WebView.GoForward();
        }

        private void BtnRecargar_Click(object sender, RoutedEventArgs e)
        {
            WebView.Reload();
        }

        private void BtnIr_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(objDat.HelpUrl))
                {
                    if (!objDat.HelpUrl.Contains("https://"))
                    {
                        objDat.HelpUrl = "https://" + objDat.HelpUrl;
                    }
                    Uri uri = new Uri(objDat.HelpUrl, UriKind.Absolute);
                    WebView.Source = uri;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("LA DIRECCION DE NAVEGACION NO ES VALIDA", exCmd);
            }
        }
    }
}
