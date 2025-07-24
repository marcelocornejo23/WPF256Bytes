using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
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
    public class cnChildForm : UserControl
    {
        public int MenuID = 0;
        public int UserLevelID = 0;
        public string FormID = "";
        public int TemplateID = 0;
        public string MenuParameter = "";
        public Edl256.cmBaseINPC _oEntContext;
        public virtual void Debug() { }
        public int _AlertUserLevelID = 2;
        public bool _AlertSaveMessage = true;
        public Forms.Action FormAction;
        public Forms.Action _FormAction;
        public virtual void SetResolution() { }

        public bool WebFormVisible = false;
        public string UrlHelpApp = "https://www.youtube.com/watch?v=AwQ51MVut3I";
        public string UrlHelpDoc = "https://www.youtube.com/watch?v=yo0JkFMFM3A";
        public bool HelpAppVisible = false;
        public bool HelpDocVisible = false;

        public cnChildForm() 
        {
            Unloaded += CnChildForm_Unloaded;
        }

        private void CnChildForm_Unloaded(object sender, RoutedEventArgs e)
        {
            if (navegador != null)
            {
                navegador.ClosecnForm = true;
                navegador.Close();
            }
        }

        public void WebHelpApp()
        {
            if (!HelpAppVisible)
            {
                WinForm("AYUDA DEL SISTEMA", UrlHelpApp);
                HelpAppVisible = true;
            }

        }
        public void WebHelpDoc()
        {
            if (!HelpDocVisible)
            {
                // WinForm abre el browser en una ventana externa a la ventana principal de la aplicacion
                WinForm("AYUDA DEL PROCEDIMIENTO", UrlHelpDoc);
                //WebForm abre el browser en una ventana dentro de la ventana principal de la aplicacion
                //WebForm("AYUDA DEL PROCEDIMIENTO", UrlHelpDoc);
                HelpDocVisible = true;
            }
        }

        #region WinForm
        private WinBrowser navegador;
        private void WinForm(string TabName, string UrlSource)
        {
            if (navegador == null || !navegador.IsLoaded)
            {
                navegador = new WinBrowser(this);
                navegador.Show();
            }
            PreviewWeb(navegador, TabName, UrlSource);
        }
        #endregion

        #region PreviewWeb
        public void PreviewWeb(WinBrowser rep, string TabName, string UrlSource)
        {
            try
            {
                /// <summary>
                /// para el primer WEB hay que esperar que este disponible ucWebForm
                /// por eso se ejecuta desde su evento load, para los web siguientes
                /// siempre que no se haya cerrado la ventana, los mismos se cargan desde
                /// el boton web
                /// </summary>
                rep.TabWeb();
                foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(rep))
                {
                    int i = 0;
                    foreach (TabItem ti in ControlsHelper.FindLogicalChildren<TabItem>(tc))
                    {
                        i++;
                        if (i == tc.Items.Count)
                        {
                            foreach (cnWebForm rv in ControlsHelper.FindLogicalChildren<cnWebForm>(ti))
                            {
                                Uri uri = new Uri(UrlSource, UriKind.Absolute);
                                rv.WebView.Source = uri;
                                ti.Header = TabName;
                                ti.Focusable = true;
                                ti.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("WEB " + TabName, exCmd);
            }
        }
        #endregion

        #region WebForm
        private void WebForm(string TabName, string UrlSource)
        {
            try
            {
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                #region OpenWebForm
                if (!WebFormVisible)
                {
                    WebFormVisible = true;
                    if (Win != null)
                    {
                        var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                        if (Men != null)
                        {
                            var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                            if (Con != null)
                            {
                                for (int i = 0; i < Con.Children.Count; i++)
                                {
                                    Wpf256.MdiChild mdiChild = Con.Children[i];
                                    if (mdiChild is MdiForm)
                                    {
                                        if (mdiChild.FormID == this.FormID)
                                        {
                                            mdiChild.MdiFormVisible = true;
                                            break;
                                        }
                                    }
                                }
                                int ReportZoomFactor = 100;
                                double ReportWinWidth = 0;
                                double ReportWinHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHeight;
                                ReportWinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHWidth;
                                ReportZoomFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].RepViewHZoomFactor;
                                ucWebForm oWebWin = new ucWebForm();
                                oWebWin.FormID = this.FormID;
                                oWebWin.TabName = TabName;
                                oWebWin.UrlSource = UrlSource;
                                oWebWin.Report = true;
                                oWebWin.WinWidth = ReportWinWidth;
                                oWebWin.WinHeight = ReportWinHeight;
                                oWebWin.ZoomFactor = ReportZoomFactor;
                                oWebWin.ParentFormID = this.FormID;
                                Con.Children.Add(new Wpf256.MdiWeb
                                {
                                    ParentFormID = this.FormID,
                                    FormID = "Web" + this.FormID,
                                    Title = "Visualizador Web",
                                    Content = oWebWin,
                                    Width = oWebWin.Width,
                                    Height = oWebWin.Height,
                                    Resizable = false,
                                    MaximizeBox = false,
                                });
                            }
                        }
                    }
                }
                #endregion
                #region SetWebForm
                if (Win != null)
                {
                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiWeb)
                                {
                                    if (mdiChild.FormID == "Web" + FormID)
                                    {
                                        foreach (ucWebForm rep in ControlsHelper.FindVisualChildren<ucWebForm>(mdiChild))
                                        {
                                            PreviewWeb(rep, TabName, UrlSource);
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                #endregion
            }
            catch { }
        }
        #endregion

        #region PreviewWeb
        public void PreviewWeb(ucWebForm rep, string TabName, string UrlSource)
        {
            try
            {
                /// <summary>
                /// para el primer WEB hay que esperar que este disponible ucWebForm
                /// por eso se ejecuta desde su evento load, para los web siguientes
                /// siempre que no se haya cerrado la ventana, los mismos se cargan desde
                /// el boton web
                /// </summary>
                rep.TabWeb();
                foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(rep))
                {
                    int i = 0;
                    foreach (TabItem ti in ControlsHelper.FindLogicalChildren<TabItem>(tc))
                    {
                        i++;
                        if (i == tc.Items.Count)
                        {
                            foreach (cnWebForm rv in ControlsHelper.FindLogicalChildren<cnWebForm>(ti))
                            {
                                Uri uri = new Uri(UrlSource, UriKind.Absolute);
                                rv.WebView.Source = uri;
                                ti.Header = TabName;
                                ti.Focusable = true;
                                ti.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("WEB " + TabName, exCmd);
            }
        }
        #endregion
    }

    public class cnDockForm : DockPanel
    { }
}
