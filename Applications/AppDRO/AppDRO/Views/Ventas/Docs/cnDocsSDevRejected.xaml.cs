using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class cnDocsSDevRejected : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocDevRejected objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private bool SelItem;
        public cnDocsSDevRejected()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDevRejected def = new EdlDRO.Ventas.cmDocDevRejected();
            Edl256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocDevRejected();
            _oBrl = new BrlDRO.Ventas.brDocsDevRejected();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocDevRejected)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewS.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("DV");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Ventas.cmDocDevRejected def = new EdlDRO.Ventas.cmDocDevRejected();
                Edl256.InpcHelper.ResetProperties(def);
                def.StockID = 1;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, true, true, SelItem);
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, SelItem);
                CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, SelItem);
                BrlDRO.Ventas.brDocsDevRejected oBrl = new BrlDRO.Ventas.brDocsDevRejected();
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
        #endregion

        #region dtgDetail_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgDevRejectedDetail objDet = (EdlDRO.Ventas.dgDevRejectedDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            objDet.StockID = objDoc.StockID;
            objDet.Quantity = objDet.UnitItem;
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgDevRejectedDetail objDet = (EdlDRO.Ventas.dgDevRejectedDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDet.BatchID == 0)
            {
                objDet.WarehID = 0;
                objDet.WarehName = "";
                objDet.Quantity = 0;
            }
        }
        private void WarehID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgDevRejectedDetail objDet = (EdlDRO.Ventas.dgDevRejectedDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDet.WarehID == 0)
            {
                objDet.Quantity = 0;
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
            EdlDRO.Ventas.dgDevRejectedDetail objDet;
            Edl256.edComboBox cbo = dtgDetail.cboEntity;
            if (cbo != null)
                objDet = new EdlDRO.Ventas.dgDevRejectedDetail() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                objDet = (EdlDRO.Ventas.dgDevRejectedDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            SetDataGridColumnEdit(objDet);
        }

        private void SetDataGridColumnEdit(EdlDRO.Ventas.dgDevRejectedDetail objDet)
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
        public override void Debug()
        {
        }
    }
}

