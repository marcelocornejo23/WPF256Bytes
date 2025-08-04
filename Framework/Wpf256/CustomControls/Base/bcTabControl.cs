using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Web.WebView2.WinForms;

namespace Wpf256.CustomControls
{
    #region bcTabItem
    public class bcTabItem : TabItem
    {
        public bcTabItem()
        {
            GotFocus += OnGotFocus;
        }

        #region OnGotFocus
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            SetControls();
        }
        #endregion

        #region SetControls
        private void SetControls()
        {
            foreach (CustomControls.ccLblTextBlock lbl in ControlsHelper.FindVisualChildren<CustomControls.ccLblTextBlock>(this))
            {
                lbl.lblForeground = Brushes.White;
            }
            cnChildToolBar cnCrud = ControlsHelper.FindParentcnChildToolBar(this);
            if (cnCrud != null)
            {
                cnCrud.TabName = this.Name;
                cnCrud.TabFocus();

                #region SetLblForeground necesita que el control este visible para funcionar por eso hay que recorrer los controles en cada TabControl
                foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                {
                    ctrl.SetLblForeground(ctrl.lblForeground);
                    string tooltip = null;
                    string ctrlname = ctrl.Name.ToLower();
                    if (cnCrud.TabIsReadOnly)
                    {
                        ctrl.IsEnabled = false;
                    }
                    else
                    {
                        if ((cnCrud._FormAction == Wpf256.Forms.Action.Insert || cnCrud._FormAction == Wpf256.Forms.Action.Update))
                        {
                            ctrl.IsEnabled = true;
                        }
                        if (ctrl.IsEnabled)
                        {
                            tooltip = "";
                            if ((cnCrud._FormAction == Wpf256.Forms.Action.Insert || cnCrud._FormAction == Wpf256.Forms.Action.Update))
                            {
                                if (ctrl.cntIsRequired)
                                {
                                    ctrl.SetLblForeground(Brushes.Red);
                                    tooltip = "Este Campo es Obligatorio";
                                }
                            }
                            if (!String.IsNullOrEmpty(ctrl.cntTipNote))
                            {
                                if (tooltip.Length > 0)
                                    tooltip = tooltip + Environment.NewLine;
                                tooltip = tooltip + ctrl.cntTipNote;
                            }
                        }
                    }
                    ctrl.ToolTip = string.IsNullOrEmpty(tooltip) ? null : tooltip;
                }
                #endregion

                bcChildWindow ucCrud = ControlsHelper.FindParentChildWindow(cnCrud);
                if (ucCrud != null)
                {
                    UserControl MdiContainer = ControlsHelper.FindParentUserControl(ucCrud);
                    if (MdiContainer != null)
                    {
                        foreach (ccSliderForm Sli in ControlsHelper.FindVisualChildren<ccSliderForm>(MdiContainer))
                        {
                            if (Sli.FormID == cnCrud.FormID)
                            {
                                string GrdReSize = "grdChildForm" + this.Name.Replace("Tab", "");
                                Sli.ValueChanged(GrdReSize);
                                break;
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
    #endregion

    #region bcTabClosed
    public class bcTabClosed : bcTabItem
    {
        public bcTabClosed()
        {
            this.Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var closeButton = ControlsHelper.FindVisualChild<Button>(this);
                if (closeButton != null)
                {
                    closeButton.Click += (s, args) =>
                    {
                        var tabControl = this.Parent as TabControl;
                        RemoveChildControls();
                        tabControl?.Items.Remove(this);
                    };
                }
            }
            catch { }
        }
        #endregion

        public virtual void RemoveChildControls() { }
    }
    #endregion

    #region bcTabRep
    public class bcTabRep: bcTabClosed
    {

    }
    #endregion

    #region bcTabWeb
    public class bcTabWeb : bcTabClosed
    {
        public Edl256.cmDocLink WebDoc;
        public bcTabWeb()
        {
            MouseRightButtonDown += OnMouseRightButtonDown;
        }

        #region OnMouseRightButtonDown
        private void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (WebDoc.Duplicate & (bool)Wpf256.bcApplication._oUserLog.DocAdmin)
            {
                try
                {
                    Edl256.cmDocLink objDat = new Edl256.cmDocLink();
                    Edl256.InpcHelper.CopyObject(WebDoc, objDat);
                    objDat.UrlNavigate = objDat.UrlNewLink;
                    objDat.UrlAddress = "";
                    objDat.UrlIniLink = "";
                    AddTab(objDat);
                }
                catch { }
            }
        }
        #endregion

        #region RemoveChildControls
        public override void RemoveChildControls()
        {
            foreach (cnWebForm cn in Wpf256.ControlsHelper.FindLogicalChildren<cnWebForm>(this))
            {
                if (cn.WebView != null)
                {
                    if (cn.WebView.CoreWebView2 != null)
                    {
                        cn.WebView.CoreWebView2.Navigate("about:blank");
                        cn.WebView.CoreWebView2.Stop();
                    }
                    cn.WebView.Dispose();
                }
            }
        }
        #endregion
        public virtual void AddTab(Edl256.cmDocLink objDat) { }
    }
    #endregion

    #region bcTabWebWin
    public class bcTabWebWin : bcTabWeb
    {
        public WinBrowser Web;
        private double WinHeight;
        private double WinWidth;

        public bcTabWebWin()
        {
            GotFocus += OnGotFocus;
        }

        #region OnGotFocus
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            if (WinHeight == 0)
            {
                WinHeight = Web.Height;
                WinWidth = Web.Width;
            }
            else
            {
                if (WinHeight != Web.Height || WinWidth != Web.Width)
                {
                    foreach (cnWebForm uc in Wpf256.ControlsHelper.FindLogicalChildren<cnWebForm>(Web))
                    {
                        if (uc.Height != Web.Height - 20 || uc.Width != Web.Width)
                        {
                            uc.Height = Web.Height - 20;
                            uc.Width = Web.Width;
                        }
                    }
                }
            }
        }
        #endregion

        #region AddTab
        public override void AddTab(Edl256.cmDocLink objDat)
        {
            Web.AddTab(objDat);
        }
        #endregion
    }
    #endregion

    #region bcTabWebUsc
    public class bcTabWebUsc : bcTabWeb
    {
        public UscBrowser Web;

        #region AddTab
        public override void AddTab(Edl256.cmDocLink objDat)
        {
            Web.AddTab(objDat);
        }
        #endregion
    }
    #endregion
}
