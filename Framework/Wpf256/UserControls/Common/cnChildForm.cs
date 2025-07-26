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
        #region Properties
        private List<Edl256.cmWebDoc> ColWebDocs = new List<Edl256.cmWebDoc>();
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

        public bool HelpDatVisible = false;
        public bool HelpDocVisible = false;
        public bool HelpIsoVisible = false;
        public bool HelpAppVisible = false;
        #endregion

        public cnChildForm()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ColWebDocs.Add(new Edl256.cmWebDoc
            {
                FormID = this.FormID,
                DocType = "HelpDat",
                TabHeader = "DATOS",
                TabDuplicate = true,
                UrlAddress = "https://learn.microsoft.com/en-us/microsoft-edge/webview2/get-started/wpf"
            }
            );
            ColWebDocs.Add(new Edl256.cmWebDoc
            {
                FormID = this.FormID,
                DocType = "HelpDoc",
                TabHeader = "DOCUMENTOS",
                TabDuplicate = true,
                UrlAddress = "https://assets.una.edu.ar/files/file/rectorado/2017/cino/2018-re-cino-lya-fase-1-dad-borges-emma-zunz.pdf"
            });
            ColWebDocs.Add(new Edl256.cmWebDoc
            {
                FormID = this.FormID,
                DocType = "HelpDoc",
                TabHeader = "DOCUMENTOS",
                TabDuplicate = true,
                UrlAddress = "https://alfabeta.net/home/"
            });
            ColWebDocs.Add(new Edl256.cmWebDoc
            {
                FormID = this.FormID,
                DocType = "HelpIso",
                TabHeader = "ISO",
                TabDuplicate = true,
                UrlAddress = "https://www.argentina.gob.ar/anmat/sistema-nacional-de-trazabilidad/sistema-nacional-de-trazabilidad-de-medicamentos/"
            });
            ColWebDocs.Add(new Edl256.cmWebDoc
            {
                FormID = this.FormID,
                DocType = "HelpSis",
                TabHeader = "SISTEMA",
                TabDuplicate = false,
                UrlAddress = "https://www.youtube.com/watch?v=yo0JkFMFM3A"
            });
            ColWebDocs.Add(new Edl256.cmWebDoc
            {
                FormID = this.FormID,
                DocType = "HelpApp",
                TabHeader = "APLICACION",
                TabDuplicate = false,
                UrlAddress = "https://www.youtube.com/watch?v=AwQ51MVut3I"
            });
        }
        #endregion

        #region UnLoad
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (navegador != null)
            {
                navegador.ClosecnForm = true;
                navegador.Close();
            }
        }
        #endregion

        #region WebHelpDat
        public void WebHelpDat()
        {
            if (!HelpDatVisible)
            {
                OpenWebView("HelpDat");
                HelpDatVisible = true;
            }
        }
        #endregion

        #region WebHelpDoc
        public void WebHelpDoc()
        {
            // WinForm abre el browser en una ventana externa a la ventana principal de la aplicacion
            if (!HelpDocVisible)
            {
                OpenWebView("HelpDoc");
                HelpDocVisible = true;
            }
            //WebForm abre el browser en una ventana dentro de la ventana principal de la aplicacion
            //FALLA CUANDO ENVIO DOS PAGINAS, SOLO CARGA LA PRIMERA
            //if (!HelpDocVisible)
            //{
            //    OpenWebForm("HelpDoc");
            //    HelpDocVisible = true;
            //}
        }
        #endregion

        #region WebHelpIso
        public void WebHelpIso()
        {
            if (!HelpIsoVisible)
            {
                OpenWebView("HelpIso");
                HelpIsoVisible = true;
            }
        }
        #endregion

        #region WebHelpApp
        public void WebHelpApp()
        {
            if (!HelpAppVisible)
            {
                OpenWebView("HelpSis");
                OpenWebView("HelpApp");
                HelpAppVisible = true;
            }
        }
        #endregion

        #region OpenWebView
        private void OpenWebView(string DocType)
        {
            foreach (Edl256.cmWebDoc item in ColWebDocs)
            {
                if (item.DocType == DocType)
                {
                    WinForm(item);
                }
            }
        }
        #endregion

        #region OpenWebForm
        private void OpenWebForm(string DocType)
        {
            foreach (Edl256.cmWebDoc item in ColWebDocs)
            {
                if (item.DocType == DocType)
                {
                    WebForm(item);
                }
            }
        }
        #endregion

        #region WinForm
        private WinBrowser navegador;
        private void WinForm(Edl256.cmWebDoc WebDoc)
        {
            if (navegador == null || !navegador.IsLoaded)
            {
                navegador = new WinBrowser(this, WebDoc);
                navegador.Show();
            }
            PreviewWeb(navegador, WebDoc);
        }
        #endregion

        #region PreviewWeb
        public void PreviewWeb(WinBrowser win, Edl256.cmWebDoc WebDoc)
        {
            try
            {
                /// <summary>
                /// para el primer WEB hay que esperar que este disponible ucWebForm
                /// por eso se ejecuta desde su evento load, para los web siguientes
                /// siempre que no se haya cerrado la ventana, los mismos se cargan desde
                /// el boton web
                /// </summary>
                win.TabWeb();
                foreach (TabControl tc in ControlsHelper.FindLogicalChildren<TabControl>(win))
                {
                    int i = 0;
                    foreach (Wpf256.CustomControls.bcTabWeb ti in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcTabWeb>(tc))
                    {
                        i++;
                        if (i == tc.Items.Count)
                        {
                            foreach (cnWebForm rv in ControlsHelper.FindLogicalChildren<cnWebForm>(ti))
                            {
                                rv.DataContext = WebDoc;
                                ti.Header = WebDoc.TabHeader;
                                ti.TabDuplicate = WebDoc.TabDuplicate;
                                ti.Focusable = true;
                                ti.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("WEB " + WebDoc.TabHeader, exCmd);
            }
        }
        #endregion

        #region WebForm
        private void WebForm(Edl256.cmWebDoc WebDoc)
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
                                UscBrowser oWebWin = new UscBrowser(WebDoc);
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
                                        foreach (UscBrowser wfo in ControlsHelper.FindVisualChildren<UscBrowser>(mdiChild))
                                        {
                                               PreviewWeb(wfo, WebDoc);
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
        public void PreviewWeb(UscBrowser rep, Edl256.cmWebDoc WebDoc)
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
                    foreach (Wpf256.CustomControls.bcTabWeb ti in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcTabWeb>(tc))
                    {
                        i++;
                        if (i == tc.Items.Count)
                        {
                            foreach (cnWebForm rv in ControlsHelper.FindLogicalChildren<cnWebForm>(ti))
                            {
                                rv.DataContext = WebDoc;
                                ti.Header = WebDoc.TabHeader;
                                ti.TabDuplicate = WebDoc.TabDuplicate;
                                ti.Focusable = true;
                                ti.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("WEB " + WebDoc.TabHeader, exCmd);
            }
        }
        #endregion
    }

    public class cnDockForm : DockPanel
    { }
}
