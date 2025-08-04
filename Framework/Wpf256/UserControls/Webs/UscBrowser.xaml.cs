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
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256
{
    public partial class UscBrowser : UserControl
    {
        public string ParentFormID;
        public double WinWidth;
        public double WinHeight;
        public int ZoomFactor;

        public string FormID = "";
        private cnChildForm cnForm;
        private cmDocLink objDat;

        public UscBrowser(cnChildForm cnFormCallMe, cmDocLink WebDoc)
        {
            InitializeComponent();
            cnForm = cnFormCallMe;
            FormID = WebDoc.FormID;
            objDat = WebDoc;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        #region OnUnloaded
        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            foreach (var item in TabChildWebs.Items)
            {
                if (item is CustomControls.bcTabClosed tab)
                {
                    tab.RemoveChildControls();
                }
            }
        }
        #endregion

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TabChildWebs.Items is INotifyCollectionChanged notifyCollection)
                {
                    notifyCollection.CollectionChanged += TabChildWebs_CollectionChanged;
                }
                this.Width = WinWidth;
                this.Height = WinHeight;
                SetWeb();
            }
            catch { }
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
                        if (tc is TabControl)
                        {
                            TabControl var = (TabControl)tc;
                            Style s = new Style();
                            s.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Collapsed));
                            var.ItemContainerStyle = s;
                            break;
                        }
                    }
                    CustomControls.bcTabWebUsc  ti = new CustomControls.bcTabWebUsc();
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
                if (this.Parent is ContentControl contentControl)
                {
                    contentControl.Content = null;
                }
            }
        }
        #endregion
    }
}
