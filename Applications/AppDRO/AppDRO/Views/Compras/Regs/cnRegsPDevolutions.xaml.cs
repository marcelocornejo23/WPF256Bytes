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
    public partial class cnRegsPDevolutions : Wpf256.cnRegs
    {
        EdlDRO.Compras.cmRegPDevolution objReg;
        int _RemPto;
        private bool SelItem = true;
        public cnRegsPDevolutions()
        {
            _oEntContext = new EdlDRO.Compras.cmRegPDevolution();
            EdlDRO.Compras.cmRegPDevolution def = new EdlDRO.Compras.cmRegPDevolution();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.StockID = 1;
            def.RemPto = 4;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Compras.cmRegPDevolution)_oEntContext;
            dtgProdOrders.ItemsSource = objReg.ProdOrders;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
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
                EntityID.SetCtrEnabled(true);
                WorkNum.IsEnabled = true;
                btnSearch.IsEnabled = true;
                btnExit.IsEnabled = true;
                AgentID.IsEnabled = false;
                CarrierID.IsEnabled = false;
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
                EdlDRO.Compras.cmRegPDevolution oEnt = (EdlDRO.Compras.cmRegPDevolution)_oEntContext;
                for (int i = 0; i < objReg.WorkOrders.Count; i++)
                {
                    if (objReg.WorkOrders[i].QtyDes == 0)
                    {
                        objReg.WorkID = objReg.WorkOrders[i].WorkID;
                        objReg.NoteDoc = objReg.WorkOrders[i].NoteDoc;
                        objReg.RemCopies = objReg.WorkOrders[i].RemCopies;
                        objReg.RemCopDif = objReg.WorkOrders[i].RemCopDif;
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

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            if (oSupplier.Name != null)
            {
                objReg.SupplierID = oSupplier.SupplierID;
                objReg.SupplierName = oSupplier.Name;
                objReg.CityName = oSupplier.CityName;
                objReg.ProvCode = oSupplier.ProvCode;
            }
            AgentID.UpdList(objReg.SupplierID, objReg.AgentID, true, SelItem);
            AgentID.IsEnabled = true;
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objReg.CarrierID, true, SelItem);
            CarrierID.IsEnabled = true;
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
            if (!String.IsNullOrWhiteSpace(objReg.WorkNum))
            {
                if (objReg.WorkNum.Length != 13)
                {
                    Wpf256.CustomControls.TaskDialog.Show("EL NUMERO DE DEVOLUCION ES INCORRECTO");
                    objReg.WorkNum = "";
                    WorkNum.Focus();
                    IsValid = false;
                }
            }
            if (IsValid)
            {
                BrlDRO.brRegPDevolutions oBrl = new BrlDRO.brRegPDevolutions();
                try
                {
                    oBrl.GetWorkOrdersDev(objReg, objReg.WorkNum, objReg.SupplierID, Wpf256.bcApplication._UserLog);
                    if (objReg.DevOrders.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ENVIOS PENDIENTES DE FACTURACION");
                        WorkNum.Focus();
                    }
                    else
                    {
                        objReg.RemPto = _RemPto;
                        EntityID.SetCtrEnabled(false);
                        WorkNum.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        btnExit.IsEnabled = false;
                        btnPanel.IsEnabled = true;
                        popWorkOrders.Expand();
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
        public void BeginWorkOrder()
        {
            //foreach (cnWorkDevolutions uc in ControlsHelper.FindVisualChildren<cnWorkDevolutions>(this))
            //{
            //    uc.Update();
            //}
            objReg.SetProdOrders();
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

        #region dtgProdOrders_MouseDoubleClick
        private void dtgProdOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep != null && dep is DataGridRow)
            {
                DataGridRow row = dep as DataGridRow;
                if (row.DetailsVisibility == Visibility.Collapsed)
                {
                    row.Height = 20;
                    row.DetailsVisibility = Visibility.Visible;
                }
                else
                {
                    row.Height = 20;
                    row.DetailsVisibility = Visibility.Collapsed;
                }
            }
        }
        #endregion

        #region dtgProdOrders_RowDetailsVisibilityChanged
        private void dtgProdOrders_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            //EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)_oEntContext;
            //obj.EntryDetail.Clear();
            //int DocID = obj.Entries[dtgProdOrders.SelectedIndex].DocID;
            //var Query = obj.EntriesDetail.Where(x => x.DocID == DocID).OrderByDescending(x => x.IsDebit).ThenByDescending(x => x.Amount).ToList();
            //foreach (EdlERP.dgRegEntriesDetail item in Query)
            //{
            //    obj.EntryDetail.Add(item);
            //}
            //foreach (DataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            //{
            //    dtg.ItemsSource = Query;
            //    //obj.EntryDetail;
            //}
        }
        #endregion


        #region dtgProducts_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgWorkOrdDevProduct obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            for (int j = 0; j < objReg.ProdOrders.Count; j++)
            {
                if (objReg.ProdOrders[j].ProductID == obj.ProductID)
                {
                    obj.ApprovedPro = true;
                    if ((obj.PackID != 0 || obj.SerialID != 0) &
                        (Edl256.Helper.ConvertToInt32(objReg.ProdOrders[j].ExpDate) <=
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
            EdlDRO.Compras.dgWorkOrdDevProduct obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.BatchID != 0)
            {
                for (int j = 0; j < objReg.ProdOrders.Count; j++)
                {
                    if (objReg.ProdOrders[j].ProductID == obj.ProductID)
                    {
                        if (Edl256.Helper.ConvertToInt32(objReg.ProdOrders[j].ExpDate) <=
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
        private void WarehID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgWorkOrdDevProduct obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.WarehID == 0)
            {
                obj.Quantity = 0;
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValue
        private void dtgProducts_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgWorkOrdDevProduct obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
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
            for (int j = 0; j < objReg.ProdOrders.Count; j++)
            {
                if (objReg.ProdOrders[j].ProductID == ProductID &
                    Edl256.Helper.ConvertToInt32(objReg.ProdOrders[j].ExpDate) <=
                    Edl256.Helper.ConvertToInt32(ExpDate) &
                    objReg.ProdOrders[j].QtyOrd > objReg.ProdOrders[j].QtyDes)
                {
                    int QtyDes = objReg.ProdOrders[j].QtyFal >= Quantity ? Quantity : objReg.ProdOrders[j].QtyFal;
                    objReg.ProdOrders[j].QtyDes = objReg.ProdOrders[j].QtyDes + QtyDes;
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
            EdlDRO.Compras.dgWorkOrdDevProduct obj;
            Edl256.edComboBox cbo = dtgProducts.cboEntity;
            if (cbo != null)
                obj = new EdlDRO.Compras.dgWorkOrdDevProduct() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            SetDataGridColumnEdit(obj);
        }

        private void SetDataGridColumnEdit(EdlDRO.Compras.dgWorkOrdDevProduct obj)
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
            if (objReg.SubQtyFal != 0)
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
                MessageBox.Show("GRABO COMPROBANTES");
                //pgbUpdate(5);
                //BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                //RetVal = oBrl.UpdShipments(obj, Wpf256.bcApplication._UserLog);
                //obj.ShipID = Wpf256.BaseHelper.ConvertToInt32(RetVal);
                for (int i = 0; i < objReg.WorkOrders.Count; i++)
                { 
                    if(objReg.WorkOrders[i].QtyDes==0)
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
                //if (win != null)
                //{
                //    wiWorkOrders winLabel = new wiWorkOrders();
                //    win.DataContext = this.DataContext;
                //    objReg.SetWorkDocs();
                //    winLabel.dtgBoxLabel.ItemsSource = objReg.dgBoxLabel;
                //    winLabel.dtgFacTypes.ItemsSource = objReg.dgFacTypes;
                //    int dtgHeight = 183;
                //    switch (objReg.dgFacTypes.Count)
                //    {
                //        case 1:
                //            dtgHeight = 94;
                //            break;
                //        case 2:
                //            dtgHeight = 165;
                //            break;
                //    }
                //    winLabel.Height = 456 + dtgHeight + (objReg.dgFacTypes.Count == 1 ? 0 : 20);
                //    winLabel.dtgFacTypes.Height = dtgHeight;
                //    winLabel.dtgWorkDocs.ItemsSource = objReg.dgWorkDocs;
                //    winLabel.SetDataContext(objReg);
                //    winLabel.SubQtyRem.Visibility = objReg.dgFacTypes.Count == 1 ? Visibility.Collapsed : Visibility.Visible;
                //    winLabel.SubQtyInv.Visibility = winLabel.SubQtyRem.Visibility;
                //    winLabel.Owner = win;
                //    winLabel.ShowDialog();
                //}
            }
        }
        #endregion

        public override void Debug()
        {
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            EndProcess();
        }

    }
}

