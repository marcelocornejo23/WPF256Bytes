using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnProductStock : Wpf256.cnPopup
    {
        public cnProductStock()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                //EdlERP.cmDocEntry obj = (EdlERP.cmDocEntry)ucp.DataContext;
                //if (obj != null)
                //{
                //    this.DataContext = obj;
                //    dtgEntriesDetail.ItemsSource = obj.EntriesDetail;
                //    if (obj.EntriesDetail != null)
                //    {
                //        double HeaderHeight = 0;
                //        var headersPresenter = Wpf256.ControlsHelper.FindVisualChild<DataGridColumnHeadersPresenter>(dtgEntriesDetail);
                //        if (headersPresenter != null) HeaderHeight = headersPresenter.ActualHeight;
                //        if (obj.EntriesDetail.Count > 0)
                //        {
                //            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgEntriesDetail, 0);
                //            if (row != null) dtgEntriesDetail.Height = ((obj.EntriesDetail.Count - 1) * row.ActualHeight) + (HeaderHeight * 2);
                //        }
                //    }
                //}
            }
        }
        #endregion
    }
}
