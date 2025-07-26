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
        private Edl256.cmWebDoc objDat;
        public cnWebForm()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;

        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            objDat = (Edl256.cmWebDoc)DataContext;
            ReSizeControls();
            Navigate();
        }
        #endregion

        #region OnSizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            ReSizeControls();
        }
        #endregion

        #region Navigate
        private void Navigate()
        {
            try
            {
                if (!string.IsNullOrEmpty(objDat.UrlAddress))
                {
                    if (!objDat.UrlAddress.Contains("https://"))
                    {
                        objDat.UrlAddress = "https://" + objDat.UrlAddress;
                    }
                    Uri uri = new Uri(objDat.UrlAddress, UriKind.Absolute);
                    WebView.Source = uri;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("LA DIRECCION DE NAVEGACION NO ES VALIDA", exCmd);
            }
        }
        #endregion

        #region ReSizeControls
        private void ReSizeControls()
        {
            double btnNavigation = (double)110;
            if (BtnDeleteLink.Visibility == Visibility.Visible) btnNavigation += (double)24;
            if (BtnSaveLink.Visibility == Visibility.Visible) btnNavigation += (double)24;
            double UrlAddressWidth = this.Width - btnNavigation;
            UrlAddress.valWidth = UrlAddressWidth;  
            UrlAddress.OnApplyTemplate();
            WebView.Width = this.Width - 5;
            WebView.Height = this.Height - 65;
        }
        #endregion

        #region UrlAddress_RaiseKeyDownEnter
        private void UrlAddress_RaiseKeyDownEnter(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(objDat.UrlAddress))
                {
                    if (!objDat.UrlAddress.Contains("https://"))
                    {
                        objDat.UrlAddress = "https://" + objDat.UrlAddress;
                    }
                    Uri uri = new Uri(objDat.UrlAddress, UriKind.Absolute);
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
            Navigate();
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
