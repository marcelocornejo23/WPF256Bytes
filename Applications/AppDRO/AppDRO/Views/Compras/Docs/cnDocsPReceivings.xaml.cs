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
        private EdlDRO.Compras.cmDocReceiving objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private int WarehID = 1;
        private bool SelItem;
        public cnDocsPReceivings()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocReceiving ndf = new EdlDRO.Compras.cmDocReceiving();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.EventTypeID = 2;
            ndf.StockID = 1;
            ndf.DocDate = DateTime.Now;
            ndf.Priority = 3;
            ndf.RemLet = "R";
            ndf.InvLet = bcApplication.IvaID == 1 ? "A" : "C";
            ndf.MinExpMonth = 3;
            ndf.MaxExpMonth = 12;
            _oNewContext = ndf;
            EdlDRO.Compras.cmDocReceiving def = new EdlDRO.Compras.cmDocReceiving();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocReceiving();
            _oBrl = new BrlDRO.Compras.brDocsReceivings();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocReceiving)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Detail;
            dtgDViewS.ItemsSource = objDoc.Series;
            dtgOrders.ItemsSource = objDoc.Orders;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("IC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            SelItem = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            btnSearch.IsEnabled = false;
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            SuppPayID.IsEnabled = false;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    objDoc.SuppPayID = oSupplier.SuppPayID == 0 ? oSupplier.SupplierID : oSupplier.SuppPayID;
                    btnSearch.IsEnabled = true;
                }
                else
                {
                    objDoc.SuppPayID = 0;
                }
                objDoc.InvLet = BrlERP.Comprobantes.ComprobanteHelper.GetDocLet(2, oSupplier.IvaID);
                FacTipoID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
                LaboratoryID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
                AgentID.IsEnabled = objDoc.SupplierID == 0 ? false : true;
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                objDoc.FacTypeID = 0;
                objDoc.InvTypeID = 0;
                objDoc.LaboratoryID = 0;
                objDoc.AgentID = 0;
            }
            SuppPayID.UpdList(objDoc.SuppPayID, true, SelItem);
            bool SelFirstItem = true;   //fuerza que se elija el primer item
            //los q cargan ingresos seleccionana cualquier tipo de compra
            //lo deberia determinar la orden de compra
            FacTipoID.UpdList(objDoc.SupplierID, true, SelItem, SelFirstItem);
            LaboratoryID.UpdList(objDoc.SupplierID, true, SelItem);
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
            //if (objDoc.SupplierID == 0) 
            //{
            //    objDoc.IngID = 0;
            //    objDoc.CarrierID = 0;
            //    objDoc.Boxes = 0; 
            //    objDoc.Income = new EdlDRO.Compras.cmIncome();
            //}
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (FacTipoID.oEntity.AccAcrID != null)
                {
                    InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                }
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
        }
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.SuppPayID = LaboratoryID.oEntity.SuppPayID == 0 & objDoc.SupplierID != 0 ? objDoc.SuppPayID : LaboratoryID.oEntity.SuppPayID;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, SelItem);
                BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.ItemsList();
                    //oBrl.GetOrders(objDoc.Orders, objDoc.DocID, Wpf256.bcApplication._UserLog);

                    //NO LO UTIIZO PORQUE DA ERROR CUANDO SE CONSULTAN POR EJEMPLO
                    //TODOS LOS INGRESOS DE UN PROVEEDOR
                    //EL ERROR ES QUE NO SE PUEDEN EJECUTAR SIMULTANEAMENTE PROCESOS EN OTROS HILOS
                    //BGW.RunWorkerAsync();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                BrlDRO.Compras.brDocIncomes oBiz = new BrlDRO.Compras.brDocIncomes();
                try
                {
                    objDoc.Income = (EdlDRO.Compras.cmIncome)oBiz.GetData(objDoc.IngID.ToString(), Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        //public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        //{
        //    try
        //    {
        //        oSerial.Clear();
        //        BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
        //        sBrl.GetSeries(oSerial, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
        //    }
        //    catch { }
        //}
        public override void ItemDetailView(string View)
        {
            if (View == "S")
            {
                if (objDoc.DocID != 0 & objDoc.Series.Count == 0)
                {
                    oSerial.Clear();
                    BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                    sBrl.GetSeries(oSerial, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region GetPenOrd
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            //GetPenOrd();
        }
        public void GetPenOrd()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
                try
                {
                    oBrl.GetPenOrd(objDoc.Orders, objDoc.SupplierID, objDoc.FacTypeID, objDoc.StockID);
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
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region ProductID_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgReceivingDetail objDet = (EdlDRO.Compras.dgReceivingDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            objDet.WarehID = objDet.WarehID == 0 ? WarehID : objDet.WarehID;
        }
        #endregion

        #region dtgDetail_DataGridColumnEdit
        private void dtgDetail_New_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgReceivingDetail objDet = (EdlDRO.Compras.dgReceivingDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            bool SinLote = string.IsNullOrEmpty(objDet.Batch) || objDet.BatchID == 0 ? true : false;
            dtgDetail.Columns[4].IsReadOnly = SinLote ? false : true;
            dtgDetail.Columns[5].IsReadOnly = SinLote ? false : true;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            if (cell != null)
            {
                cell.IsTabStop = SinLote ? true : false;
                cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 5);
                cell.IsTabStop = SinLote ? true : false;
            }
        }
        private void dtgDetail_Edit_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgReceivingDetail objDet = (EdlDRO.Compras.dgReceivingDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            bool SinLote = string.IsNullOrEmpty(objDet.Batch) || objDet.BatchID == 0 ? true : false;
            dtgDetail.Columns[3].IsReadOnly = SinLote ? false : true;
            dtgDetail.Columns[4].IsReadOnly = SinLote ? false : true;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 3);
            if (cell != null)
            {
                cell.IsTabStop = SinLote ? true : false;
                cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
                cell.IsTabStop = SinLote ? true : false;
            }
        }
        #endregion

        #region dtgDetail_RowDetailsVisibilityChanged
        private void dtgDetail_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
            if (dgp.RowDetailVisible)
            {
                try
                {
                    objDoc.IncomesControl.Clear();
                    int ProductID = objDoc.Detail[dtgDetail.SelectedIndex].ProductID;
                    int BatchID = objDoc.Detail[dtgDetail.SelectedIndex].BatchID;
                    BrlDRO.brDocsIncomesControl oBrl = new BrlDRO.brDocsIncomesControl();
                    oBrl.GetIncomeControl(objDoc.IncomesControl, objDoc.DocTyp, objDoc.DocID, ProductID, BatchID, Wpf256.bcApplication._UserLog);
                    foreach (DataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                    {
                        dtg.ItemsSource = objDoc.IncomesControl;
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            BrlDRO.Compras.brDocsReceivings oBrl = new BrlDRO.Compras.brDocsReceivings();
            try
            {
                string DocExpDate = Edl256.Helper.DateToYYMM(objDoc.DocDate);
                foreach (EdlDRO.Compras.dgReceivingDetail item in objDoc.Detail)
                {
                    if (Convert.ToInt32(item.ExpDate) < Convert.ToInt32(DocExpDate))
                    {
                        RetVal += item.ProdDesc.Trim() + " LOTE: " + item.Batch.Trim() + " VTO: " + item.ExpDate + Environment.NewLine;
                    }
                }
                if (!String.IsNullOrEmpty(RetVal))
                {
                    RetVal = "PRODUCTOS VENCIDOS (VTO MINIMO: " + DocExpDate + ")" + Environment.NewLine + Environment.NewLine + RetVal;
                }
                else
                {
                    string MinExpDate = Edl256.Helper.DateToYYMM(objDoc.DocDate.AddMonths(objDoc.MinExpMonth));
                    string MaxExpDate = Edl256.Helper.DateToYYMM(objDoc.DocDate.AddMonths(objDoc.MaxExpMonth));
                    string MsgAlert = "";
                    foreach (EdlDRO.Compras.dgReceivingDetail item in objDoc.Detail)
                    {
                        if (Convert.ToInt32(item.ExpDate) < Convert.ToInt32(MinExpDate) || Convert.ToInt32(item.ExpDate) < Convert.ToInt32(MaxExpDate))
                        {
                            MsgAlert += item.ProdDesc.Trim() + " LOTE: " + item.Batch.Trim() + " VTO: " + item.ExpDate + Environment.NewLine;
                        }
                    }
                    if (!String.IsNullOrEmpty(MsgAlert))
                    {
                        MsgAlert = "PRODUCTOS CON PROXIMOS VENCIMIENTOS" + Environment.NewLine +
                            "(VTO MINIMO: " + MinExpDate + " VTO ACEPTABLE " + MaxExpDate + ")" +
                            Environment.NewLine + Environment.NewLine + MsgAlert;
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(MsgAlert, "DESEA CONTINUAR") == MessageBoxResult.No)
                            RetVal = "NODIALOG";
                    }
                    if (String.IsNullOrEmpty(RetVal))
                    {
                        if (objDoc.RemNum == 0 & objDoc.InvNum == 0)
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("NO HA REGISTRADO EL NUMERO DE REMITO O FACTURA", "DESEA CONTINUAR") == MessageBoxResult.No)
                                RetVal = "NODIALOG";
                        }
                        else
                        {
                            EdlDRO.Compras.enDocReg oEntity = oBrl.GetDocReg(objDoc, Wpf256.bcApplication._UserLog);
                            if (oEntity.DocID != 0)
                            {
                                string Msg = "YA SE HA REGISTRADO ESTE COMPROBANTE, INGRESO: " + Edl256.Helper.StrZero(oEntity.DocID, 8) +
                                    Environment.NewLine +
                                    (oEntity.RemNum > 0 ? "REMITO: " + Edl256.Helper.StrZero(oEntity.RemPto, 4) + "-" + Edl256.Helper.StrZero(oEntity.RemNum, 8) : "") +
                                    (oEntity.InvNum > 0 ? " FACTURA: " + Edl256.Helper.StrZero(oEntity.InvPto, 4) + "-" + Edl256.Helper.StrZero(oEntity.InvNum, 8) : "") +
                                    Environment.NewLine +
                                    oEntity.CreDate.ToString() + " " + oEntity.CreUser.Trim() +
                                    Environment.NewLine + Environment.NewLine +
                                    "DESEA AGREGAR MAS PRODUCTOS";
                                if (Wpf256.CustomControls.TaskDialog.ShowNoYes(Msg) == MessageBoxResult.No)
                                    RetVal = "NODIALOG";
                            }
                        }
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
            return RetVal;
        }
        #endregion

        #region ValidEdit
        public override string ValidEdit()
        {
            string RetVal = "";
            Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
            if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
            switch (obj.StdID)
            {
                case "A":
                    RetVal = "El Comprobante se encuentra Anulado";
                    break;
                    //case "X":
                    //    RetVal = "El Comprobante no se encuentra Pendiente";
                    //    break;
            }
            return RetVal;
        }
        #endregion

        #region ValidDuplicate
        public override string ValidDuplicate()
        {
            objDoc.DocDate = DateTime.Now;
            AgentID.UpdList(objDoc.SupplierID, objDoc.AgentID, true, true);
            return "";
        }
        #endregion

        #region ValidDelete
        //para borrar el registro de un remito de compra que ya tiene productos ingresados
        //el sistema podria notificar esta situacion y eliminar tambien todos los registros
        //sto.IncomesControl, pero si fuesen productos seriados se eliminarian las series
        //que pueden estar transmitidas a SNT
        //FALTARIA AGREGAR EN EL TRIGGER dReceivings que borre sto.IncomesControl
        //POR AHORA NO LO VOY A PERMITIR y la unica solucion es ir previamente a eliminar
        //los ingresos de productos registrados, luego al quedar sin ingresos se puede borrar
        //public override string ValidDelete()
        //{
        //    string RetVal = "";
        //    Edl256.cmDocs obj = (Edl256.cmDocs)_oEntContext;
        //    if (obj.Closed != null && (bool)obj.Closed) return "Pertenece a un Periodo Anterior que ha sido Cerrado";
        //    //if (obj.StdID == "X" || obj.StdID == "F")
        //    //    return "El Comprobante no se encuentra Pendiente";
        //    //RetVal = obj.ValidLocked();
        //    if(String.IsNullOrEmpty(RetVal) & objDoc.SumQtyIng>0)
        //    {
        //        RetVal = "*Existen Productos con unidades ya Ingresadas" +
        //            Environment.NewLine + "Se eliminaran todos los productos ingresados";
        //    }
        //    return RetVal;
        //}
        #endregion
        public override void Debug()
        {
        }
    }
}


