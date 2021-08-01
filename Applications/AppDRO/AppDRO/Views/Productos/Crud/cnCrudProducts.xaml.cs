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
        private EdlDRO.cmCrudProduct objDat;
        private bool Tab0Refresh = false;
        private bool Tab2Refresh = false;
        public int dtgStockDetail = -1;
        public cnCrudProducts()
        {
            EdlDRO.cmCrudProduct def = new EdlDRO.cmCrudProduct();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudProduct();
            _oBrl = new BrlDRO.brCrudProducts();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudProduct)_oEntContext;
            dtgProductStock.ItemsSource = objDat.Stock;
            dtgProductCosts.ItemsSource = objDat.Costs;
            dtgProductPrice.ItemsSource = objDat.Price;
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                oBrl.GetProductStockDetail(objDat.StockDetail, Wpf256.bcApplication._UserLog);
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
            btnSearch.IsEnabled = objDat.AlfaBetaID != 0 ? true : false;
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
            if (objDat.ProductID != 0)
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                try
                {
                    switch (TabName)
                    {
                        case "Tab0":
                            if (!Tab0Refresh)
                            {
                                Tab0Refresh = true;
                                oBrl.GetProductStock(objDat.Stock, objDat.ProductID, Wpf256.bcApplication._UserLog);
                            }
                            break;
                        case "Tab2":
                            if (!Tab2Refresh)
                            {
                                Tab2Refresh = true;
                                oBrl.GetProductCosts(objDat.Costs, objDat.ProductID, Wpf256.bcApplication._UserLog);
                            }
                            break;
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objDat.AlfaBetaID != 0)
            {
                BrlDRO.brCrudProducts oBrl = new BrlDRO.brCrudProducts();
                try
                {
                    oBrl.GetProductPrice(objDat.Price, objDat.AlfaBetaID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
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

        #region dtgProductStock_SelectionChanged
        private void dtgProductStock_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            objDat.StockIndex = dtgProductStock.SelectedIndex;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

