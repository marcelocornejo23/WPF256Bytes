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
    public partial class cnCrudProducts : Wpf256.cnCRUD
    {
        private bool Tab0Refresh = false;
        private bool Tab2Refresh = false;
        public int dtgStockDetail = -1;

        private EdlDRO.cmCrudProduct obj;
        public cnCrudProducts()
        {
            EdlDRO.cmCrudProduct def = new EdlDRO.cmCrudProduct();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudProduct();
            _oBrl = new BrlDRO.brCrudProducts();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            obj = (EdlDRO.cmCrudProduct)DataContext;
            dtgProductStock.ItemsSource = obj.Stock;
            dtgProductCosts.ItemsSource = obj.Costs;
            try
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                oBrl.GetProductStockDetail(obj.StockDetail, Wpf256.bcApplication._UserLog);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region TabFocus
        public override void TabFocus()
        {
            if (FormAction != Wpf256.Forms.Action.Search)
                ItemDetailShow();
        }
        #endregion

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab0Refresh = false;
            Tab2Refresh = false;
        }
        public override void ItemDetailShow()
        {
            if (obj.ProductID != 0)
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                switch (TabName)
                {
                    case "Tab0":
                        if (!Tab0Refresh)
                        {
                            Tab0Refresh = true;
                            oBrl.GetProductStock(obj.Stock, obj.ProductID, Wpf256.bcApplication._UserLog);
                        }
                        break;
                    case "Tab2":
                        if (!Tab2Refresh)
                        {
                            Tab2Refresh = true;
                            oBrl.GetProductCosts(obj.Costs, obj.ProductID, Wpf256.bcApplication._UserLog);
                        }
                        break;
                }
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
        public override void Debug()
        {

        }

        private void dtgProductStock_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            obj.StockIndex = dtgProductStock.SelectedIndex;
        }
    }
}

