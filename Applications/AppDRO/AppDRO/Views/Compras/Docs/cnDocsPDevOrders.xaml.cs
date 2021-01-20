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
    public partial class cnDocsPDevOrders : Wpf256.cnDocs
    {
        private EdlDRO.Compras.cmDocDevOrder objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        public cnDocsPDevOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocDevOrder def = new EdlDRO.Compras.cmDocDevOrder();
            Edl256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocDevOrder();
            _oBrl = new BrlDRO.Compras.brDocsDevOrders();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewU.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
            dtgDViewS.ItemsSource = objDoc.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("OD");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocDevOrder def = new EdlDRO.Compras.cmDocDevOrder();
                Edl256.InpcHelper.ResetProperties(def);
                def.StockID = 1;
                def.WarehID = 11;
                def.Priority = 3;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsDevOrders oBrl = new BrlDRO.Compras.brDocsDevOrders();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            try
            {
                oSerial.Clear();
                BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                sBrl.GetSeries(oSerial, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
            }
            catch { }
        }
        public override void ItemDetailView(string View)
        {
            if (View == "S")
            {
                if (objDoc.DocID != 0 & objDoc.Series.Count == 0)
                {
                    objDoc.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region dtgDetail_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail objDet = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            objDet.QtyDev = objDet.UnitItem;
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail objDet = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDet.BatchID == 0)
            {
                objDet.WarehID = 0;
                objDet.WarehName = "";
                objDet.QtyDev = 0;
            }
        }
        private void WarehID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail objDet = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDet.WarehID == 0)
            {
                objDet.QtyDev = 0;
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValid
        private void dtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (dtgDetail.CurrentColumn != null & objDoc.Detail.Count > dtgDetail.SelectedIndex)
                objDoc.Detail[dtgDetail.SelectedIndex].Validate = dtgDetail.CurrentColumn.DisplayIndex == 1 || dtgDetail.CurrentColumn.DisplayIndex == 7 ? true : false;
        }
        #endregion

        #region dtgDetail_DataGridColumnEdit
        private void dtgDetail_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail objDet;
            Edl256.edComboBox cbo = dtgDetail.cboEntity;
            if (cbo != null)
                objDet = new EdlDRO.Compras.dgDevOrderDetail() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                objDet = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            SetDataGridColumnEdit(objDet);
        }

        private void SetDataGridColumnEdit(EdlDRO.Compras.dgDevOrderDetail objDet)
        {
            dtgDetail.Columns[4].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            dtgDetail.Columns[6].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            dtgDetail.Columns[7].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 6);
            cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 7);
            cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

