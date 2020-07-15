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
        string _InvLet;
        int _InvPto;
        int _RemPto;
        public cnRegsSInvoices()
        {
            _oEntContext = new EdlDRO.Ventas.cmRegWorkOrder();
            EdlDRO.Ventas.cmRegWorkOrder def = new EdlDRO.Ventas.cmRegWorkOrder();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.InvLet = "C";
            def.InvPto = 2;
            def.RemPto = 4;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            dtgProdOrders.ItemsSource = obj.dgProdOrders;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _InvLet = "C";
            _InvPto = 2;
            _RemPto = 4;
            dtgProducts._Action = Wpf256.Forms.Action.Insert;
            Init();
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
                InvTypeID.IsEnabled = true;
                CustomerID.IsEnabled = true;
                LogAgentID.IsEnabled = true;
                CarrierID.IsEnabled = true;
                btnPanel.IsEnabled = false;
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
                EdlDRO.Ventas.cmRegWorkOrder oEnt = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
                for (int i = 0; i < oEnt.dgWorkOrders.Count; i++)
                {
                    if (oEnt.dgWorkOrders[i].QtyDes == 0)
                    {
                        oEnt.WorkID = oEnt.dgWorkOrders[i].WorkID;
                        oEnt.NoteDoc = oEnt.dgWorkOrders[i].NoteDoc;
                        oEnt.RemCopies = oEnt.dgWorkOrders[i].RemCopies;
                        oEnt.RemCopDif = oEnt.dgWorkOrders[i].RemCopDif;
                        oEnt.InvCopies = oEnt.dgWorkOrders[i].InvCopies;
                        oEnt.InvCopDif = oEnt.dgWorkOrders[i].InvCopDif;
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
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            bool IsValid = true;
            EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            if (!String.IsNullOrWhiteSpace(obj.WorkNum))
            {
                if (obj.WorkNum.Length != 13)
                {
                    Wpf256.CustomControls.TaskDialog.Show("EL NUMERO DE ORDEN ES INCORRECTO");
                    obj.WorkNum = "";
                    WorkNum.Focus();
                    IsValid = false;
                }
            }
            if (IsValid)
            {
                BrlDRO.brRegSInvoices oBrl = new BrlDRO.brRegSInvoices();
                try
                {
                    oBrl.GetWorkOrders(obj, obj.WorkNum,
                        obj.InvTypeID, obj.CustomerID, obj.LogAgentID, obj.CarrierID, Wpf256.bcApplication._UserLog);
                    if (obj.WorkOrders.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ENVIOS PENDIENTES DE FACTURACION");
                        WorkNum.Focus();
                    }
                    else
                    {
                        obj.InvLet = _InvLet;
                        obj.InvPto = _InvPto;
                        obj.RemPto = _RemPto;
                        CustomerID.UpdList(obj.CustomerID);
                        LogAgentID.UpdList(obj.LogAgentID);
                        WorkNum.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        btnExit.IsEnabled = false;
                        InvTypeID.IsEnabled = false;
                        CustomerID.IsEnabled = false;
                        LogAgentID.IsEnabled = false;
                        CarrierID.IsEnabled = false;
                        btnPanel.IsEnabled = true;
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
            foreach (cnWorkOrders uc in ControlsHelper.FindVisualChildren<cnWorkOrders>(this))
            {
                uc.Update();
            }
            EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            dtgProducts.ItemsSource = obj.Products;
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

        #region dtgProducts_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.cmRegWorkOrder oEnt = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            for (int j = 0; j < oEnt.dgProdOrders.Count; j++)
            {
                if (oEnt.dgProdOrders[j].ProductID == obj.ProductID)
                {
                    obj.ApprovedPro = true;
                    if ((obj.PackID != 0 || obj.SerialID != 0) &
                        (Edl256.Helper.ConvertToInt32(oEnt.dgProdOrders[j].ExpDate) <=
                            Edl256.Helper.ConvertToInt32(obj.ExpDate)))
                    {
                        obj.ApprovedExp = true;
                        break;
                    }
                }
            }
            obj.Quantity = obj.UnitItem;
            if (obj.PackID != 0 || obj.SerialID != 0)
            {
                obj.QtyFocus = true;
                obj.QtyDes=CheckQty(obj.ProductID, obj.ExpDate, obj.Quantity);
                obj.ApprovedQty = obj.Quantity == obj.QtyDes ? true : false;
                obj.IsLocked = obj.IsValid;
            }
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.BatchID != 0)
            {
                EdlDRO.Ventas.cmRegWorkOrder oEnt = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
                for (int j = 0; j < oEnt.dgProdOrders.Count; j++)
                {
                    if (oEnt.dgProdOrders[j].ProductID == obj.ProductID)
                    {
                        if (Edl256.Helper.ConvertToInt32(oEnt.dgProdOrders[j].ExpDate) <=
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
                obj.WareHID = 0;
                obj.WareHName = "";
                obj.Quantity = 0;
            }
        }
        private void WareHID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.WareHID == 0)
            {
                obj.Quantity = 0;
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValue
        private void dtgProducts_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.dgWorkOrderProduct obj = (EdlDRO.Ventas.dgWorkOrderProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            DataGridColumn col = dtgProducts.CurrentColumn;
            if (col != null)
            {
                if (col.DisplayIndex == 5)
                {
                    obj.QtyFocus = true;
                }
            }
            if (obj.Quantity != 0)
            {
                if (obj.PackID == 0 & obj.SerialID == 0)
                {
                    obj.QtyDes = CheckQty(obj.ProductID, obj.ExpDate, obj.Quantity);
                    obj.ApprovedQty = obj.Quantity == obj.QtyDes ? true : false;
                    obj.IsLocked = obj.IsValid;
                }
            }
        }

        private int CheckQty(int ProductID, string ExpDate, int Quantity)
        {
            int RetVal = 0;
            EdlDRO.Ventas.cmRegWorkOrder oEnt = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            for (int j = 0; j < oEnt.dgProdOrders.Count; j++)
            {
                if (oEnt.dgProdOrders[j].ProductID == ProductID &
                    Edl256.Helper.ConvertToInt32(oEnt.dgProdOrders[j].ExpDate) <=
                    Edl256.Helper.ConvertToInt32(ExpDate) &
                    oEnt.dgProdOrders[j].QtyOrd > oEnt.dgProdOrders[j].QtyDes)
                {
                    int QtyDes = oEnt.dgProdOrders[j].QtyFal >= Quantity ? Quantity : oEnt.dgProdOrders[j].QtyFal;
                    oEnt.dgProdOrders[j].QtyDes = oEnt.dgProdOrders[j].QtyDes + QtyDes;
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
            EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            if (dtgProducts.CurrentColumn != null & obj.Products.Count > dtgProducts.SelectedIndex)
                obj.Products[dtgProducts.SelectedIndex].Validate = dtgProducts.CurrentColumn.DisplayIndex == 0 || dtgProducts.CurrentColumn.DisplayIndex == 5 ? true : false;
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
            if (oEnt.SubQtyFal != 0)
                RetVal = "TODAVIA FALTAN UNIDADES PARA COMPLETAR LA ORDEN DE TRABAJO";
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                InitAfterProcess = true;
                pgbBegin(10);
                EdlDRO.Ventas.cmRegWorkOrder oEnt = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
                MessageBox.Show("GRABO COMPROBANTES");
                //pgbUpdate(5);
                //BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                //RetVal = oBrl.UpdShipments(obj, Wpf256.bcApplication._UserLog);
                //obj.ShipID = Wpf256.BaseHelper.ConvertToInt32(RetVal);
                for (int i = 0; i < oEnt.dgWorkOrders.Count; i++)
                { 
                    if(oEnt.dgWorkOrders[i].QtyDes==0)
                    {
                        InitAfterProcess = false;
                        break;
                    }
                }
                pgbEnd();
                if(InitAfterProcess)
                {
                    Dispatcher.Invoke(() =>
                    {
                        EndProcess();
                    });
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion


        #region EndProcess
        private void EndProcess()
        {
            bcChildWindow chw = ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Window win = ControlsHelper.FindParentWindow(chw);
                if (win != null)
                {
                    wiWorkOrders winLabel = new wiWorkOrders();
                    win.DataContext = this.DataContext;
                    EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)this.DataContext;
                    obj.SetWorkDocs();
                    winLabel.dtgBoxLabel.ItemsSource = obj.dgBoxLabel;
                    winLabel.dtgFacTypes.ItemsSource = obj.dgFacTypes;
                    int dtgHeight = 183;
                    switch (obj.dgFacTypes.Count)
                    {
                        case 1:
                            dtgHeight = 94;
                            break;
                        case 2:
                            dtgHeight = 165;
                            break;
                    }
                    winLabel.Height = 456 + dtgHeight + (obj.dgFacTypes.Count == 1 ? 0 : 20);
                    winLabel.dtgFacTypes.Height = dtgHeight;
                    winLabel.dtgWorkDocs.ItemsSource = obj.dgWorkDocs;
                    winLabel.SetDataContext(obj);
                    winLabel.SubQtyRem.Visibility = obj.dgFacTypes.Count == 1 ? Visibility.Collapsed : Visibility.Visible;
                    winLabel.SubQtyInv.Visibility = winLabel.SubQtyRem.Visibility;
                    winLabel.Owner = win;
                    winLabel.ShowDialog();
                }
            }
        }
        #endregion

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)_oEntContext;
            EndProcess();
        }

    }
}

