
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
            _oDefContext = def;
            EdlDRO.cmCrudProduct ndf = new EdlDRO.cmCrudProduct();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.Active = true;
            ndf.UnitItem = 1;
            ndf.ExpMinMonth = 12;
            ndf.Units = 1;
            _oNewContext = ndf;
            _oEntContext = new EdlDRO.cmCrudProduct();
            _oBrl = new BrlDRO.brCrudProducts();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudProduct)_oEntContext;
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
            foreach (Wpf256.CustomControls.ccButton btn in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccButton>(this))
            {
                if (btn.Name == "btnUpdPrice")
                { 
                    btn.IsEnabled = objDat.AlfaBetaID != 0 ? true : false;
                }
            }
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
                        case "":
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
        public override void Debug()
        {
        }
    }
}

