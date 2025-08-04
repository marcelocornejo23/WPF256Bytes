using CrystalDecisions.Shared;
using Edl256;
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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Wpf256
{
    public partial class WinBrowser : Window
    {
        public string FormID;
        private cnChildForm cnForm;
        public bool ClosecnForm = false;
        private cmDocLink objDat;

        public WinBrowser(cnChildForm cnFormCallMe, cmDocLink WebDoc)
        {
            InitializeComponent();
            cnForm = cnFormCallMe;
            FormID = WebDoc.FormID;
            objDat = WebDoc;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
            SizeChanged += OnSizeChanged;

        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TabChildWebs.Items is INotifyCollectionChanged notifyCollection)
                {
                    notifyCollection.CollectionChanged += TabChildWebs_CollectionChanged;
                }
                this.Width = bcApplication.WinBrowserWidth;
                this.Height = bcApplication.WinBrowserHeight;
                SetWeb();
            }
            catch { }
        }
        #endregion

        #region OnUnLoaded
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ClosecnForm && cnForm != null)
                {
                    cnForm.HelpDatVisible = false;
                    cnForm.HelpInfVisible = false;
                    cnForm.HelpIsoVisible = false;
                    cnForm.HelpAppVisible = false;
                }
                foreach (var item in TabChildWebs.Items)
                {
                    if (item is CustomControls.bcTabClosed tab)
                    {
                        tab.RemoveChildControls();
                    }
                }
            }
            catch { }
        }
        #endregion

        #region OnSizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            foreach (cnWebForm uc in Wpf256.ControlsHelper.FindVisualChildren<cnWebForm>(this))
            {
                uc.Height = this.Height - 20;
                uc.Width = this.Width;
                break;
            }
        }
        #endregion

        #region TabWeb
        public void TabWeb()
        {
            try
            {
                try
                {
                    cnWebForm rv = new cnWebForm();
                    rv.Height = this.Height - 20;
                    rv.Width = this.Width;
                    foreach (FrameworkElement tc in ControlsHelper.FindLogicalChildren<FrameworkElement>(rv))
                    {
                        if (tc is System.Windows.Controls.TabControl)
                        {
                            System.Windows.Controls.TabControl var = (System.Windows.Controls.TabControl)tc;
                            Style s = new Style();
                            s.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Collapsed));
                            var.ItemContainerStyle = s;
                            break;
                        }
                    }
                    CustomControls.bcTabWebWin ti = new CustomControls.bcTabWebWin();
                    ti.Style = (Style)FindResource("TabItemClosStyle");
                    ti.Content = rv;
                    ti.Web = this;
                    int j = TabChildWebs.Items.Count;
                    TabChildWebs.Items.Add(ti);
                    TabChildWebs.SelectedItem = ti;
                }
                catch { }
            }
            catch { }
        }
        #endregion

        #region SetWeb
        private void SetWeb()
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
                                    if (mdiChild.FormID == FormID)
                                    {
                                        foreach (bcChildWindow chw in ControlsHelper.FindVisualChildren<bcChildWindow>(mdiChild))
                                        {
                                            Grid grd = (Grid)chw.FindName("grdChildWindow");
                                            if (grd != null)
                                            {
                                                foreach (FrameworkElement chf in ControlsHelper.FindVisualChildren<FrameworkElement>(grd))
                                                {
                                                    if (chf is cnChildForm)
                                                    {
                                                        cnChildForm cn = (cnChildForm)chf;
                                                        cn.PreviewWeb(this, objDat);
                                                        break;
                                                    }
                                                }
                                            }
                                            break;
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

        #region AddTab
        public void AddTab(cmDocLink objTab)
        {
            try
            {
                cnForm.PreviewWeb(this, objTab);
            }
            catch { }
        }
        #endregion

        #region TabChildWebs_CollectionChanged
        private void TabChildWebs_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (TabChildWebs.Items.Count == 0)
            {
                this.Close();
            }
        }
        #endregion
    }
}
