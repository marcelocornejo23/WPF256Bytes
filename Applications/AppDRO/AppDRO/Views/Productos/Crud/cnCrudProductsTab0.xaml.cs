using System;
using System.Collections.Generic;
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

namespace AppDRO
{
    public partial class cnCrudProductsTab0 : UserControl
    {
        private EdlDRO.cmCrudProduct objDat;
        public cnCrudProductsTab0()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            if (cnChild != null)
            {
                objDat = (EdlDRO.cmCrudProduct)cnChild._oEntContext;
                dtgProductStock.ItemsSource = objDat.Stock;
            }
        }
        #endregion

        #region dtgProductStock_MouseDoubleClick
        private void dtgProductStock_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep != null && dep is DataGridRow)
            {
                DataGridRow row = dep as DataGridRow;

            }
        }
        #endregion

        #region dtgProductStock_SelectionChanged
        private void dtgProductStock_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            objDat.StockIndex = dtgProductStock.SelectedIndex;
        }
        #endregion
    }
}
