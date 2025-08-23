using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256.CustomControls;


namespace Wpf256
{
    public class cnChildForm : UserControl
    {
        public static DependencyProperty cntMaxRecordsUIProperty =
            DependencyProperty.Register("cntMaxRecordsUI", typeof(int), typeof(cnChildForm), new UIPropertyMetadata(0));
        public int cntMaxRecordsUI
        {
            get { return (int)base.GetValue(cntMaxRecordsUIProperty); }
            set { SetValue(cntMaxRecordsUIProperty, value); }
        }
        public static DependencyProperty cntIsAsyncProperty =
            DependencyProperty.Register("cntIsAsync", typeof(bool), typeof(cnChildForm), new UIPropertyMetadata(false));
        public bool cntIsAsync
        {
            get { return (bool)base.GetValue(cntIsAsyncProperty); }
            set { SetValue(cntIsAsyncProperty, value); }
        }

        #region Properties
        public List<Edl256.cmDocLink> ColDocLinks = new List<Edl256.cmDocLink>();
        private Edl256.cmDocLink WebDat = new Edl256.cmDocLink();
        public int MenuID = 0;
        public int UserLevelID = 0;
        public string FormID = "";
        public int DataID = 0;
        public int TemplateID = 0;
        public string MenuParameter = "";
        public Edl256.cmBaseINPC _oEntContext;
        public virtual void Debug() { }
        public int _AlertUserLevelID = 2;
        public bool _AlertSaveMessage = true;
        public Forms.Action FormAction;
        public virtual void SetResolution() { }

        public bool WebFormVisible = false;
        public bool HelpAppVisible = false;
        public bool HelpIsoVisible = false;
        public bool HelpDatVisible = false;
        public bool HelpInfVisible = false;
        public bool HelpAppExist = false;
        public bool HelpIsoExist = false;
        public bool HelpInfExist = false;
        public bool HelpDatExist = false;
        private int _DocDataID;
        #endregion

        public cnChildForm()
        {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Brl256.brDocLinks oBrl = new Brl256.brDocLinks();
            try
            {
                if (bcApplication.HelpApp.ToLower() == "true" || bcApplication.HelpIso.ToLower() == "true" ||
                    bcApplication.HelpInf.ToLower() == "true")
                {
                    string LinkID = FormID.Substring(0, FormID.IndexOf("-"));
                    ColDocLinks = oBrl.GetDocs(LinkID, bcApplication._UserLog);
                    foreach (Edl256.cmDocLink item in ColDocLinks)
                    {
                        item.FormID = FormID;
                        switch (item.DocGroupID)
                        {
                            case 1:
                                if (!string.IsNullOrEmpty(item.UrlAddress))
                                    HelpAppExist = true;
                                break;
                            case 2:
                                if (!string.IsNullOrEmpty(item.UrlAddress))
                                    HelpIsoExist = true;
                                break;
                            case 3:
                                if (!string.IsNullOrEmpty(item.UrlAddress))
                                    HelpInfExist = true;
                                break;
                        }
                        if (item.DocGroupName == "DATOS") _DocDataID = item.DocGroupID;
                    }
                    SetBtnHelpIsoAppInf();
                    Edl256.InpcHelper.CopyObject(ColDocLinks.Where(x => x.DocGroupID == 4).First(), WebDat);
                    ColDocLinks.Remove(ColDocLinks.Where(x => x.DocGroupID == 4).First());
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
            if ((bool)bcApplication._oUserLog.DocAdmin & this.DataID != 0 & ColDocLinks.Count > 0)
            {
                if (ColDocLinks.Where(x => x.DocTypeID == 5).Count() == 0)
                {
                    WebDat.DataID = this.DataID;
                    ColDocLinks.Add(WebDat);
                }
            }
            if (!HelpDatVisible & this.DataID != 0)
            {
                OpenWebView(5);
                HelpDatVisible = true;
            }
        }
        #endregion

        #region WebHelpInf
        public void WebHelpInf()
        {
            // WinForm abre el browser en una ventana externa a la ventana principal de la aplicacion
            if (!HelpInfVisible)
            {
                OpenWebView(4);
                HelpInfVisible = true;
            }
            //WebForm abre el browser en una ventana dentro de la ventana principal de la aplicacion
            //FALLA CUANDO ENVIO DOS PAGINAS, SOLO CARGA LA PRIMERA
            //if (!HelpInfVisible)
            //{
            //    OpenWebForm(4);
            //    HelpInfVisible = true;
            //}
        }
        #endregion

        #region WebHelpIso
        public void WebHelpIso()
        {
            if (!HelpIsoVisible)
            {
                OpenWebView(3);
                HelpIsoVisible = true;
            }
        }
        #endregion

        #region WebHelpApp
        public void WebHelpApp()
        {
            if (!HelpAppVisible)
            {
                OpenWebView(1);
                OpenWebView(2);
                HelpAppVisible = true;
            }
        }
        #endregion

        #region OpenWebView
        private void OpenWebView(int DocTypeID)
        {
            foreach (Edl256.cmDocLink item in ColDocLinks.Where(x => x.DocTypeID == DocTypeID))
            {
                if ((bool)bcApplication._oUserLog.DocAdmin || !String.IsNullOrEmpty(item.UrlAddress))
                {
                    WinForm(item);
                }
            }
        }
        #endregion

        #region OpenWebForm
        private void OpenWebForm(int DocTypeID)
        {
            foreach (Edl256.cmDocLink item in ColDocLinks.Where(x => x.DocTypeID == DocTypeID))
            {
                if ((bool)bcApplication._oUserLog.DocAdmin || !String.IsNullOrEmpty(item.UrlAddress))
                {
                    WebForm(item);
                }
            }
        }
        #endregion

        #region WinForm
        private WinBrowser navegador;
        public void WinForm(Edl256.cmDocLink WebDoc)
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
        public void PreviewWeb(WinBrowser win, Edl256.cmDocLink WebDoc)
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
                                WebDoc.DataID = this.DataID;
                                string Header = WebDoc.DocGroupID == _DocDataID ? this.DataID.ToString() : WebDoc.Header;
                                rv.DataContext = WebDoc;
                                ti.Header = Header;
                                ti.WebDoc = WebDoc;
                                ti.Focusable = true;
                                ti.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("WEB " + WebDoc.Header, exCmd);
            }
        }
        #endregion

        #region RemoveTabDat
        public void RemoveTabDat()
        {
            try
            {
                foreach (System.Windows.Controls.TabControl tc in ControlsHelper.FindLogicalChildren<System.Windows.Controls.TabControl>(navegador))
                {
                    for (int i = tc.Items.Count - 1; i >= 0; i--)
                    {
                        if (tc.Items[i] is bcTabWeb tab)
                        {
                            if (tab.WebDoc.DocGroupID == _DocDataID & this.DataID != tab.WebDoc.DataID)
                            {
                                tab.RemoveChildControls();
                                tc.Items.RemoveAt(i);
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region WebForm
        public void WebForm(Edl256.cmDocLink WebDoc)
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
                                UscBrowser oWebWin = new UscBrowser(this, WebDoc);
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
        public void PreviewWeb(UscBrowser rep, Edl256.cmDocLink WebDoc)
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
                                WebDoc.DataID = this.DataID;
                                string Header = WebDoc.DocGroupID == _DocDataID ? this.DataID.ToString() : WebDoc.Header;
                                rv.DataContext = WebDoc;
                                ti.Header = Header;
                                ti.WebDoc = WebDoc;
                                ti.Focusable = true;
                                ti.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("WEB " + WebDoc.Header, exCmd);
            }
        }
        #endregion

        #region SetBtnHelpIsoAppInf
        private void SetBtnHelpIsoAppInf()
        {
            bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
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
                                if (mdiChild.FormID == FormID)
                                {
                                    foreach (Button btn in ControlsHelper.FindVisualChildren<Button>(mdiChild))
                                    {
                                        if (btn.Name == "HelpIsoButton")
                                        {
                                            if (bcApplication.HelpIso.ToLower() == "true" &
                                            (HelpIsoExist || (bool)bcApplication._oUserLog.DocAdmin))
                                            {
                                                if (!HelpIsoExist) btn.Style = (Style)FindResource("btnHelpIsoGrayStyle");
                                                btn.Visibility = Visibility.Visible;
                                            }
                                            else btn.Visibility = Visibility.Collapsed;
                                        }
                                        if (btn.Name == "HelpAppButton")
                                        {
                                            if (bcApplication.HelpApp.ToLower() == "true" &
                                            (HelpAppExist || (bool)bcApplication._oUserLog.DocAdmin))
                                            {
                                                if (!HelpAppExist) btn.Style = (Style)FindResource("btnHelpAppGrayStyle");
                                                btn.Visibility = Visibility.Visible;
                                            }
                                            else btn.Visibility = Visibility.Collapsed;
                                        }
                                        if (btn.Name == "HelpInfButton")
                                        {
                                            if (bcApplication.HelpInf.ToLower() == "true" &
                                            (HelpInfExist || (bool)bcApplication._oUserLog.DocAdmin))
                                            {
                                                if (!HelpInfExist) btn.Style = (Style)FindResource("btnHelpInfGrayStyle");
                                                btn.Visibility = Visibility.Visible;
                                            }
                                            else btn.Visibility = Visibility.Collapsed;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }

    public class cnDockForm : DockPanel
    { }
}
