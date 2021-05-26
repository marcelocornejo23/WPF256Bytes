using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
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
        string _InvLet;
        int _InvPto;
        int _RemPto;
        public cnRegsSInvoices()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegWorkOrder();
            EdlDRO.Ventas.cmRegWorkOrder def = new EdlDRO.Ventas.cmRegWorkOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.InvLet = "C";
            def.InvPto = 3;
            def.RemPto = 2;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            dtgProdOrders.ItemsSource = objReg.dgProdOrders;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _InvLet = "C";
            _InvPto = 2;
            _RemPto = 4;
            dtgProducts._Action = Wpf256.Forms.Action.Insert;
            bntProdLoad.Visibility = Wpf256.bcApplication._oUserLog.UserGroupID == 1 ? Visibility.Visible : Visibility.Hidden;
            btnFinalize.Visibility = Wpf256.bcApplication._oUserLog.UserGroupID == 1 ? Visibility.Visible : Visibility.Hidden;
            Init();
        }
        #endregion

        #region GetParameters
        private void GetParameters()
        {
            try
            {
                BrlERP.brAppDocTyp oBrl = new BrlERP.brAppDocTyp();
                List<EdlERP.enAppDocTyp> oAppDocTypR = oBrl.GetList("RV", "", Wpf256.bcApplication._UserLog);
                if (oAppDocTypR.Count > 0)
                {
                    _RemPto = oAppDocTypR[0].DocPto;
                }
                List<EdlERP.enAppDocTyp> oAppDocTypF = oBrl.GetList("FV", "", Wpf256.bcApplication._UserLog);
                if (oAppDocTypF.Count > 0)
                {
                    _InvPto = oAppDocTypF[0].DocPto;
                }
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
                btnFinalize.IsEnabled = false;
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
        private void WorkNum_RaiseLostFocuas(object sender, RoutedEventArgs e)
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
                    oBrl.GetWorkOrders(objReg, objReg.WorkID,
                        objReg.InvTypeID, objReg.CustomerID, objReg.AgentID, objReg.CarrierID, Wpf256.bcApplication._UserLog);
                    if (objReg.WorkOrders.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ORDENES PENDIENTES DE FACTURACION");
                        WorkNum.Focus();
                    }
                    else
                    {
                        objReg.InvLet = _InvLet;
                        objReg.InvPto = _InvPto;
                        objReg.RemPto = _RemPto;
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
                        BeginWorkOrder();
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
            btnFinalize.IsEnabled = true;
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
                        (Edl256.Helper.ConvertToInt32(objReg.dgProdOrders[j].ExpDate) <=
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
                obj.QtyDes=CheckQty(obj.ProductID, obj.ExpDate, obj.Quantity);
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
                        if (Edl256.Helper.ConvertToInt32(objReg.dgProdOrders[j].ExpDate) <=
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
                    Edl256.Helper.ConvertToInt32(objReg.dgProdOrders[j].ExpDate) <=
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
            cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 4);
            cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            cell = Wpf256.DataGridHelper.GetCell(dtgProducts, row, 5);
            cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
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
                //RetVal = oBrl.UpdWorkOrders(objReg, Wpf256.bcApplication._UserLog);
                pgbUpdate(5);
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
        public override void EndProcess()
        {
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Window win = ControlsHelper.FindParentWindow(chw);
                if (win != null)
                {
                    wiWorkOrders winLabel = new wiWorkOrders();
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

        #region btnFinalize
        private void btnFinalize_Click(object sender, RoutedEventArgs e)
        {
            EndProcess();
        }
        #endregion

        #region btnProdLoad
        private void btnProdLoad_Click(object sender, RoutedEventArgs e)
        {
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

