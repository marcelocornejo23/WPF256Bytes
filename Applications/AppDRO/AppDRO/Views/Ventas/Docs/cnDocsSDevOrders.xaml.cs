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
    public partial class cnDocsSDevOrders : Wpf256.cnDocs
    {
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
            //dtgNotifications.ItemsSource = objDoc.PGroup;
            dtgNotifications.ItemsSource = objDoc.Notifications;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("PD");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                //dtgPGroup.CanUserAddRows = true;
                EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
                Edl256.InpcHelper.ResetProperties(def);
                def.DocTyp = "PD";
                def.DocDate = DateTime.Now;
                def.Priority = 3;
                _oNewContext = def;
                //dtgPGroup.CanUserAddRows = true;
                //dtgPGroup.CanUserDeleteRows = true;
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
            int SerialID = 100617782;
            //if (objDoc.PGroup.Count > 0)
            //    SerialID = objDoc.PGroup[0].SerialID;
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
                    objDoc.Rugeri.Add(new EdlDRO.Ventas.dgDevOrderDetail() { ProductName = "PROD", Detail = "WW", ProductID=1, BatchID=1, SerialID=1 });
                    objDoc.Rugeri.Add(new EdlDRO.Ventas.dgDevOrderDetail() { ProductName = "PROD3", Detail = "WW2", ProductID = 1, BatchID = 1, SerialID = 2 });
                    objDoc.Rugeri.Add(new EdlDRO.Ventas.dgDevOrderDetail() { ProductName = "PROD2", Detail = "WW3", ProductID = 1, BatchID = 1, SerialID = 3 });
                    objDoc.Notifications.Add(new EdlERP.dgEntityContact());
                    objDoc.Notifications[0].Emails.Add(new EdlERP.dgEmailContact() { Email="toto@pepe.com"});
                    objDoc.Notifications[0].Emails.Add(new EdlERP.dgEmailContact() { Email = "toto3@pepe.com" });
                    objDoc.Notifications[0].Emails.Add(new EdlERP.dgEmailContact() { Email = "toto2@pepe.com" });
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
            objDoc.Series.Clear();
            int ProductID = objDoc.PGroup[dtgPGroup.SelectedIndex].ProductID;
            int BatchID = objDoc.PGroup[dtgPGroup.SelectedIndex].BatchID;
            objDoc.Series.AddRange(objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID));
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
            //foreach (DataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            //{
            //    dtg.ItemsSource = objDoc.Series;
            //}
            //DataGrid dgp = (DataGrid)sender;
            //foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            //{
            //    try
            //    {
            //        dtg.SetCtrls(FormAction, dgp.IsReadOnly);
            //        dtg.ItemsSource = objDoc.PGroup[dtgPGroup.SelectedIndex].Series;
            //    }
            //    catch { }
            //}
        }
        #endregion

        #region dtgPGroup_MouseDoubleClick
        private void dtgPGroup_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
        #endregion

        #region dtgPGroup_MouseRightButtonUp
        private void dtgPGroup_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {

        }
        #endregion

        #region dtgNotications_RowDetailsVisibilityChanged
        private void dtgNotifications_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            //objDoc.Series.Clear();
            //int ProductID = objDoc.PGroup[dtgPGroup.SelectedIndex].ProductID;
            //int BatchID = objDoc.PGroup[dtgPGroup.SelectedIndex].BatchID;
            //objDoc.Series.AddRange(objDoc.Detail.Where(x => x.ProductID == ProductID & x.BatchID == BatchID));
            DataGrid dgp = (DataGrid)sender;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            {
                try
                {
                    dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                    dtg.ItemsSource = objDoc.Rugeri;
                }
                catch { }
            }
        }
        private void dtgNotifications_RowDetailsVisibilityChangedq(object sender, DataGridRowDetailsEventArgs e)
        {
            DataGrid dgp = (DataGrid)sender;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            {
                try
                {
                    dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                    dtg.ItemsSource = objDoc.Notifications[dtgNotifications.SelectedIndex].Emails;
                }
                catch { }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

