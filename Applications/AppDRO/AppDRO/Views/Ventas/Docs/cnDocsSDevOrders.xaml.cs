using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public partial class cnDocsSDevOrders : Wpf256.cnDocs
    {
        private int _rowheightmin = 20;
        private int _rowheightmax = 200;
        private EdlDRO.Ventas.cmDocDevOrder objDoc;
        private string _revlet = "R";
        private int _revpto = 0;
        private string _favlet = "C";
        private int _favpto = 0;
        public cnDocsSDevOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDevOrder ndf = new EdlDRO.Ventas.cmDocDevOrder();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.DocTyp = "PD";
            ndf.DocDate = DateTime.Now;
            ndf.Priority = 3;
            ndf.StockID = 1;
            ndf.DevLet = "R";
            ndf.DevPto = 2;
            ndf.DevDoc = "RV";
            _oNewContext = ndf;
            EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DevLet = "R";
            def.DevPto = 2;
            def.DevDoc = "RV";
            _oEntContext = new EdlDRO.Ventas.cmDocDevOrder();
            _oBrl = new BrlDRO.Ventas.brDocsDevOrders();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocDevOrder)_oEntContext;
            dtgPGroup.ItemsSource = objDoc.PGroup;
            dtgPGroup.NotReSizeRow = true;
        }

        #region InitCtrls
        public override void InitCtrls()
        {
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Insert ? true : false;
        }
        #endregion

        #region GetParameters
        public override void GetParameters()
        {
            btnSearch.IsEnabled = false;
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("PD");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            _revlet = par.RevLet;
            _revpto = par.RevPto;
            _favlet = par.FavLet;
            _favpto = par.FavPto;
            objDoc.DevLet = _revlet;
            objDoc.DevPto = _revpto;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                dtgPGroup.CanUserAddRows = true;
                dtgPGroup.Columns[0].IsReadOnly = false;
                dtgPGroup.Columns[7].IsReadOnly = true;
                btnSearch.IsEnabled = true;
                dtgPGroup.Columns[0].Width = 243;
                dtgPGroup.Columns[1].Width = 190;
                dtgPGroup.Columns[8].Visibility = Visibility.Collapsed;
                dtgPGroup.Columns[9].Width = 0;
                SumQtyDoc.Margin = new Thickness(622, 0, 0, 0);
                SumQtyDev.Margin = new Thickness(672, 0, 0, 0);
                SumQtyDis.Margin = new Thickness(722, 0, 0, 0);
                SumQtyOrd.Margin = new Thickness(772, 0, 0, 0);
                SumQtyIng.Width = 0;
            }
            else
            {
                dtgPGroup.CanUserAddRows = false;
                dtgPGroup.Columns[0].Width = 210;
                dtgPGroup.Columns[1].Width = 170;
                dtgPGroup.Columns[8].Visibility = Visibility.Visible;
                dtgPGroup.Columns[9].Width = 7;
                SumQtyDoc.Margin = new Thickness(565, 0, 0, 0);
                SumQtyDev.Margin = new Thickness(615, 0, 0, 0);
                SumQtyDis.Margin = new Thickness(665, 0, 0, 0);
                SumQtyOrd.Margin = new Thickness(715, 0, 0, 0);
                SumQtyIng.Width = 50;
            }
        }
        #endregion

        #region SetSearch   /*por defecto busca pendiente*/
        public override void SetSearch()
        {
            objDoc.StdID = " ";
        }
        #endregion

        #region SetQuery    /*si la busqueda tiene id resetea el estado*/
        public override void SetQuery()
        {
            objDoc.DevLet = objDoc.DocID != 0 || objDoc.DevNum == 0 ? "" : objDoc.DevLet;
            objDoc.DevPto = objDoc.DocID != 0 || objDoc.DevNum == 0 ? 0 : objDoc.DevPto;
            objDoc.StdID = objDoc.DocID != 0 ||
                objDoc.CreDate != DateTime.ParseExact("20010101", "yyyyMMdd", null) ||
                objDoc.DevNum != 0 ? objDoc.StdID = "" : objDoc.StdID;
            objDoc.DevDoc = "";
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            objDoc.Entity = oCustomer;
            if (FormAction != Wpf256.Forms.Action.Insert & FormAction != Wpf256.Forms.Action.Update)
            {
                objDoc.AgentID = 0;
            }
            else
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, true);
            }
            GetEmail();
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if ((objDoc.SNTCancel != null && !(bool)objDoc.SNTCancel) || AgentID.oEntity.ExcepDevVtas)
            {
                objDoc.SNTCancel = AgentID.oEntity.ExcepDevVtas;
            }
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, true);
        }
        #endregion

        #region DevDoc_HandlerValueChanged
        private void DevDoc_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.DevLet = objDoc.DevDoc == "AN" ? "X" : objDoc.DevDoc == "RV" ? _revlet : _favlet;
            objDoc.DevPto = objDoc.DevDoc == "AN" ? 0 : objDoc.DevDoc == "RV" ? _revpto : _favpto;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Ventas.brDocsDevOrders oBrl = new BrlDRO.Ventas.brDocsDevOrders();
                try
                {
                    oBrl.GetDetail(objDoc, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            int SerialID = 0;
            if (objDoc.PGroup.Count > 0)
                SerialID = objDoc.PGroup[0].SerialID;
            if ((String.IsNullOrEmpty(objDoc.DevLet) || objDoc.DevPto == 0 || objDoc.DevNum == 0) & SerialID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR EL COMPROBANTE O UNA DE LAS SERIES DESPACHADAS");
            }
            else
            {
                BrlDRO.Ventas.brDocsDevOrders oBrl = new BrlDRO.Ventas.brDocsDevOrders();
                try
                {
                    oBrl.GetDevOrdersDoc(objDoc, SerialID, Wpf256.bcApplication._UserLog);
                    if (objDoc.DevID == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRO NINGUN COMPROBANTE");
                    }
                    else
                    {
                        foreach (AppERP.ccCboDocCustomers ctrl in Wpf256.ControlsHelper.FindLogicalChildren<AppERP.ccCboDocCustomers>(EntityID))
                        {
                            ctrl.UpdList(objDoc.CustomerID);
                        }
                        AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, true);
                        CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, true);
                        EntityID.SetCtrEnabled(objDoc.DevLet == "X" ? true : false);
                        AgentID.IsEnabled = objDoc.DevLet == "X" ? true : false;
                        CarrierID.IsEnabled = objDoc.DevLet == "X" ? true : false;
                        StockID.IsEnabled = false;
                        DevLet.IsEnabled = false;
                        DevDoc.IsEnabled = false;
                        DevFCE.IsEnabled = false;
                        DevPto.IsEnabled = false;
                        DevNum.IsEnabled = false;
                        dtgPGroup.CanUserAddRows = false;
                        dtgPGroup.CanUserDeleteRows = false;
                        dtgPGroup.Columns[0].IsReadOnly = true;
                        dtgPGroup.Columns[7].IsReadOnly = false;
                        btnSearch.IsEnabled = false;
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
            try
            {
                if (objDoc.SumQtyOrd == 0)
                {
                    RetVal = "NO SE HA SOLICITADO NINGUN PRODUCTO";
                }
                else
                {
                    objDoc.DetSav.Clear();
                    foreach (EdlDRO.Ventas.dgDevOrderDetail item in objDoc.PGroup.Where(x => x.QtyOrd > 0))
                    {
                        int Series = objDoc.Detail.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID).Sum(x => x.QtyOrd);
                        if (Series == 0)
                            objDoc.DetSav.Add(item);
                        else
                            objDoc.DetSav.AddRange(objDoc.Detail.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID & x.QtyOrd > 0));
                    }
                    string Msg = "";
                    foreach (EdlDRO.Ventas.dgDevOrderDetail item in objDoc.PGroup.Where(x => x.NotExpand == false & x.QtyOrd > 0))
                    {
                        int Series = objDoc.Detail.Where(x => x.ProductID == item.ProductID & x.BatchID == item.BatchID).Sum(x => x.QtyOrd);
                        if (Series == 0)
                        {
                            Msg = "NO SE HAN ESPECIFICADO TODAS LAS SERIES SOLICITADAS";
                            break;
                        }
                    }
                    if (objDoc.InTransit != null && (bool)objDoc.InTransit)
                    {
                        objDoc.SNTCancel = true;
                        Msg = Msg + (!String.IsNullOrEmpty(Msg) ? Environment.NewLine + Environment.NewLine : "") +
                            "SE DEBERAN ANULAR LAS TRANSACCIONES DE VENTA INFORMADAS AL SNT DEBIDO A QUE LOS PRODUCTOS SE ENCUENTRAN EN EL TRANSPORTE";
                    }
                    if (objDoc.SNTCancel != null && (bool)objDoc.SNTCancel)
                    {
                        Msg = Msg + (!String.IsNullOrEmpty(Msg) ? Environment.NewLine + Environment.NewLine : "") +
                            "SE DEBERAN ANULAR LAS TRANSACCIONES DE VENTA INFORMADAS AL SNT";
                    }
                    if (!String.IsNullOrEmpty(Msg))
                    {
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONTROL DE VALIDACION",
                            Msg + Environment.NewLine + Environment.NewLine + "CONFIRME SI DESEA GRABAR ESTE COMPROBANTE") == MessageBoxResult.No)
                        {
                            RetVal = "NODIALOG";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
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

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
        }
        #endregion

        #region CustomCtrEnabled
        public override void CustomCtrEnabled(Wpf256.Forms.Action FormAction, bool ctrlsEnabled)
        {
            AgentID.IsEnabled = objDoc.DevLet == "X" ? true : false;
            CarrierID.IsEnabled = objDoc.DevLet == "X" ? true : false;
        }
        #endregion

        #region dtgPGroup_RowDetailsVisibilityChanged   
        private void dtgPGroup_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcDataGrid>(e.DetailsElement))
            {
                dtg.IsReadOnly = dgp.IsReadOnly;
            }
            if (dtgPGroup.SelectedIndex != -1)
            {
                objDoc.Series.Clear();
                int ProductID = objDoc.PGroup[dtgPGroup.SelectedIndex].ProductID;
                int BatchID = objDoc.PGroup[dtgPGroup.SelectedIndex].BatchID;
                objDoc.Series.AddRange(objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID != 0).OrderBy(x => x.TraceGS1));
                foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                {
                    try
                    {
                        dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                        dtg.ItemsSource = objDoc.Series;
                        dtg.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
                        if (FormAction == Wpf256.Forms.Action.Insert)
                        {
                            dtg.Columns[0].Width = 242;
                            dtg.Columns[3].Width = 240;
                            dtg.Columns[8].Width = 0;
                            dtg.Columns[9].Width = 0;
                        }
                        else
                        {
                            dtg.Columns[0].Width = 189;
                            dtg.Columns[3].Width = 240;
                            dtg.Columns[8].Width = 50;
                            dtg.Columns[9].Width = 7;
                        }
                    }
                    catch { }
                }
            }
            var rows = Wpf256.DataGridHelper.GetDataGridRows(dtgPGroup);
            foreach (DataGridRow row in rows)
            {
                row.Height = _rowheightmin;
            }
            if (dtgPGroup.RowDetailVisible)
            {
                if (objDoc.Series.Count > 0)
                {
                    int rowheightser = (objDoc.Series.Count + (dtgPGroup.SelectedIndex == 0 ? 0 : 1)) * _rowheightmin;
                    int rowheightmax = (rowheightser < _rowheightmax ? rowheightser : _rowheightmax);
                    foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                    {
                        try
                        {
                            dtg.HeadersVisibility = dtgPGroup.SelectedIndex == 0 ? DataGridHeadersVisibility.None : DataGridHeadersVisibility.All;
                            dtg.Height = rowheightmax;
                            dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                            dtg.ItemsSource = objDoc.Series;
                        }
                        catch { }
                    }
                    foreach (DataGridRow row in rows)
                    {
                        row.Height = dtgPGroup.SelectedIndex != row.GetIndex() ? _rowheightmin : rowheightmax;
                    }
                }
            }
        }
        #endregion

        #region dtgDetail_Click
        private bool IsDetailClick = false;
        private void dtgDetail_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_Click(true, e);
        }
        private void dtgDetail_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_Click(false, e);
        }
        private void dtgDetail_Click(bool IsLeftClick, MouseButtonEventArgs e)
        {
            IsDetailClick = true;
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridCell)
            {
                DataGridCell cell = dep as DataGridCell;
                if (cell != null && !dtgPGroup.IsReadOnly)
                {
                    int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                    if (cell.Column.Header.ToString() == "CAN.PED")
                    {
                        objDoc.Series[IndexRow].QtyOrd = IsLeftClick ? 0 : objDoc.Series[IndexRow].QtyDis;
                        int ProductID = objDoc.Series[IndexRow].ProductID;
                        int BatchID = objDoc.Series[IndexRow].BatchID;
                        int SerialID = objDoc.Series[IndexRow].SerialID;
                        int QtyOrd = objDoc.Series[IndexRow].QtyOrd;
                        objDoc.Detail.Where(x => x.SerialID == SerialID).Update(x => x.QtyOrd = QtyOrd);
                        objDoc.PGroup.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).
                            Update(x => x.QtyOrd = objDoc.Detail.Where(y => y.ProductID == ProductID & y.BatchID == BatchID).Sum(y => y.QtyOrd));
                    }
                }
            }
        }
        #endregion

        #region dtgPGroup_Click
        private void dtgPGroup_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgGroup_Click(true, e);
        }
        private void dtgPGroup_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgGroup_Click(false, e);
        }
        private void dtgGroup_Click(bool IsLeftClick, MouseButtonEventArgs e)
        {
            if (!dtgPGroup.IsReadOnly)
            {
                if (IsDetailClick)
                {
                    IsDetailClick = false;
                }
                else
                {
                    DependencyObject dep = (DependencyObject)e.OriginalSource;
                    while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
                    {
                        dep = VisualTreeHelper.GetParent(dep);
                    }
                    if (dep == null)
                        return;
                    if (dep is DataGridColumnHeader)
                    {
                        DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                        if (columnHeader.Content.ToString() == "CAN.PED")
                        {
                            objDoc.PGroup.Update(x => x.QtyOrd = IsLeftClick ? 0 : x.QtyDis);
                            objDoc.Detail.Update(x => x.QtyOrd = IsLeftClick ? 0 : x.QtyDis);
                        }
                    }
                    else
                    {
                        if (dep is DataGridCell)
                        {
                            DataGridCell cell = dep as DataGridCell;
                            if (cell != null)
                            {
                                int IndexRow = Wpf256.DataGridHelper.GetRowIndex(cell);
                                if (cell.Column.Header.ToString() == "CAN.PED")
                                {
                                    objDoc.PGroup[IndexRow].QtyOrd = IsLeftClick ? 0 : objDoc.PGroup[IndexRow].QtyDis;
                                    int ProductID = objDoc.PGroup[IndexRow].ProductID;
                                    int BatchID = objDoc.PGroup[IndexRow].BatchID;
                                    objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID).Update(x => x.QtyOrd = IsLeftClick ? 0 : x.QtyDis);
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

