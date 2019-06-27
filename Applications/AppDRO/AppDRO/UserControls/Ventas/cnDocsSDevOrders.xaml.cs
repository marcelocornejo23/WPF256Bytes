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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsSDevOrders : Wpf256.cnDocs
    {
        private EdlDRO.enParameters _Parameters = new EdlDRO.enParameters();
        public cnDocsSDevOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
            Wpf256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocDevOrder();
            _oBrl = new BrlDRO.brDocsAdjustmentsNeg();
            InitializeComponent();
            EdlDRO.Ventas.cmDocDevOrder obj = (EdlDRO.Ventas.cmDocDevOrder)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            //dtgDViewP.ItemsSource = obj.Pgroup;
            dtgDViewL.ItemsSource = obj.Detail;
            //dtgDViewR.ItemsSource = obj.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _Parameters = (EdlDRO.enParameters)oBiz.GetParameters("PD");
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp="PD";
                def.StockID = 1;
                //def.WareHID = 11;
                //def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Ventas.cmDocDevOrder obj = (EdlDRO.Ventas.cmDocDevOrder)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.brDocsAdjustmentsNeg oBrl = new BrlDRO.brDocsAdjustmentsNeg();
                try
                {
                    //oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                    BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                    //sBrl.GetSeries(obj.Series, obj.Doc, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region SetView
        private void btnProdViewP_Click(object sender, RoutedEventArgs e)
        {
            stkViewP.Visibility = Visibility.Visible;
            stkViewL.Visibility = Visibility.Hidden;
            stkViewR.Visibility = Visibility.Hidden;
        }
        private void btnProdViewL_Click(object sender, RoutedEventArgs e)
        {
            stkViewP.Visibility = Visibility.Hidden;
            stkViewL.Visibility = Visibility.Visible;
            stkViewR.Visibility = Visibility.Hidden;
        }
        private void btnProdViewR_Click(object sender, RoutedEventArgs e)
        {
            stkViewP.Visibility = Visibility.Hidden;
            stkViewL.Visibility = Visibility.Hidden;
            stkViewR.Visibility = Visibility.Visible;
        }
        public override void SetView(Wpf256.Forms.Action Action)
        {
            stkView0.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Visible : Visibility.Hidden;
            stkViewL.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            stkViewP.Visibility = Visibility.Hidden;
            stkViewR.Visibility = Visibility.Hidden;
        }
        #endregion

        #region dtgDetail_DataGridRowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.cmDocDevOrder objDoc = (EdlDRO.Ventas.cmDocDevOrder)_oEntContext;
            objDoc.Detail.RemoveAt(dtgDetail.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            if ((obj.CarrierID != 0 & obj.CarrierZoneID != 0) || obj.CarrierID == 999)
            {
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                try
                {
                    //oBrl.GetPenDispatchs(obj.PackagesDetail, obj.CarrierID, obj.CarrierZoneID,
                    //    Wpf256.bcApplication._UserLog);
                    //if (obj.PackagesDetail.Count == 0)
                    //    Wpf256.CustomControls.TaskDialog.Show("REGISTRO DE PREDESPACHOS", "NO EXISTEN ENVIOS PENDIENTES DE DESPACHOS");
                    //else
                    //{
                    //    CarrierID.IsEnabled = false;
                    //    CarrierZoneID.IsEnabled = false;
                    //    btnSearch.IsEnabled = false;
                    //    dtgPackagesBoxCod.IsEnabled = true;
                    //    dtgPackagesBoxCod.SelectedIndex = 0;
                    //    PrintDoc.IsEnabled = true;
                    //    PrintLabel.IsEnabled = true;
                    //    Boxes.IsEnabled = true;
                    //    btnPanel.IsEnabled = true;
                    //    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgPackagesBoxCod, 0, 0);
                    //    if (FirstCell != null) FirstCell.Focus();
                    //}
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.Ventas.cmDocDevOrder obj = (EdlDRO.Ventas.cmDocDevOrder)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion
    }
}

