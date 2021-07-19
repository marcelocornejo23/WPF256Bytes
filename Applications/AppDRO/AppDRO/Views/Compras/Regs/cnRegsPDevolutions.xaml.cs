using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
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
        private int _rowheightmin = 20;
        private int _rowheightmax = 140;
        EdlDRO.Compras.cmRegDevolution objReg;
        int _RemPto;
        int _RemCopies;
        int _RemCopDif;
        private bool SelItem = false;
        public cnRegsPDevolutions()
        {
            _oEntContext = new EdlDRO.Compras.cmRegDevolution();
            EdlDRO.Compras.cmRegDevolution def = new EdlDRO.Compras.cmRegDevolution();
            Edl256.InpcHelper.ResetProperties(def);
            def.StockID = 1;
            def.NotDispatch = true;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Compras.cmRegDevolution)_oEntContext;
            dtgProdOrders.ItemsSource = objReg.ProductOrders;
            dtgProducts.ItemsSource = objReg.Products;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            GetParameters();
            dtgProducts._Action = Wpf256.Forms.Action.Insert;
            bntProdLoad.Visibility = UserLevelID == 1 ? Visibility.Visible : Visibility.Hidden;
            Init();
        }
        #endregion

        #region GetParameters
        private void GetParameters()
        {
            try
            {
                BrlERP.brAppDocTyp oBrl = new BrlERP.brAppDocTyp();
                List<EdlERP.enAppDocTyp> oAppDocTyp = oBrl.GetList("RX", "", Wpf256.bcApplication._UserLog);
                if (oAppDocTyp.Count > 0)
                {
                    _RemPto = oAppDocTyp[0].DocPto;
                    _RemCopies = oAppDocTyp[0].MaxCopies;
                    _RemCopDif = oAppDocTyp[0].DifCopies;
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
                objReg.RemPto = _RemPto;
                objReg.RemCopies = _RemCopies;
                objReg.RemCopDif = _RemCopDif;
                EntityID.SetCtrEnabled(true);
                StockID.IsEnabled = true;
                WorkNum.IsEnabled = true;
                btnSearch.IsEnabled = true;
                btnExit.IsEnabled = true;
                AgentID.IsEnabled = false;
                CarrierID.IsEnabled = false;
                btnPanel.IsEnabled = false;
                bntProdLoad.IsEnabled = false;
                PrinterDoc.IsEnabled = false;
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
                objReg.Cuit = oSupplier.Cuit;
                AgentID.UpdList(objReg.SupplierID, objReg.AgentID, true, SelItem);
                AgentID.IsEnabled = true;
            }
            else
            {
                objReg.AgentID = 0;
                objReg.CarrierID = 0;
                AgentID.IsEnabled = false;
                CarrierID.IsEnabled = false;
            }
        }
        #endregion

        #region AgentID_RaiseValueChanged
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objReg.AgentAddress = AgentID.oEntity.AgentAddress;
            objReg.AgentAddressNote = AgentID.oEntity.AgentAddressNote;
            objReg.AgentCityID = AgentID.oEntity.CityID;
            objReg.AgentCityName = AgentID.oEntity.AgentCityName;
            objReg.AgentCuit = AgentID.oEntity.AgentCuit;
            objReg.AgentGln = AgentID.oEntity.AgentGln;
            objReg.AgentName = AgentID.oEntity.AgentName;
            objReg.AgentPostalCode = AgentID.oEntity.AgentPostalCode;
            objReg.AgentProvCode = AgentID.oEntity.AgentProvCode;
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objReg.CarrierID, objReg.NotDispatch, true, SelItem);
            objReg.CarrierName = CarrierID.oEntity.CarrierName;
            CarrierID.IsEnabled = true;
        }
        #endregion

        #region CarrierID_RaiseValueChanged
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objReg.CarrierID = CarrierID.oEntity.CarrierID;
            objReg.CarrierName = CarrierID.oEntity.CarrierName;
            objReg.CarrierZoneID = CarrierID.oEntity.CarrierZoneID;
            objReg.CarrierZoneName = CarrierID.oEntity.CarrierZoneName;
        }
        #endregion

        #region btnPanel
        private void btnPanel_Click(object sender, RoutedEventArgs e)
        {
            if (btnPanel.HasUpperCase & dtgProducts.Items.Count > 0)
            {
                DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgProducts, dtgProducts.Items.Count - 1, 0);
                if (FirstCell != null) FirstCell.Focus();
            }
            else
            {
                foreach (Wpf256.CustomControls.ceDataGrid dtg in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.ceDataGrid>(btnPanel.UcFly))
                {
                    if (dtg.Items.Count > 0)
                    {
                        DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtg, dtg.Items.Count - 1, 0);
                        if (FirstCell != null) FirstCell.Focus();
                    }
                }
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            bool IsValid = true;
            if (!String.IsNullOrWhiteSpace(objReg.WorkNum))
            {
                if (objReg.WorkNum.Length > 13)
                {
                    Wpf256.CustomControls.TaskDialog.Show("EL NUMERO DE DEVOLUCION ES INCORRECTO");
                    objReg.WorkNum = "";
                    WorkNum.Focus();
                    IsValid = false;
                }
            }
            if (IsValid)
            {
                BrlDRO.Compras.brRegDevolutions oBrl = new BrlDRO.Compras.brRegDevolutions();
                try
                {
                    pgbBegin(4);
                    pgbUpdate(3);
                    oBrl.GetWorkOrdersDev(objReg, objReg.WorkNum, objReg.SupplierID, objReg.StockID, Wpf256.bcApplication._UserLog);
                    if (objReg.DevOrders.Count == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN ENVIOS PENDIENTES DE DEVOLUCION");
                        WorkNum.Focus();
                    }
                    else
                    {
                        PrinterDoc.UpdList(PrinterDoc.cboParameter);
                        PrinterDoc.IsEnabled = true;
                        objReg.RemPto = _RemPto;
                        EntityID.UpdList(objReg.SupplierID);
                        EntityID.SetCtrEnabled(false);
                        StockID.IsEnabled = false;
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
                finally
                {
                    pgbEnd();
                }
            }
        }
        #endregion

        #region BeginWorkOrder
        public void BeginWorkOrder()
        {
            objReg.SetProdOrders();
            bntProdLoad.IsEnabled = true;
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

        #region btnProdLoad
        private void btnProdLoad_Click(object sender, RoutedEventArgs e)
        {
            objReg.Products.Clear();
            objReg.Products.AddRange(objReg.DevOrders.Where(x => x.Proc).GroupBy(x => new { x.ProductID, x.BatchID, x.SerialID })
                .Select(y => new EdlDRO.Compras.dgWorkOrdDevProduct
                {
                    ApprovedPro = true,
                    ApprovedBat = true,
                    ApprovedSer = true,
                    ApprovedQty = true,
                    WarehID = 11,
                    WarehName = "DEV.COMPRAS",
                    IsLocked = true,
                    PackID = y.First().PackID,
                    LabelPack = y.First().LabelPack,
                    ProductID = y.First().ProductID,
                    ProductName = y.First().ProductName,
                    Detail = y.First().Detail,
                    BarCode = y.First().BarCode,
                    CTempID = y.First().CTempID,
                    CTempName = y.First().CTempName,
                    CTempNote = y.First().CTempNote,
                    BatchID = y.First().BatchID,
                    Batch = y.First().BatchName,
                    VtoDate = y.First().VtoDate,
                    SerialID = y.First().SerialID,
                    LabelCode = y.First().LabelCode,
                    TraceCode = y.First().TraceCode,
                    SerieLength = y.First().SerieLength,
                    UnitItem = y.First().UnitItem,
                    QtyDisp = objReg.DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID == y.First().SerialID).Sum(x => x.QtyOrd),
                    Quantity = objReg.DevOrders.Where(x => x.ProductID == y.First().ProductID & x.BatchID == y.First().BatchID & x.SerialID == y.First().SerialID).Sum(x => x.QtyOrd)
                }).ToList().OrderBy(x => x.ProdDesc).ThenBy(x => x.Batch).ThenBy(x => x.TraceGS1)); ;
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

        #region dtgProdOrders_RowDetailsVisibilityChanged

        private void dtgProdOrders_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            List<EdlDRO.Compras.dgProdOrdDev> Series = new List<EdlDRO.Compras.dgProdOrdDev>();
            Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcDataGrid>(e.DetailsElement))
            {
                dtg.IsReadOnly = dgp.IsReadOnly;
            }
            if (dtgProdOrders.SelectedIndex != -1)
            {
                int ProductID = objReg.ProductOrders[dtgProdOrders.SelectedIndex].ProductID;
                int BatchID = objReg.ProductOrders[dtgProdOrders.SelectedIndex].BatchID;
                Series.AddRange(objReg.ProdSerOrders.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID != 0).OrderBy(x => x.TraceGS1));
                foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                {
                    try
                    {
                        dtg.ItemsSource = Series;
                        dtg.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
                    }
                    catch { }
                }
            }
            var rows = Wpf256.DataGridHelper.GetDataGridRows(dtgProdOrders);
            foreach (DataGridRow row in rows)
            {
                row.Height = _rowheightmin;
            }
            if (dtgProdOrders.RowDetailVisible)
            {
                if (Series.Count > 0)
                {
                    int rowheightser = (Series.Count + (dtgProdOrders.SelectedIndex == 0 ? 0 : 1)) * _rowheightmin;
                    int rowheightmax = (rowheightser < _rowheightmax ? rowheightser : _rowheightmax);
                    foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                    {
                        try
                        {
                            dtg.HeadersVisibility = dtgProdOrders.SelectedIndex == 0 ? DataGridHeadersVisibility.None : DataGridHeadersVisibility.All;
                            dtg.Height = rowheightmax;
                            dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                            dtg.ItemsSource = Series;
                        }
                        catch { }
                    }
                    foreach (DataGridRow row in rows)
                    {
                        row.Height = dtgProdOrders.SelectedIndex != row.GetIndex() ? _rowheightmin : rowheightmax;
                    }
                }
            }
        }
        #endregion

        #region dtgProducts_MouseDoubleClick
        private void dtgProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                EdlDRO.Compras.dgWorkOrdDevProduct obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
                if (obj.ProductID != 0)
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
                            row.Height = 70;
                            row.DetailsVisibility = Visibility.Visible;
                        }
                        else
                        {
                            row.Height = 20;
                            row.DetailsVisibility = Visibility.Collapsed;
                        }
                    }
                }
            }
            catch { }
        }
        #endregion

        #region ProductID_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgWorkOrdDevProduct obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            for (int j = 0; j < objReg.ProdSerOrders.Count; j++)
            {
                if (objReg.ProdSerOrders[j].ProductID == obj.ProductID)
                {
                    obj.ApprovedPro = true;
                    if ((obj.PackID != 0 || obj.SerialID != 0) &
                        (Edl256.Helper.ConvertToInt32(objReg.ProdSerOrders[j].BatchID) == obj.BatchID))
                    {
                        obj.ApprovedBat = true;
                        if (objReg.ProdSerOrders[j].SerialID == obj.SerialID)
                        {
                            obj.ApprovedSer = true;
                            break;
                        }
                    }
                }
            }
            obj.MsgLocked = "DEBE INGRESARLO EN CANCELACION DE ENVIOS";
            obj.Quantity = obj.UnitItem;
            if (String.IsNullOrEmpty(obj.Error) & (obj.PackID != 0 || obj.SerialID != 0))
            {
                obj.QtyFocus = true;
                obj.QtyDes = CheckQty(obj.ProductID, obj.BatchID, obj.Quantity);
                obj.ApprovedQty = obj.Quantity == obj.QtyDes ? true : false;
                obj.IsLocked = obj.IsValid;
            }
        }
        #endregion

        #region BatchID_RaiseValueChanged
        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.dgWorkOrdDevProduct obj = (EdlDRO.Compras.dgWorkOrdDevProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
            if (obj.BatchID != 0)
            {
                for (int j = 0; j < objReg.ProdSerOrders.Count; j++)
                {
                    if (objReg.ProdSerOrders[j].ProductID == obj.ProductID)
                    {
                        if (Edl256.Helper.ConvertToInt32(objReg.ProdSerOrders[j].BatchID) == obj.BatchID)
                        {
                            obj.ApprovedBat = true;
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
            if (String.IsNullOrEmpty(obj.Error) & obj.Quantity != 0)
            {
                if (obj.PackID == 0 & obj.SerialID == 0)
                {
                    obj.QtyFocus = true;
                    obj.QtyDes = CheckQty(obj.ProductID, obj.BatchID, obj.Quantity);
                    obj.ApprovedQty = obj.Quantity == obj.QtyDes ? true : false;
                    obj.IsLocked = obj.IsValid;
                }
            }
        }

        private int CheckQty(int ProductID, int BatchID, int Quantity)
        {
            int RetVal = 0;
            for (int j = 0; j < objReg.ProdSerOrders.Count; j++)
            {
                if (objReg.ProdSerOrders[j].ProductID == ProductID &
                    objReg.ProdSerOrders[j].BatchID == BatchID &
                    objReg.ProdSerOrders[j].QtyOrd > objReg.ProdSerOrders[j].QtyDes)
                {
                    int QtyDes = objReg.ProdSerOrders[j].QtyFal >= Quantity ? Quantity : objReg.ProdSerOrders[j].QtyFal;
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
            int RetVal = 0;
            try
            {
                InitAfterProcess = true;
                pgbBegin(10);
                BrlDRO.Compras.brRegDevolutions oBrl = new BrlDRO.Compras.brRegDevolutions();
                RetVal = oBrl.UpdWorkOrdersDev(objReg, Wpf256.bcApplication._UserLog);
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
                    wiWorkPDevolutions winLabel = new wiWorkPDevolutions();
                    winLabel.cnReg = this;
                    win.DataContext = this.DataContext;
                    objReg.SetWorkDocs();
                    winLabel.dtgBoxLabel.ItemsSource = objReg.dgBoxLabel;
                    winLabel.dtgWorkDocs.ItemsSource = objReg.Devolutions;
                    winLabel.SetDataContext(objReg);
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
                List<EdlDRO.Compras.cmDocDevolution> objDocs = new List<EdlDRO.Compras.cmDocDevolution>();
                foreach (EdlDRO.Compras.dgDevolution item in objReg.Devolutions.Where(x => !String.IsNullOrWhiteSpace(x.Copies)))
                {
                    Copies = item.Copies;
                    EdlDRO.Compras.cmDocDevolution objDoc = new EdlDRO.Compras.cmDocDevolution();
                    objDoc.DocID = item.DocID;
                    objDoc.DocDate = item.DocDate;
                    objDoc.DocLet = item.DocLet;
                    objDoc.DocPto = item.DocPto;
                    objDoc.DocNum = item.DocNum;
                    objDoc.NoteHeader = item.Description + " Nº: " + Edl256.Helper.StrZero(item.DocID, 8);
                    objDoc.SupplierID = objReg.SupplierID;
                    objDoc.SupplierName = objReg.SupplierName;
                    objDoc.Address = objReg.Address;
                    objDoc.CityName = objReg.CityName;
                    objDoc.ProvCode = objReg.ProvCode;
                    objDoc.Cuit = objReg.Cuit;
                    objDoc.AgentID = objReg.AgentID;
                    objDoc.AgentName = objReg.AgentName;
                    objDoc.AgentAddress = objReg.AgentAddress;
                    objDoc.AgentAddressNote = objReg.AgentAddressNote;
                    objDoc.AgentCityName = objReg.AgentCityName;
                    objDoc.AgentPostalCode = objReg.AgentPostalCode;
                    objDoc.AgentProvCode = objReg.AgentProvCode;
                    objDoc.AgentGln = objReg.AgentGln;
                    objDoc.CarrierID = objReg.CarrierID;
                    objDoc.CarrierName = objReg.CarrierName;
                    objDoc.Detail.AddRange(objReg.DevolutionDetails.Where(x => x.DocID == objDoc.DocID));
                    objDocs.Add(objDoc);
                }
                if (!string.IsNullOrEmpty(Copies))
                {
                    string dsSort = "ComprobanteNumero ASC";
                    Reports.Ventas.dsComRemito.dtProductoDataTable dtProducts = new Reports.Ventas.dsComRemito.dtProductoDataTable();
                    Reports.Ventas.dsComRemito.dtComprobanteDataTable dtParent = new Reports.Ventas.dsComRemito.dtComprobanteDataTable();
                    BrlDRO.Compras.brDocDevolucion oBiz = new BrlDRO.Compras.brDocDevolucion();
                    List<EdlDRO.enDocRemito> Comprobantes = oBiz.GetComprobantes(objDocs);

                    #region DataTables
                    foreach (EdlDRO.enDocRemito item in Comprobantes)
                    {
                        string copies = objReg.Devolutions.Where(x => x.DocID == item.DocID).First().Copies;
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
                        objReg.PrinterDoc);
                }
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

