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
    public partial class cnDocsAdjustmentsNeg : Wpf256.cnDocs
    {
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private EdlDRO.enParameters _Parameters = new EdlDRO.enParameters();
        public cnDocsAdjustmentsNeg()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocAdjustmentNeg def = new EdlDRO.cmDocAdjustmentNeg();
            Wpf256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocAdjustmentNeg();
            _oBrl = new BrlDRO.brDocsAdjustmentsNeg();
            InitializeComponent();
            EdlDRO.cmDocAdjustmentNeg obj = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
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
            _Parameters = (EdlDRO.enParameters)oBiz.GetParameters("AN");
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.cmDocAdjustmentNeg def = new EdlDRO.cmDocAdjustmentNeg();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp = "AN";
                def.StockID = 1;
                def.WareHID = 13;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.cmDocAdjustmentNeg obj = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.brDocsAdjustmentsNeg oBrl = new BrlDRO.brDocsAdjustmentsNeg();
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
            EdlDRO.cmDocAdjustmentNeg obj = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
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
            EdlDRO.cmDocAdjustmentNeg obj = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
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
            EdlDRO.cmDocAdjustmentNeg objDoc = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
            objDoc.Detail.RemoveAt(dtgDetail.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region dtgDetail_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDocAdjustmentNeg objDoc = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
            EdlDRO.dgAdjustmentNegDetail obj = (EdlDRO.dgAdjustmentNegDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            obj.StockID = objDoc.StockID;
            obj.QtyNeg = obj.UnitItem;
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgAdjustmentNegDetail obj = (EdlDRO.dgAdjustmentNegDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (obj.BatchID == 0)
            {
                obj.WareHID = 0;
                obj.WareHName = "";
                obj.QtyNeg = 0;
            }
        }
        private void WareHID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgAdjustmentNegDetail obj = (EdlDRO.dgAdjustmentNegDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (obj.WareHID == 0)
            {
                obj.QtyNeg = 0;
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValid
        private void dtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDocAdjustmentNeg obj = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
            if (dtgDetail.CurrentColumn != null & obj.Detail.Count > dtgDetail.SelectedIndex)
                obj.Detail[dtgDetail.SelectedIndex].Validate = dtgDetail.CurrentColumn.DisplayIndex == 1 || dtgDetail.CurrentColumn.DisplayIndex == 7 ? true : false;
        }
        #endregion

        #region dtgDetail_DataGridColumEdit
        private void dtgDetail_DataGridColumEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgAdjustmentNegDetail obj;
            Edl256.edComboBox cbo = dtgDetail.cboEntity;
            if (cbo != null)
                obj = new EdlDRO.dgAdjustmentNegDetail() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                obj = (EdlDRO.dgAdjustmentNegDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            SetDataGridColumnEdit(obj);
        }

        private void SetDataGridColumnEdit(EdlDRO.dgAdjustmentNegDetail obj)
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
            EdlDRO.cmDocAdjustmentNeg obj = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.cmDocAdjustmentNeg objDoc = (EdlDRO.cmDocAdjustmentNeg)_oEntContext;
            int a = 1;
        }
    }
}

