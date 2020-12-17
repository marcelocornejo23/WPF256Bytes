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
using System.Linq;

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
                EdlDRO.cmCrudProduct obj = (EdlDRO.cmCrudProduct)ucp.DataContext;
                if (obj != null)
                {
                    int Index = obj.StockIndex < 0 ? obj.Stock.Count > 0 ? 0 : -1 : obj.StockIndex;
                    this.DataContext = obj;
                    if (Index > -1)
                    {
                        obj.SetStockDetail(Index);
                        dtgStockDis.ItemsSource = obj.StockDetail.Where(x => x.GroupID == 1).OrderBy(x => x.TypeID).ThenBy(x => x.OrdNum);
                        dtgStockVta.ItemsSource = obj.StockDetail.Where(x => x.GroupID == 2).OrderBy(x => x.TypeID).ThenBy(x => x.OrdNum);
                        dtgStockDis.SelectedIndex = -1;
                        dtgStockVta.SelectedIndex = -1;
                    }
                }
            }
        }
        #endregion
    }
}
