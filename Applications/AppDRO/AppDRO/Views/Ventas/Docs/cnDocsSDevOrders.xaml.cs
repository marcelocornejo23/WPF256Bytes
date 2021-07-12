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
        private int _rowheightmax = 100;
        private EdlDRO.Ventas.cmDocDevOrder objDoc;
        public cnDocsSDevOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocDevOrder();
            _oBrl = new BrlDRO.Ventas.brDocsDevOrders();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocDevOrder)_oEntContext;
            dtgPGroup.ItemsSource = objDoc.PGroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            btnSearch.IsEnabled = false;
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("PD");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
                Edl256.InpcHelper.ResetProperties(def);
                def.DocTyp = "PD";
                def.DocDate = DateTime.Now;
                def.Priority = 3;
                _oNewContext = def;
                dtgPGroup.CanUserAddRows = true;
                dtgPGroup.Columns[0].IsReadOnly = false;
                btnSearch.IsEnabled = true;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            objDoc.Entity = oCustomer;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                AgentID.UpdList(objDoc.CustomerID, objDoc.AgentID, true, true);
            }
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            CarrierID.UpdList(AgentID.oEntity.AgentID, AgentID.oEntity.CityID, objDoc.CarrierID, false, true, true);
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
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.SetPGroup();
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
            SerialID = 100010445; //100617782;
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

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region dtgPGroup_RowDetailsVisibilityChanged
        private void dtgPGroup_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            if (dtgPGroup.SelectedIndex != -1)
            {
                objDoc.Series.Clear();
                int ProductID = objDoc.PGroup[dtgPGroup.SelectedIndex].ProductID;
                int BatchID = objDoc.PGroup[dtgPGroup.SelectedIndex].BatchID;
                objDoc.Series.AddRange(objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID != 0));
                //foreach (EdlDRO.Ventas.dgDevOrderDetail item in objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID != 0))
                //{
                //    objDoc.Series.Add(new EdlDRO.Ventas.dgDevOrderSerie() { 
                //        ProductID=item.ProductID,
                //        BatchID=item.BatchID,
                //        SerialID=item.SerialID,
                //        ProdDesc=item.ProdDesc,
                //        Batch=item.Batch,
                //        ExpDate=item.ExpDate,
                //        TraceGS1=item.TraceGS1,
                //        QtyDoc=item.QtyDoc,
                //        QtyDev=item.QtyDev,
                //        QtyDis=item.QtyDis,
                //        QtyOrd=item.QtyOrd,
                //        QtyIng=item.QtyIng
                //    });
                //}
                //objDoc.Series.AddRange(objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID != 0));
                DataGrid dgp = (DataGrid)sender;
                foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                {
                    try
                    {
                        dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                        dtg.ItemsSource = objDoc.Series;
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
                //objDoc.Series.Clear();
                //int ProductID = objDoc.PGroup[dtgPGroup.SelectedIndex].ProductID;
                //int BatchID = objDoc.PGroup[dtgPGroup.SelectedIndex].BatchID;
                //objDoc.Series.AddRange(objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID & x.SerialID != 0));
                if (objDoc.Series.Count > 0)
                {
                    int rowheightser = objDoc.Series.Count * _rowheightmin;
                    int rowheightmax = rowheightser < _rowheightmax ? rowheightser : _rowheightmax;
                    DataGrid dgp = (DataGrid)sender;
                    foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
                    {
                        try
                        {
                            dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                            dtg.ItemsSource = objDoc.Series;
                            if (rowheightser <= _rowheightmax)
                            {
                                dtg.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
                                dtg.Columns[7].Width = 50;
                                dtg.Columns[8].Width = 7;
                            }
                            else
                            {
                                dtg.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
                                dtg.Columns[7].Width = 36;
                                dtg.Columns[8].Width = 0;
                            }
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
                if (cell != null)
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
                        if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                        {
                            objDoc.PGroup.Update(x => x.QtyOrd = IsLeftClick ? 0 : x.QtyDis);
                            if (IsLeftClick)
                                objDoc.Detail.Update(x => x.QtyOrd = 0);
                        }
                        else
                        {
                            objDoc.PGroup.Update(x => x.QtyOrd = IsLeftClick ? 0 : x.QtyDis);
                            objDoc.Detail.Update(x => x.QtyOrd = IsLeftClick ? 0 : x.QtyDis);
                        }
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
                                if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                                {
                                    objDoc.PGroup[IndexRow].QtyOrd = IsLeftClick ? 0 : objDoc.PGroup[IndexRow].QtyDis;
                                }
                                else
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

