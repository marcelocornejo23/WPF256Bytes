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
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private EdlDRO.enParameters _Parameters = new EdlDRO.enParameters();
        public cnDocsPDevOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocDevOrder def = new EdlDRO.Compras.cmDocDevOrder();
            Wpf256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocDevOrder();
            _oBrl = new BrlDRO.Compras.brDocsDevOrders();
            InitializeComponent();
            EdlDRO.Compras.cmDocDevOrder obj = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            dtgDViewP.ItemsSource = obj.Pgroup;
            dtgDViewL.ItemsSource = obj.Lgroup;
            dtgDViewR.ItemsSource = obj.Detail;
            dtgDViewS.ItemsSource = obj.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _Parameters = (EdlDRO.enParameters)oBiz.GetParameters("OD");
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocDevOrder def = new EdlDRO.Compras.cmDocDevOrder();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp = "OD";
                def.StockID = 1;
                def.WareHID = 11;
                def.Priority = 3;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Compras.cmDocDevOrder obj = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.Compras.brDocsDevOrders oBrl = new BrlDRO.Compras.brDocsDevOrders();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            EdlDRO.Compras.cmDocDevOrder obj = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            try
            {
                oSerial.Clear();
                BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                sBrl.GetSeries(oSerial, obj.Doc, obj.DocID, Wpf256.bcApplication._UserLog);
            }
            catch { }
        }
        public override void ItemDetailView(string View)
        {
            EdlDRO.Compras.cmDocDevOrder obj = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            if (View == "S")
            {
                if (obj.DocID != 0 & obj.Series.Count == 0)
                {
                    obj.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region dtgDetail_DataGridRowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocDevOrder objDoc = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            objDoc.Detail.RemoveAt(dtgDetail.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region dtgDetail_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail obj = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            obj.QtyDev = obj.UnitItem;
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail obj = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (obj.BatchID == 0)
            {
                obj.WareHID = 0;
                obj.WareHName = "";
                obj.QtyDev = 0;
            }
        }
        private void WareHID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail obj = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (obj.WareHID == 0)
            {
                obj.QtyDev = 0;
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValid
        private void dtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocDevOrder obj = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            if (dtgDetail.CurrentColumn != null & obj.Detail.Count > dtgDetail.SelectedIndex)
                obj.Detail[dtgDetail.SelectedIndex].Validate = dtgDetail.CurrentColumn.DisplayIndex == 1 || dtgDetail.CurrentColumn.DisplayIndex == 7 ? true : false;
        }
        #endregion

        #region dtgDetail_DataGridColumEdit
        private void dtgDetail_DataGridColumEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgDevOrderDetail obj;
            Edl256.edComboBox cbo = dtgDetail.cboEntity;
            if (cbo != null)
                obj = new EdlDRO.Compras.dgDevOrderDetail() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                obj = (EdlDRO.Compras.dgDevOrderDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            SetDataGridColumnEdit(obj);
        }

        private void SetDataGridColumnEdit(EdlDRO.Compras.dgDevOrderDetail obj)
        {
            dtgDetail.Columns[4].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgDetail.Columns[6].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgDetail.Columns[7].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 6);
            cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 7);
            cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.Compras.cmDocDevOrder obj = (EdlDRO.Compras.cmDocDevOrder)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion
    }
}

