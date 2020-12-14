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
        private bool Tab1Refresh = false;
        private bool Tab2Refresh = false;
        private bool Tab3Refresh = false;
        private bool Tab4Refresh = false;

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
        }
        #endregion

        #region TabFocus
        public override void TabFocus()
        {
            ItemDetailShow();
        }
        #endregion

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab0Refresh = false;
            Tab1Refresh = false;
            Tab2Refresh = false;
            Tab3Refresh = false;
            Tab4Refresh = false;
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

        public override void Debug()
        {

        }
    }
}

