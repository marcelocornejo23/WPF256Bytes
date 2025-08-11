using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    public partial class cnRegsSInvoices : Wpf256.cnRegs
    {
        EdlDRO.Ventas.cmRegWorkOrder objReg;
        private List<EdlERP.cmVarParams> _wsAfipParams = new List<EdlERP.cmVarParams>();
        string _InvLet;
        int _InvPto;
        int _RemPto;
        string _RemCai;
        DateTime _RemCaiExp;
        public Edl256.enParameters _oParameters;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        public cnRegsSInvoices()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegWorkOrder();
            EdlDRO.Ventas.cmRegWorkOrder def = new EdlDRO.Ventas.cmRegWorkOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DocTyp = "FV";
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            dtgProdOrders.ItemsSource = objReg.dgProdOrders;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            GetParameters();
            dtgProducts.FormAction = Wpf256.Forms.Action.Insert;
            bntProdLoad.Visibility = Wpf256.bcApplication._oUserLog.UserGroupID == 1 ? Visibility.Visible : Visibility.Hidden;
            Init();
        }
        #endregion

        #region GetParameters
        private void GetParameters()
        {
            try
            {
                BrlERP.brVarParams oPar = new BrlERP.brVarParams();
                _wsAfipParams = oPar.GetVarParams("WsAfip", Wpf256.bcApplication._UserLog);
                BrlERP.brAppDocTyp oBrl = new BrlERP.brAppDocTyp();
                List<EdlERP.enAppDocTyp> oAppDocTypR = oBrl.GetList("RV", "", Wpf256.bcApplication._UserLog);
                if (oAppDocTypR.Count > 0)
                {
                    _RemPto = oAppDocTypR[0].DocPto;
                    _RemCai = oAppDocTypR[0].Cai;
                    _RemCaiExp = oAppDocTypR[0].CaiExp;
                }
                List<EdlERP.enAppDocTyp> oAppDocTypF = oBrl.GetList("FV", "", Wpf256.bcApplication._UserLog);
                if (oAppDocTypF.Count > 0)
                {
                    _InvLet = oAppDocTypF[0].DocLet;
                    _InvPto = oAppDocTypF[0].DocPto;
                }
                BrlERP.brParameters oBiz = new BrlERP.brParameters();
                _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1FVFC");
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                objReg.StopFacturas = par.StopFacturas;
                objReg.wsAfipFElect = par.wsAfipFElect;
                objReg.IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
                _IvaTasas = par.IvaTasas;
                _Taxes = par.Taxes;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                WorkNum.IsEnabled = true;
                btnSearch.IsEnabled = true;
                btnExit.IsEnabled = true;
                btnSearch.Background = btnExit.Background;
                btnSearch.Foreground = btnExit.Foreground;
                InvTypeID.IsEnabled = true;
                CustomerID.IsEnabled = true;
                AgentID.IsEnabled = true;
                CarrierID.IsEnabled = true;
                btnPanel.IsEnabled = false;
                bntProdLoad.IsEnabled = false;
                PrinterRem.IsEnabled = false;
                PrinterInv.IsEnabled = false;
                WorkNum.Focus();
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                dtgProducts.ItemsSource = "";
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ReInit
        public override void ReInit()
        {
            try
            {
                for (int i = 0; i < objReg.dgWorkOrders.Count; i++)
                {
                    if (objReg.dgWorkOrders[i].QtyDes == 0)
                    {
                        objReg.WorkID = objReg.dgWorkOrders[i].WorkID;
                        objReg.NoteDoc = objReg.dgWorkOrders[i].NoteDoc;
                        objReg.RemCopies = objReg.dgWorkOrders[i].RemCopies;
                        objReg.RemCopDif = objReg.dgWorkOrders[i].RemCopDif;
                        objReg.InvCopies = objReg.dgWorkOrders[i].InvCopies;
                        objReg.InvCopDif = objReg.dgWorkOrders[i].InvCopDif;
                        break;
                    }
                }

                dtgProducts.ItemsSource = "";
                BeginWorkOrder();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnPanel
        private void btnPanel_Click(object sender, RoutedEventArgs e)
        {
            //if (btnPanel.HasUpperCase & dtgPackagesBoxCod.Items.Count > 0)
            //{
            //    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgPackagesBoxCod, dtgPackagesBoxCod.Items.Count - 1, 0);
            //    if (FirstCell != null) FirstCell.Focus();
            //}
            //else
            //{
            //    foreach (Wpf256.CustomControls.ceDataGrid dtg in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ceDataGrid>(btnPanel.UcFly))
            //    {
            //        if (dtg.Items.Count > 0)
            //        {
            //            DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtg, dtg.Items.Count - 1, 0);
            //            if (FirstCell != null) FirstCell.Focus();
            //        }
            //    }
            //}
        }
        #endregion

        #region btnSearch
        private void WorkNum_RaiseLostFocus(object sender, RoutedEventArgs e)
        {
            Search(false);
        }
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            Search(true);
        }
        private void Search(bool IsValid)
        {
            if (!String.IsNullOrWhiteSpace(objReg.WorkNum))
            {
                if (objReg.WorkNum.Length != 13)
                {
                    Wpf256.CustomControls.TaskDialog.Show("EL NUMERO DE ORDEN ES INCORRECTO");
                    objReg.WorkNum = "";
                    WorkNum.Focus();
                    IsValid = false;
                }
                else
                {
                    objReg.WorkID = Convert.ToInt32(objReg.WorkNum.Substring(3, 10));
                    IsValid = true;
                }
            }
            if (IsValid)
            {
                BrlDRO.brRegSInvoices oBrl = new BrlDRO.brRegSInvoices();
                try
                {
                    int workid = objReg.WorkID;
                    oBrl.GetWorkOrders(objReg, Wpf256.bcApplication._UserLog);
                    if (objReg.WorkOrders.Count == 0)
                    {
                        string Msg = "NO EXISTEN ORDENES PENDIENTES DE FACTURACION";
                        if (workid > 0)
                        {
                            Msg = oBrl.GetWorkOrderChk(workid, Wpf256.bcApplication._UserLog);
                        }
                        Wpf256.CustomControls.TaskDialog.Show(Msg);
                        WorkNum.Focus();
                    }
                    else
                    {
                        objReg.Remitos = "";
                        foreach (EdlDRO.Ventas.cmWorkOrder item in objReg.WorkOrders)
                        {
                            foreach (EdlDRO.Ventas.cmDocOrder itep in item.Orders)
                            {
                                objReg.Remitos += itep.DisNum.ToString() + ",";
                            }
                        }
                        if(String.IsNullOrEmpty(objReg.Remitos))
                        {
                            Wpf256.CustomControls.TaskDialog.Show("NO SE HAN ESPECIFICADO LOS NUMEROS DE REMITOS");
                            IsValid = false;
                        }
                        else
                        {
                            objReg.Remitos = objReg.Remitos.Substring(0, objReg.Remitos.Length - 1);
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes("SE PROCESARAN LOS SIGUIENTES REMITOS",
                                objReg.Remitos + Environment.NewLine + Environment.NewLine + 
                                "DESEA CONTINUAR") == MessageBoxResult.No)
                                IsValid = false;
                        }
                        if (!IsValid)
                        {
                            objReg.WorkNum = "";
                            objReg.Remitos = "";
                            objReg.WorkOrders.Clear();
                            objReg.dgWorkOrders.Clear();
                            objReg.dgProdOrders.Clear();
                            WorkNum.Focus();
                        }
                        else
                        {
                            PrinterRem.UpdList(MenuID, PrinterRem.cboParameter);
                            PrinterRem.IsEnabled = true;
                            PrinterInv.UpdList(MenuID, PrinterInv.cboParameter);
                            PrinterInv.IsEnabled = true;
                            objReg.InvLet = _InvLet;
                            objReg.InvPto = _InvPto;
                            objReg.RemPto = _RemPto;
                            objReg.RemCai = _RemCai;
                            objReg.RemCaiExp = _RemCaiExp;
                            CustomerID.UpdList(objReg.CustomerID);
                            AgentID.UpdList(objReg.AgentID);
                            WorkNum.IsEnabled = false;
                            btnSearch.IsEnabled = false;
                            btnExit.IsEnabled = false;
                            InvTypeID.IsEnabled = false;
                            CustomerID.IsEnabled = false;
                            AgentID.IsEnabled = false;
                            CarrierID.IsEnabled = false;
                            btnPanel.IsEnabled = true;
                            btnSearch.Background = btnExit.Background;
                            btnSearch.Foreground = btnExit.Foreground;
                            if (objReg.GenInvoices)
                            {
                                BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
                                List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(objReg.FacTypeID == 0 ? 0 : objReg.CustInvID, Wpf256.bcApplication._UserLog);
                                for (int i = 0; i < _Taxes.Count; i++)
                                {
                                    if (_Taxes[i].TaxTypeID == 3)
                                        _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).First();  //.Single();
                                }
                                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                                objReg.IvaTaxID = par.IvaTaxIDSal;
                                objReg.Taxes = _Taxes;
                            }
                            BeginWorkOrder();
                        }
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region BeginWorkOrder
        private void BeginWorkOrder()
        {
            bntProdLoad.IsEnabled = true;
            foreach (cnWorkOrders uc in ControlsHelper.FindVisualChildren<cnWorkOrders>(this))
            {
                uc.Update();
            }
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            dtgProducts.ItemsSource = objReg.Products;
            dtgProducts.IsReadOnly = false;
            dtgProducts.SelectedIndex = 0;
            DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgProducts, 0, 0);
            if (FirstCell != null) FirstCell.Focus();
        }
        #endregion

        #region btnExit
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                chw.Close();
            }
        }
        #endregion

        #region ProductID_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            for (int j = 0; j < objReg.dgProdOrders.Count; j++)
            {
                if (objReg.dgProdOrders[j].ProductID == obj.ProductID)
                {
                    obj.ApprovedPro = true;
                    if ((obj.PackID != 0 || obj.SerialID != 0) &
                        (Edl256.Helper.ConvertToInt32(objReg.dgProdOrders[j].ExpDate) ==
                            Edl256.Helper.ConvertToInt32(obj.ExpDate)))
                    {
                        obj.ApprovedExp = true;
                        break;
                    }
                }
            }
            obj.MsgLocked = "DEBE INGRESARLO EN CANCELACION DE ENVIOS";
            obj.Quantity = obj.UnitItem;
            if (obj.PackID != 0 || obj.SerialID != 0)
            {
                obj.QtyFocus = true;
                obj.QtyDes = CheckQty(obj.ProductID, obj.ExpDate, obj.Quantity);
                obj.ApprovedQty = obj.Quantity == obj.QtyDes ? true : false;
                obj.IsLocked = obj.IsValid;
            }
        }
        #endregion

        #region BatchID_RaiseValueChanged
        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.BatchID != 0)
            {
                EdlDRO.Ventas.cmRegWorkOrder oEnt = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
                for (int j = 0; j < objReg.dgProdOrders.Count; j++)
                {
                    if (objReg.dgProdOrders[j].ProductID == obj.ProductID)
                    {
                        if (Edl256.Helper.ConvertToInt32(objReg.dgProdOrders[j].ExpDate) ==
                        Edl256.Helper.ConvertToInt32(obj.ExpDate))
                        {
                            obj.ApprovedExp = true;
                            break;
                        }
                    }
                }
            }
            else
            {
                obj.WarehID = 0;
                obj.WarehName = "";
                obj.Quantity = 0;
            }
        }
        #endregion

        #region WarehID_RaiseValueChanged
        private void WarehID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.WarehID == 0)
            {
                obj.Quantity = 0;
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValue
        private void dtgProducts_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.Quantity != 0)
            {
                if (obj.PackID == 0 & obj.SerialID == 0)
                {
                    obj.QtyFocus = true;
                    obj.QtyDes = CheckQty(obj.ProductID, obj.ExpDate, obj.Quantity);
                    obj.ApprovedQty = obj.Quantity == obj.QtyDes ? true : false;
                    obj.IsLocked = obj.IsValid;
                }
            }
        }

        private int CheckQty(int ProductID, string ExpDate, int Quantity)
        {
            int RetVal = 0;
            for (int j = 0; j < objReg.dgProdOrders.Count; j++)
            {
                if (objReg.dgProdOrders[j].ProductID == ProductID &
                    Edl256.Helper.ConvertToInt32(objReg.dgProdOrders[j].ExpDate) ==
                    Edl256.Helper.ConvertToInt32(ExpDate) &
                    objReg.dgProdOrders[j].QtyOrd > objReg.dgProdOrders[j].QtyDes)
                {
                    int QtyDes = objReg.dgProdOrders[j].QtyFal >= Quantity ? Quantity : objReg.dgProdOrders[j].QtyFal;
                    objReg.dgProdOrders[j].QtyDes = objReg.dgProdOrders[j].QtyDes + QtyDes;
                    Quantity = Quantity - QtyDes;
                    RetVal = RetVal + QtyDes;
                    if (Quantity == 0)
                        break;
                }
            }
            return RetVal;
        }
        #endregion

        #region dtgProducts_DataGridCellValid
        private void dtgProducts_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (dtgProducts.CurrentColumn != null & objReg.Products.Count > dtgProducts.SelectedIndex)
                objReg.Products[dtgProducts.SelectedIndex].Validate = dtgProducts.CurrentColumn.DisplayIndex == 0 || dtgProducts.CurrentColumn.DisplayIndex == 5 ? true : false;
        }
        #endregion

        #region dtgProducts_DataGridColumnEdit
        private void dtgProducts_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj;
            Edl256.edComboBox cbo = dtgProducts.cboEntity;
            if (cbo != null)
                obj = new EdlDRO.Ventas.dgWorkOrderProduct() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            SetDataGridColumnEdit(obj);
        }

        private void SetDataGridColumnEdit(EdlDRO.Ventas.dgWorkOrderProduct obj)
        {
            dtgProducts.Columns[2].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgProducts.Columns[4].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgProducts.Columns[5].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgProducts, dtgProducts.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 2);
            if (cell != null)
            {
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 4);
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 5);
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            EdlDRO.Ventas.cmRegWorkOrder oEnt = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            if (objReg.SubQtyFal != 0)
                RetVal = "TODAVIA FALTAN UNIDADES PARA COMPLETAR LA ORDEN DE TRABAJO";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                InitAfterProcess = true;
                pgbBegin(10);
                objReg.SetDispacthNotes();
                BrlDRO.brRegSInvoices oBrl = new BrlDRO.brRegSInvoices();
                if (objReg.DispatchNotes.Where(x => x.WorkID == objReg.WorkID).ToList().Count > 0)
                {
                    oBrl.UpdWorkOrdersDis(objReg.DispatchNotes.Where(x => x.WorkID == objReg.WorkID).ToList(),
                        Wpf256.bcApplication._UserLog);
                    PrintRem(objReg.DispatchNotes.Where(x => x.WorkID == objReg.WorkID).ToList());
                }
                pgbUpdate(5);
                objReg.SetInvoices();
                if (objReg.Invoices.Where(x => x.WorkID == objReg.WorkID).ToList().Count > 0)
                {
                    oBrl.UpdWorkOrdersAut(objReg.Invoices.Where(x => x.WorkID == objReg.WorkID).ToList(),
                        _wsAfipParams, Wpf256.bcApplication.Service, Wpf256.bcApplication.AfipTesting,
                        Wpf256.bcApplication._UserLog);
                    oBrl.UpdWorkOrdersInv(objReg.Invoices.Where(x => x.WorkID == objReg.WorkID &
                        !String.IsNullOrEmpty(x.Cai)).ToList(), Wpf256.bcApplication._UserLog);
                    PrintInv(objReg.Invoices.Where(x => x.WorkID == objReg.WorkID &
                        !String.IsNullOrEmpty(x.Cai)).ToList());
                }
                pgbUpdate(9);
                for (int i = 0; i < objReg.dgWorkOrders.Count; i++)
                {
                    if (objReg.dgWorkOrders[i].QtyDes == 0)
                    {
                        InitAfterProcess = false;
                        break;
                    }
                }
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal.ToString();
        }
        #endregion

        #region EndProcess
        public override void Cancel()
        {
            if (objReg.DispatchNotes.Where(x => x.DocNum > 0).ToList().Count > 0 || objReg.Invoices.Where(x => x.DocNum > 0).ToList().Count > 0)
                EndProc();
        }
        public override void EndProcess()
        {
            EndProc();
        }
        private void EndProc()
        {
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Window win = ControlsHelper.FindParentWindow(chw);
                if (win != null)
                {
                    wiWorkOrders winLabel = new wiWorkOrders();
                    winLabel.cnReg = this;
                    win.DataContext = this.DataContext;
                    objReg.SetWorkDocs();
                    winLabel.dtgBoxLabel.ItemsSource = objReg.dgBoxLabel;
                    winLabel.dtgFacTypes.ItemsSource = objReg.dgFacTypes;
                    int dtgHeight = 183;
                    switch (objReg.dgFacTypes.Count)
                    {
                        case 1:
                            dtgHeight = 94;
                            break;
                        case 2:
                            dtgHeight = 165;
                            break;
                    }
                    winLabel.Height = 356 + dtgHeight + (objReg.dgFacTypes.Count == 1 ? 0 : 20);
                    winLabel.dtgFacTypes.Height = dtgHeight;
                    winLabel.dtgWorkDocs.ItemsSource = objReg.dgWorkDocs;
                    winLabel.SetDataContext(objReg);
                    winLabel.SubQtyRem.Visibility = objReg.dgFacTypes.Count == 1 ? Visibility.Collapsed : Visibility.Visible;
                    winLabel.SubQtyInv.Visibility = winLabel.SubQtyRem.Visibility;
                    winLabel.Owner = win;
                    winLabel.ShowDialog();
                }
            }
        }
        #endregion

        #region PrintDoc
        public override void PrintDoc()
        {
            try
            {
                string Copies = "";
                List<EdlDRO.Ventas.rgDocDispatchNote> objRems = new List<EdlDRO.Ventas.rgDocDispatchNote>();
                foreach (EdlDRO.Ventas.dgWorkDoc item in objReg.dgWorkDocs.Where(x => !String.IsNullOrWhiteSpace(x.Copies) & x.DocLet == "R"))
                {
                    Copies = item.Copies;
                    objRems.Add(objReg.DispatchNotes.Where(x => x.DocID == item.DocID).First());
                }
                if (!string.IsNullOrEmpty(Copies))
                {
                    PrintRem(objRems);
                }
                List<EdlDRO.Ventas.rgDocInvoice> objInvs = new List<EdlDRO.Ventas.rgDocInvoice>();
                foreach (EdlDRO.Ventas.dgWorkDoc item in objReg.dgWorkDocs.Where(x => !String.IsNullOrWhiteSpace(x.Copies) & x.DocLet != "R"))
                {
                    Copies = item.Copies;
                    objInvs.Add(objReg.Invoices.Where(x => x.DocID == item.DocID).First());
                }
                if (!string.IsNullOrEmpty(Copies))
                {
                    PrintInv(objInvs);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region PrintRem
        private void PrintRem(List<EdlDRO.Ventas.rgDocDispatchNote> objDocs)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Ventas.dsComRemito.dtProductoDataTable dtProducts = new Reports.Ventas.dsComRemito.dtProductoDataTable();
                Reports.Ventas.dsComRemito.dtComprobanteDataTable dtParent = new Reports.Ventas.dsComRemito.dtComprobanteDataTable();
                BrlDRO.Ventas.brDocRemito oBiz = new BrlDRO.Ventas.brDocRemito();
                List<EdlDRO.enDocRemito> Comprobantes = oBiz.GetComprobantes(objDocs, Wpf256.bcApplication._UserLog);

                #region DataTables
                foreach (EdlDRO.enDocRemito item in Comprobantes)
                {
                    string copies = "";
                    if (objReg.dgWorkDocs.Count > 0)
                    {
                        copies = objReg.dgWorkDocs.Where(x => x.DocID == item.DocID & x.DocLet == "R").First().Copies;
                    }
                    else
                    {
                        string[] CopList = Edl256.Helper.GetDocCopiesNames(objDocs[0].Copies, objDocs[0].CopDif, 0);
                        copies = CopList[1].ToString();
                    }
                    dtParent.AdddtComprobanteRow(
                        item.DocID,
                        copies,
                        item.EmpresaRazonSocial,
                        item.EmpresaNombreFantasia,
                        item.EmpresaDomicilio,
                        item.EmpresaLocalidad,
                        item.EmpresaProvincia,
                        item.EmpresaCodigoPostal,
                        item.EmpresaCondicionIva,
                        item.EmpresaCUIT,
                        item.EmpresaGLN,
                        item.EmpresaCondicionIngresosBrutos,
                        item.EmpresaInscripcionIngresosBrutos,
                        item.EmpresaFechaInicioActividades,
                        item.EmpresaLogoCabecera,
                        item.EmpresaLogoDetalle,
                        item.ComprobanteCopia,
                        item.ComprobanteLetra,
                        item.ComprobanteCodigo,
                        item.Comprobante,
                        item.ComprobantePuntoVenta,
                        item.ComprobanteNumero,
                        item.ComprobanteCodigoBarras,
                        item.FechaEmision,
                        item.AgenteCodigo,
                        item.Agente,
                        item.AgenteGln,
                        item.AgenteDomicilio,
                        item.AgenteLocalidad,
                        item.AgenteProvincia,
                        item.AgenteCodigoPostal,
                        item.EntidadCodigo,
                        item.EntidadCuit,
                        item.Entidad,
                        item.EntidadLocalidad,
                        item.EntidadProvincia,
                        item.EntidadTipo,
                        item.Transporte,
                        item.Productos.Sum(x => x.Cantidad),
                        item.ObservacionesCabecera,
                        item.ObservacionesPie,
                        item.CAE,
                        item.CAEFechaVencimiento,
                        item.CAECodificado,
                        item.CAECodigoBarras,
                        item.DetalleTipo,
                        item.ObsAdicionales1,
                        item.ObsAdicionales2,
                        item.ObsAdicionales3,
                        item.Anulado);
                    foreach (EdlDRO.enRemitoDesProd det in item.Productos.OrderBy(x => x.Item))
                    {
                        dtProducts.AdddtProductoRow(
                            det.DocID,
                            det.Item,
                            det.ProductID,
                            det.Producto,
                            det.Laboratorio,
                            det.Obs,
                            det.Lote,
                            det.Vto,
                            det.Cantidad,
                            det.Serie);
                    }
                }
                #endregion
                bool GroupCopy = true;
                objReg.Copies = 1;
                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtProducts);
                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteRemito"];
                Type type = Type.GetType(Reporte);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                PrintReport(new Reports.Ventas.rpDocRemito(), dsSource, dsSort, GroupCopy,
                    objReg.PrinterRem);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("HUBO ERRORES EN EL PROCESO DE IMPRESION", ex);
            }
        }
        #endregion

        #region PrintInv
        private void PrintInv(List<EdlDRO.Ventas.rgDocInvoice> objDocs)
        {
            try
            {
                string dsSort = "ComprobanteNumero ASC";
                Reports.Deudores.dsComFactura.dtProductoDataTable dtProducts = new Reports.Deudores.dsComFactura.dtProductoDataTable();
                Reports.Deudores.dsComFactura.dtTributosDataTable dtTributos = new Reports.Deudores.dsComFactura.dtTributosDataTable();
                Reports.Deudores.dsComFactura.dtComprobanteDataTable dtParent = new Reports.Deudores.dsComFactura.dtComprobanteDataTable();

                BrlDRO.Ventas.brDocFactura oBiz = new BrlDRO.Ventas.brDocFactura();
                List<EdlDRO.Deudores.enDocFactura> Comprobantes = oBiz.GetComprobantes(objDocs);

                #region DataTables
                foreach (EdlDRO.Deudores.enDocFactura item in Comprobantes)
                {
                    string copies = "";
                    if (objReg.dgWorkDocs.Count > 0)
                    {
                        copies = objReg.dgWorkDocs.Where(x => x.DocID == item.DocID & x.DocLet != "R").First().Copies;
                    }
                    else
                    {
                        string[] CopList = Edl256.Helper.GetDocCopiesNames(objDocs[0].Copies, objDocs[0].CopDif, 0);
                        copies = CopList[1].ToString();
                    }
                    System.Drawing.Bitmap qrBitmap = Wpf256.ControlsHelper.GenQRBitmap(item.CAECodigoQR);
                    MemoryStream stream = new MemoryStream();
                    qrBitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                    Byte[] QRCodigo = stream.ToArray();

                    dtParent.AdddtComprobanteRow(
                        item.DocID,
                        copies,
                        item.EmpresaRazonSocial,
                        item.EmpresaNombreFantasia,
                        item.EmpresaDomicilio,
                        item.EmpresaLocalidad,
                        item.EmpresaProvincia,
                        item.EmpresaCodigoPostal,
                        item.EmpresaCondicionIva,
                        item.EmpresaCUIT,
                        item.EmpresaGLN,
                        item.EmpresaCondicionIngresosBrutos,
                        item.EmpresaInscripcionIngresosBrutos,
                        item.EmpresaFechaInicioActividades,
                        item.EmpresaLogoCabecera,
                        item.EmpresaLogoDetalle,
                        item.ComprobanteConcepto,
                        item.ComprobanteCopia,
                        item.ComprobanteLetra,
                        item.ComprobanteCodigo,
                        item.Comprobante,
                        item.ComprobantePuntoVenta,
                        item.ComprobanteNumero,
                        item.ComprobanteCodigoBarras,
                        item.FechaEmision,
                        item.FechaVencimiento,
                        item.CondicionVenta,
                        item.PlazoVencimiento,
                        item.FormaPago,
                        item.PlazoValores,
                        item.FechaPeriodoDesde,
                        item.FechaPeriodoHasta,
                        item.ClienteCodigo,
                        item.ClienteCondicionIva,
                        item.ClienteCuit,
                        item.ClienteGln,
                        item.ClienteRazonSocial,
                        item.ClienteDomicilio,
                        item.ClienteLocalidad,
                        item.ClienteProvincia,
                        item.ClienteCodigoPostal,
                        item.ObservacionesCabecera,
                        item.ObservacionesPie,
                        item.SubTotalDetalle,
                        item.DescuentoFinanciero,
                        item.DescuentoFinancieroImporte,
                        item.DescuentoFinancieroLeyenda,
                        item.DescuentoImporte1,
                        item.DescuentoImporte2,
                        item.DescuentoGeneral,
                        item.DescuentoGeneralImporte,
                        item.SubTotal,
                        item.IvaTasa1,
                        item.IvaImporte1,
                        item.IvaTasa2,
                        item.IvaImporte2,
                        item.PercepcionIva,
                        item.PercepcionIngresosBrutos,
                        item.PercepcionMunicipal,
                        item.OtrosTributos,
                        item.Total,
                        item.CAE,
                        item.CAEFechaVencimiento,
                        item.CAECodificado,
                        item.CAECodigoBarras,
                        QRCodigo,
                        item.DetalleTipo,
                        item.ObsAdicionales1,
                        item.ObsAdicionales2,
                        item.ObsAdicionales3,
                        item.ObsAdicionales4,
                        item.ObsAdicionales5,
                        item.ObsAdicionales6,
                        item.Anulado,
                        item.Remito);
                    foreach (EdlERP.Deudores.enFacturaTributo det in item.Tributos)
                    {
                        dtTributos.AdddtTributosRow(
                            det.DocID,
                            det.Descripcion,
                            det.Observaciones,
                            det.BaseImponible,
                            det.Alicuota,
                            det.Importe);
                    }
                    foreach (EdlDRO.Deudores.enFacturaDesProd det in item.Productos)
                    {
                        dtProducts.AdddtProductoRow(
                            det.DocID,
                            det.DisID,
                            det.RemDate,
                            det.RemPto,
                            det.RemNum,
                            det.Item,
                            det.ProductID,
                            det.Producto,
                            det.Laboratorio,
                            det.Obs,
                            det.Lote,
                            det.Vto,
                            det.PrecioBase,
                            det.Dto1,
                            det.Dto2,
                            det.PrecioUnitario,
                            det.Cantidad,
                            det.Total);
                    }
                }
                #endregion
                bool GroupCopy = true;
                objReg.Copies = 1;
                DataSet dsSource = new DataSet();
                dsSource.Tables.Add(dtParent);
                dsSource.Tables.Add(dtTributos);
                dsSource.Tables.Add(dtProducts);
                string Reporte = System.Configuration.ConfigurationManager.AppSettings["ReporteFactura"];
                Type type = Type.GetType(Reporte);
                ReportClass Report = (ReportClass)Activator.CreateInstance(type, true);
                PrintReport(new Reports.Deudores.rpDocFactura(), dsSource, dsSort, GroupCopy,
                    objReg.PrinterInv);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("HUBO ERRORES EN EL PROCESO DE IMPRESION", ex);
            }
        }
        #endregion

        #region btnProdLoad
        private void btnProdLoad_Click(object sender, RoutedEventArgs e)
        {
            bntProdLoad.IsEnabled = false;
            objReg.Products.Clear();
            try
            {
                BrlDRO.brRegSInvoices oBrl = new BrlDRO.brRegSInvoices();
                objReg.Products.AddRange(oBrl.GetWorkOrdersPro(objReg.WorkID, Wpf256.bcApplication._UserLog));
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

