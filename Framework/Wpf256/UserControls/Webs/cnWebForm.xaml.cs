using Microsoft.Web.WebView2.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
        private Edl256.cmDocLink objDat;
        public cnWebForm()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                objDat = (Edl256.cmDocLink)DataContext;
                if (string.IsNullOrEmpty(objDat.UrlNavigate))
                    objDat.UrlNavigate = objDat.UrlNewLink;
                if (!(bool)Wpf256.bcApplication._oUserLog.DocAdmin)
                {
                    UrlNavigate.IsEnabled = false;
                    BtnDeleteLink.Visibility = Visibility.Collapsed;
                    BtnSaveLink.Visibility = Visibility.Collapsed;
                }
                ReSizeControls();
                Navigate();

                //WebView.CoreWebView2InitializationCompleted += (s, args) =>
                //{
                //    if (args.IsSuccess)
                //    {
                //        MessageBox.Show("VOY A NAVEGAR");
                //        Navigate();
                //    }
                //};
                //WebView.EnsureCoreWebView2Async();
                //await WebView.EnsureCoreWebView2Async();

                //await WebView.EnsureCoreWebView2Async();

                //if (WebView.CoreWebView2 != null)
                //{
                //    string version = WebView.CoreWebView2.Environment.BrowserVersionString;
                //    MessageBox.Show("Versión WebView2: " + version);
                //}
                //else
                //{
                //    MessageBox.Show("WebView2 no se inicializó correctamente.");
                //}


                //Navigate();


                //WebView.CoreWebView2InitializationCompleted += (s, args) =>
                //{
                //    if (args.IsSuccess)
                //    {
                //        MessageBox.Show("VOY A NAVEGAR");
                //        Navigate();
                //    }
                //    else
                //    {
                //        MessageBox.Show("Error inicializando WebView2: ");
                //    }
                //};

                //try
                //{
                //    await WebView.EnsureCoreWebView2Async(); // esto es fundamental
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show("Error llamando a EnsureCoreWebView2Async: " + ex.Message);
                //}
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("LA DIRECCION DE NAVEGACION NO ES VALIDA", exCmd);
            }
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
                if (!string.IsNullOrEmpty(objDat.UrlNavigate))
                {
                    if (!objDat.UrlNavigate.Contains("https://"))
                    {
                        objDat.UrlNavigate = "https://" + objDat.UrlNavigate;
                    }
                    Uri uri = new Uri(objDat.UrlNavigate, UriKind.Absolute);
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
        public void ReSizeControls()
        {
            double btnNavigation = (double)110;
            if (BtnDeleteLink.Visibility == Visibility.Visible) btnNavigation += (double)24;
            if (BtnSaveLink.Visibility == Visibility.Visible) btnNavigation += (double)24;
            double UrlNavigateWidth = this.Width - btnNavigation;
            UrlNavigate.valWidth = UrlNavigateWidth;
            UrlNavigate.OnApplyTemplate();
            WebView.Width = this.Width - 5;
            WebView.Height = this.Height - 65;
        }
        #endregion

        #region UrlNavigate_RaiseKeyDownEnter
        private void UrlNavigate_RaiseKeyDownEnter(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(objDat.UrlNavigate))
                {
                    if (!objDat.UrlNavigate.Contains("https://"))
                    {
                        objDat.UrlNavigate = "https://" + objDat.UrlNavigate;
                    }
                    Uri uri = new Uri(objDat.UrlNavigate, UriKind.Absolute);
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
            try
            {
                //WebView.CoreWebView2InitializationCompleted += (s, args) =>
                //{
                //    if (args.IsSuccess)
                //        WebView.Reload();
                //};
                //WebView.EnsureCoreWebView2Async();
                WebView.Reload();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region BtnGo
        private void BtnGo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Navigate();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region BtnDeleteLink
        private void BtnDeleteLink_Click(object sender, RoutedEventArgs e)
        {
            Brl256.brDocLinks oBrl = new Brl256.brDocLinks();
            try
            {
                if (objDat.UrlNavigate != objDat.UrlIniLink)
                    Wpf256.CustomControls.TaskDialog.ShowWarning("ACTUALIZACION DE DOCUMENTACION", "EL LINK ORIGINAL HA SIDO MODIFICADO, NO PUEDE ELIMINARSE");
                else
                {
                    if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION DE DOCUMENTACION", "DESEA QUITAR ESTA LINK") == MessageBoxResult.Yes)
                    {
                        oBrl.DelData(objDat, bcApplication._UserLog);
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region BtnSaveLink
        private void BtnSaveLink_Click(object sender, RoutedEventArgs e)
        {
            Brl256.brDocLinks oBrl = new Brl256.brDocLinks();
            try
            {
                if (String.IsNullOrEmpty(objDat.UrlNavigate))
                    Wpf256.CustomControls.TaskDialog.ShowWarning("ACTUALIZACION DE DOCUMENTACION", "EL LINK NO PUEDE ESTAR VACIO");
                else
                {
                    if (objDat.UrlNavigate == objDat.UrlNewLink)
                        Wpf256.CustomControls.TaskDialog.ShowWarning("ACTUALIZACION DE DOCUMENTACION", "DEBE AGREGAR UN NUEVO LINK");
                    else
                    {
                        if (objDat.UrlNavigate == objDat.UrlAddress)
                        {
                            Wpf256.CustomControls.TaskDialog.ShowWarning("ACTUALIZACION DE DOCUMENTACION", "EL LINK NO HA SIDO MODIFICADO");
                        }
                        else
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ACTUALIZACION DE DOCUMENTACION", "DESEA AGREGAR ESTE LINK") == MessageBoxResult.Yes)
                            {
                                objDat.UrlAddress = objDat.UrlNavigate.ToString();
                                oBrl.UpdData(objDat, bcApplication._UserLog);
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion
    }
}
