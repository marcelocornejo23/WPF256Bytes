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
            objDat = new Edl256.cmHelpUrl();

            DataContext = new Edl256.cmHelpUrl();
            InitializeComponent();
            objDat = (Edl256.cmHelpUrl)DataContext;
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;

        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objDat.HelpUrl = WebView.Source.ToString();
            ReSizeControls();
        }
        #endregion

        #region OnSizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            ReSizeControls();
        }
        #endregion

        #region ReSizeControls
        private void ReSizeControls()
        {
            double btnNavigation = (double)110;
            if (BtnDeleteLink.Visibility == Visibility.Visible) btnNavigation += (double)24;
            if (BtnSaveLink.Visibility == Visibility.Visible) btnNavigation += (double)24;
            double HelpUrlWidth = this.Width - btnNavigation;
            HelpUrl.valWidth = HelpUrlWidth;  
            HelpUrl.OnApplyTemplate();
            WebView.Width = this.Width - 5;
            WebView.Height = this.Height - 65;
        }
        #endregion

        #region HelpUrl_RaiseKeyDownEnter
        private void HelpUrl_RaiseKeyDownEnter(object sender, RoutedEventArgs e)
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
        #endregion

        #region BtnBackward
        private void BtnBackward_Click(object sender, RoutedEventArgs e)
        {
            if (WebView.CanGoBack)
                WebView.GoBack();
        }
        #endregion

        #region BtnForward
        private void BtnForward_Click(object sender, RoutedEventArgs e)
        {
            if (WebView.CanGoForward)
                WebView.GoForward();
        }
        #endregion

        #region BtnReLoad
        private void BtnReLoad_Click(object sender, RoutedEventArgs e)
        {
            WebView.Reload();
        }
        #endregion

        #region BtnGo
        private void BtnGo_Click(object sender, RoutedEventArgs e)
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
        #endregion

        #region BtnDeleteLink
        private void BtnDeleteLink_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION DE DOCUMENTACION", "DESEA QUITAR ESTA PAGINA") == MessageBoxResult.Yes)
                {

                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region BtnSaveLink
        private void BtnSaveLink_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION DE DOCUMENTACION", "DESEA AGREGAR ESTA PAGINA") == MessageBoxResult.Yes)
                {

                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
    }
}
