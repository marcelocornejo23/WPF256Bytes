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
    public partial class cnDocsPReceivings : Wpf256.cnDocs
    {
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private int WarehID=1;
        public cnDocsPReceivings()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocReceiving def = new EdlDRO.Compras.cmDocReceiving();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocReceiving();
            _oBrl = new BrlDRO.Compras.brDocsReceivings();
            InitializeComponent();
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            dtgDViewP.ItemsSource = obj.Pgroup;
            dtgDViewL.ItemsSource = obj.Detail;
            dtgDViewS.ItemsSource = obj.Series;
            dtgOrders.ItemsSource = obj.Orders;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocReceiving def = new EdlDRO.Compras.cmDocReceiving();
                Wpf256.InpcHelper.ResetProperties(def);
                def.LabFilter = true;
                def.DocTyp = "IC";
                def.EventTypeID = 2;
                def.StockID = 1;
                def.DocDate = DateTime.Now;
                def.Priority = 3;
                def.RemLet = "R";
                def.InvLet = bcApplication.IvaID == 1 ? "A" : "C";
                def.MinExpDate = DateTime.Now;
                _oNewContext = def;
                EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
                obj.LabFilter = true;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            btnSearch.IsEnabled = false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            SuppPayID.IsEnabled = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    obj.SuppPayID = oSupplier.SupplierID;
                    btnSearch.IsEnabled = true;
                }
                obj.InvLet = BrlERP.Comprobantes.ComprobanteHelper.GetDocLet(2, oSupplier.IvaID);
                FacTipoID.IsEnabled = obj.SupplierID == 0 ? false : true;
                LaboratoryID.IsEnabled = obj.SupplierID == 0 ? false : true;
                AgentID.IsEnabled = obj.SupplierID == 0 ? false : true;
            }
            if (obj.SupplierID == 0)
            {
                obj.SuppPayID = 0;
                obj.FacTypeID = 0;
                obj.InvTypeID = 0;
                obj.LaboratoryID = 0;
                obj.AgentID = 0;
            }
            SuppPayID.UpdList(obj.SuppPayID, true, true);
            FacTipoID.UpdList(obj.SupplierID, true, true);
            LaboratoryID.UpdList(obj.SupplierID, true);
            AgentID.UpdList(obj.SupplierID, true);
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (FacTipoID.oEntity.AccAcrID != null)
                {
                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                }
            }
            else
            {
                if (String.IsNullOrEmpty(obj.FacTipoID))
                {
                    obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                }
            }
        }
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            obj.SuppPayID = LaboratoryID.oEntity.SuppPayID == 0 & obj.SupplierID != 0 ? obj.SuppPayID : LaboratoryID.oEntity.SuppPayID;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (obj.DocID != 0)
            {
                obj.MinExpDate = obj.CreDate;
                BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                    //oBrl.GetOrders(obj.Orders, obj.DocID, Wpf256.bcApplication._UserLog);
                    BGW.RunWorkerAsync();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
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
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (View == "S")
            {
                if (obj.DocID != 0 & obj.Series.Count == 0)
                {
                    obj.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region GetPenOrd
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            int x = obj.EventTypeID;
            //GetPenOrd();
        }
        public void GetPenOrd()
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
                try
                {
                    oBrl.GetPenOrd(obj.Orders, obj.SupplierID, obj.FacTypeID, obj.StockID);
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
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region dtgDetail_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgReceivingDetail obj = (EdlDRO.Compras.dgReceivingDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            obj.WarehID = obj.WarehID == 0 ? WarehID : obj.WarehID;
            //if (dtgDetail.SelectedIndex >= 0)
            //{
            //    EdlDRO.Compras.cmDocReceiving objDoc = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            //    EdlDRO.Compras.dgReceivingDetail obj = (EdlDRO.Compras.dgReceivingDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            //    //if (objDoc.LaboratoryID != 0 & objDoc.LaboratoryID != obj.LaboratoryID)
            //    //{
            //    //    obj.IsInvalid = true;
            //    //    obj.MsgInvalid = "ESTE PRODUCTO ERTENECE AL LABORATORIO "  + obj.LaboratoryName.Trim();
            //    //}
            //}
        }
        #endregion

        #region dtgDetail_DataGridColumnEdit
        private void dtgDetail_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgReceivingDetail obj = (EdlDRO.Compras.dgReceivingDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            dtgDetail.Columns[4].IsReadOnly = obj.BatchID == 0 ? false : true;
            dtgDetail.Columns[5].IsReadOnly = obj.BatchID == 0 ? false : true;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            cell.IsTabStop = obj.BatchID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 5);
            cell.IsTabStop = obj.BatchID != 0 ? false : true;
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            //EdlERP.cmDocEntries obj = (EdlERP.cmDocEntries)_oEntContext;
            //decimal amountdeb = 0;
            //decimal amounthab = 0;
            //foreach (EdlERP.dgEntriesDetail item in obj.Detail)
            //{
            //    amountdeb += item.AmountDeb;
            //    amounthab += item.AmountHab;
            //}
            //if (amountdeb != amounthab) RetVal = "NO COINCIDE LA PARTIDA DOBLE";
            return RetVal;
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.Compras.cmDocReceiving obj = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
        }
    }
}


