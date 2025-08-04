using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
    public partial class ucReportForm : UserControl
    {
        public string ParentFormID;
        public double WinWidth;
        public double WinHeight;
        public int ZoomFactor;
        public bool Report;

        public ucReportForm()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TabChildReps.Items is INotifyCollectionChanged notifyCollection)
                {
                    notifyCollection.CollectionChanged += TabChildReps_CollectionChanged;
                }
                this.Width = WinWidth;
                this.Height = WinHeight;
                SetReport();
            }
            catch { }
        }
        #endregion

        #region TabReport
        public void TabReport()
        {
            try
            {
                SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer rv = new SAPBusinessObjects.WPF.Viewer.CrystalReportsViewer();
                //rv.ViewerCore.EnableDrillDown = false;
                rv.ViewerCore.ZoomFactor = ZoomFactor;
                rv.Height = this.Height - 20;
                rv.Width = this.Width;
                rv.EnableToolTips = false;
                rv.ToggleSidePanel = SAPBusinessObjects.WPF.Viewer.Constants.SidePanelKind.None;
                rv.ShowCopyButton = false;
                rv.ShowExportButton = true;
                rv.ShowGoToPageButton = true;
                rv.ShowLogo = false;
                rv.ShowNextPageButton = true;
                rv.ShowOpenFileButton = false;
                rv.ShowPrevPageButton = true;
                rv.ShowPrintButton = true;
                rv.ShowRefreshButton = false;
                rv.ShowSearchTextButton = true;
                rv.ShowStatusbar = true;
                rv.ShowToggleSidePanelButton = false;
                foreach (FrameworkElement tc in ControlsHelper.FindLogicalChildren<FrameworkElement>(rv))
                {
                    if (tc is TabControl)
                    {
                        TabControl var = (TabControl)tc;
                        Style s = new Style();
                        s.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Collapsed));
                        var.ItemContainerStyle = s;
                        break;
                    }
                }
                CustomControls.bcTabRep ti = new CustomControls.bcTabRep();
                ti.Style = (Style)FindResource("TabItemClosStyle");
                ti.Content = rv;
                int j = TabChildReps.Items.Count;
                TabChildReps.Items.Add(ti);
                TabChildReps.SelectedItem = ti;
            }
            catch { }
        }
        #endregion

        #region SetReport
        private void SetReport()
        {
            try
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
                                    if (mdiChild.FormID == ParentFormID)
                                    {
                                        if (Report)
                                        {
                                            foreach (ucReps rep in ControlsHelper.FindVisualChildren<ucReps>(mdiChild))
                                            {
                                                rep.PreviewReport(this);
                                            }
                                        }
                                        else
                                        {
                                            foreach (cnDocs rep in ControlsHelper.FindVisualChildren<cnDocs>(mdiChild))
                                            {
                                                rep.PreviewReport(this);
                                            }
                                        }
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }
        #endregion

        #region TabChildReps_CollectionChanged
        private void TabChildReps_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (TabChildReps.Items.Count == 0)
            {
                bool FlagClose = false;
                try
                {
                    bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                    if (Win != null)
                    {
                        var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                        if (Men != null)
                        {
                            string Orientation = "";
                            var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                            if (Con != null)
                            {
                                for (int i = 0; i < Con.Children.Count; i++)
                                {
                                    Wpf256.MdiChild mdiChild = Con.Children[i];
                                    if (mdiChild is MdiReport)
                                    {
                                        MdiReport var = (MdiReport)mdiChild;
                                        Orientation = var.Orientation;
                                        break;
                                    }
                                }
                                for (int i = 0; i < Con.Children.Count; i++)
                                {
                                    Wpf256.MdiChild mdiChild = Con.Children[i];
                                    if (mdiChild is MdiForm)
                                    {
                                        if (mdiChild.FormID == ParentFormID)
                                        {
                                            if (Report)
                                            {
                                                foreach (ucReps rep in ControlsHelper.FindVisualChildren<ucReps>(mdiChild))
                                                {
                                                    if (Orientation == "VERTICAL")
                                                        rep._ReportFormVerticalVisible = false;
                                                    else
                                                        rep._ReportFormHorizontalVisible = false;
                                                    if (!rep._ReportFormVerticalVisible & !rep._ReportFormHorizontalVisible)
                                                    {
                                                        FlagClose = true;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                foreach (cnDocs rep in ControlsHelper.FindVisualChildren<cnDocs>(mdiChild))
                                                {
                                                    rep.WinMdiOpen = false;
                                                    FlagClose = true;
                                                }
                                            }
                                            break;
                                        }
                                    }
                                }
                                if (FlagClose)
                                {
                                    for (int i = 0; i < Con.Children.Count; i++)
                                    {
                                        Wpf256.MdiChild mdiChild = Con.Children[i];
                                        if (mdiChild is MdiReport)
                                        {
                                            if (mdiChild.ParentFormID == ParentFormID)
                                            {
                                                mdiChild.Close();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch { }
            }
        }
        #endregion
    }
}
