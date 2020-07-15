using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace AppDRO
{
    public partial class cnCrudCustomers : Wpf256.cnCRUD
    {
        private bool Tab1Refresh = false;
        private bool Tab2Refresh = false;
        private bool Tab3Refresh = false;
        private bool Tab4Refresh = false;
        private bool Tab5Refresh = false;
        public cnCrudCustomers()
        {
            _UpdateTabDetail = true;
            EdlDRO.cmCrudCustomer def = new EdlDRO.cmCrudCustomer();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.OwnChecks = true;
            def.InvProd = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudCustomer();
            _oBrl = new BrlDRO.brCrudCustomers();
            InitializeComponent();
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
            dtgSubAccounts.ItemsSource = obj.SubAccounts;
            dtgFacTypes.ItemsSource = obj.FacTypes;
            dtgPercepcionesIB.ItemsSource = obj.PercepcionesIB;
            dtgAdmDocs.ItemsSource = obj.AdmDocs;
            dtgTaxes.ItemsSource = obj.Taxes;
            dtgLogAgents.ItemsSource = obj.LogAgents;
            dtgBusinessAgents.ItemsSource = obj.BusinessAgents;
            dtgNotifications.ItemsSource = obj.Notifications;
        }

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab1Refresh = false;
            Tab2Refresh = false;
            Tab3Refresh = false;
            Tab4Refresh = false;
            Tab5Refresh = false;
        }
        public override void ItemDetailNew()
        {
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
            BrlDRO.brCrudCustomers oBrl = new BrlDRO.brCrudCustomers();
            try
            {
                oBrl.GetSubAccounts(obj.SubAccounts, 0, Wpf256.bcApplication._UserLog);
                oBrl.GetAdmDocs(obj.AdmDocs, 0, 0, Wpf256.bcApplication._UserLog);
                oBrl.GetPercepcionesIB(obj.PercepcionesIB, 0, Wpf256.bcApplication._UserLog);
                oBrl.GetEmails(obj.Notifications, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
            if (obj.CustomerID != 0)
            {
                BrlDRO.brCrudCustomers oBrl = new BrlDRO.brCrudCustomers();
                try
                {
                    if (FormAction == Wpf256.Forms.Action.Update)
                    {
                        GetDetail(obj, oBrl, "Tab1");
                        GetDetail(obj, oBrl, "Tab2");
                        GetDetail(obj, oBrl, "Tab3");
                        GetDetail(obj, oBrl, "Tab4");
                        GetDetail(obj, oBrl, "Tab5");
                    }
                    else
                    {
                        GetDetail(obj, oBrl, TabName);
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }

        private void GetDetail(EdlDRO.cmCrudCustomer obj, BrlDRO.brCrudCustomers oBrl, string TabName)
        {
            switch (TabName)
            {
                case "Tab1":
                    if (!Tab1Refresh)
                    {
                        Tab1Refresh = true;
                        oBrl.GetSubAccounts(obj.SubAccounts, obj.CustomerID, Wpf256.bcApplication._UserLog);
                        oBrl.GetFacTypes(obj.FacTypes, obj.CustomerID, Wpf256.bcApplication._UserLog);
                    }
                    break;
                case "Tab2":
                    if (!Tab2Refresh)
                    {
                        Tab2Refresh = true;
                        oBrl.GetPercepcionesIB(obj.PercepcionesIB, obj.CustomerID, Wpf256.bcApplication._UserLog);
                        oBrl.GetTaxes(obj.Taxes, obj.CustomerID, Wpf256.bcApplication._UserLog);
                    }
                    break;
                case "Tab3":
                    if (!Tab3Refresh)
                    {
                        Tab3Refresh = true;
                        oBrl.GetEmails(obj.Notifications, obj.CustomerID, Wpf256.bcApplication._UserLog);
                    }
                    break;
                case "Tab4":
                    if (!Tab4Refresh)
                    {
                        Tab4Refresh = true;
                        oBrl.GetBusinessAgents(obj.BusinessAgents, obj.CustomerID, Wpf256.bcApplication._UserLog);
                    }
                    break;
                case "Tab5":
                    if (!Tab5Refresh)
                    {
                        Tab5Refresh = true;
                        oBrl.GetLogAgents(obj.LogAgents, obj.CustomerID, Wpf256.bcApplication._UserLog);
                    }
                    if (!Tab5Refresh || (obj.AdmDocs.Count == 0 & obj.CustTypeID != 0))
                        oBrl.GetAdmDocs(obj.AdmDocs, obj.CustomerID, obj.CustTypeID, Wpf256.bcApplication._UserLog);
                    break;
            }
        }
        #endregion

        #region ItemSave
        public override bool ItemSave(int Index)
        {
            Boolean Flag = false;
            if (ValidSave())
            {
                BrlDRO.brCrudCustomers oBrl = new BrlDRO.brCrudCustomers();
                try
                {
                    if (Index > _oEntCollection.Count - 1)
                    {
                        _AddRetVal = oBrl.AddData(_oEntContext, Wpf256.bcApplication._UserLog);
                        AfterAddItem();
                        Type type = _oEntContext.GetType();
                        Edl256.cmBaseINPC obj = (Edl256.cmBaseINPC)Activator.CreateInstance(type);
                        Wpf256.InpcHelper.CopyObject(_oEntContext, obj);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        _oEntCollection.Add(obj);
                    }
                    else
                    {
                        int Result = oBrl.UpdData(_oEntContext, Wpf256.bcApplication._UserLog);
                        // actualiza la coleccion de items buscados para que mantenga los datos actualizados
                        Wpf256.InpcHelper.CopyObject(_oEntContext, _oEntCollection[Index]);
                        AfterUpdItem();
                    }
                    Flag = true;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException("SE PRODUJO UN ERROR EN EL PROCESO DE GRABACION", exCmd);
                }
            }
            return Flag;
        }
        #endregion

        #region TabFocus
        public override void TabFocus()
        {
            TabIsReadOnly = false;
            if (TabName.Substring(0, 3) == "grd")
            {
                EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
                int Index = dtgFacTypes.SelectedIndex;
                if (Index > -1 & Index < obj.FacTypes.Count)
                {
                    switch (TabName)
                    {
                        case "grdTab0":
                            TabIsReadOnly = obj.FacTypes[Index].FacComRO;
                            break;
                        case "grdTab1":
                            TabIsReadOnly = obj.FacTypes[Index].FacAccRO;
                            break;
                        case "grdTab2":
                            TabIsReadOnly = obj.FacTypes[Index].FacDocRO;
                            break;
                        case "grdTab3":
                            TabIsReadOnly = obj.FacTypes[Index].FacSalRO;
                            break;
                        case "grdTab4":
                            TabIsReadOnly = true;
                            break;
                    }
                }
            }
            else
            {
                ItemDetailShow();
            }
        }
        #endregion

        #region dtgFacTypes_RowDetailsVisibilityChanged
        private void dtgFacTypes_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
                int ctrEn = 0;
                foreach (Wpf256.CustomControls.ccLblBase ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(e.DetailsElement))
                {
                    ctrEn++;
                    Wpf256.ControlsHelper.SetCtrEnabled(FormAction, !dgp.IsReadOnly, ctrl, ctrEn);
                }
                dgp.IsReadOnly = dgp.RowDetailVisible;
            }
            catch { }
        }
        #endregion

        #region dtgFacTypes_SelectionChanged
        private void dtgFacTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            dtgSetControls();
        }
        private void dtgSetControls()
        {
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
            foreach (Wpf256.CustomControls.bcTabItem tab in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.CustomControls.bcTabItem>(dtgFacTypes))
            {
                TabIsReadOnly = false;
                int Index = dtgFacTypes.SelectedIndex;
                if (Index > -1 & Index < obj.FacTypes.Count)
                {
                    switch (tab.Name)
                    {
                        case "grdTab0":
                            TabIsReadOnly = obj.FacTypes[Index].FacComRO;
                            break;
                        case "grdTab1":
                            TabIsReadOnly = obj.FacTypes[Index].FacAccRO;
                            break;
                        case "grdTab2":
                            TabIsReadOnly = obj.FacTypes[Index].FacDocRO;
                            break;
                        case "grdTab3":
                            TabIsReadOnly = obj.FacTypes[Index].FacSalRO;
                            break;
                        case "grdTab4":
                            TabIsReadOnly = true;
                            break;
                    }
                }
                foreach (Wpf256.CustomControls.ccLblBase ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(tab))
                {
                    ctrl.SetLblForeground(ctrl.lblForeground);
                    string tooltip = null;
                    string ctrlname = ctrl.Name.ToLower();
                    if (TabIsReadOnly)
                    {
                        ctrl.IsEnabled = false;
                    }
                    else
                    {
                        if ((_FormAction == Wpf256.Forms.Action.Insert || _FormAction == Wpf256.Forms.Action.Update))
                        {
                            ctrl.IsEnabled = true;
                        }
                        if (ctrl.IsEnabled)
                        {
                            tooltip = "";
                            if ((_FormAction == Wpf256.Forms.Action.Insert || _FormAction == Wpf256.Forms.Action.Update))
                            {
                                if (ctrl.cntIsRequired)
                                {
                                    ctrl.SetLblForeground(Brushes.Red);
                                    tooltip = "Este Campo es Obligatorio";
                                }
                            }
                            if (!String.IsNullOrEmpty(ctrl.cntTipNote))
                            {
                                if (tooltip.Length > 0)
                                    tooltip = tooltip + Environment.NewLine;
                                tooltip = tooltip + ctrl.cntTipNote;
                            }
                        }
                    }
                    ctrl.ToolTip = string.IsNullOrEmpty(tooltip) ? null : tooltip;
                }
            }
        }
        #endregion

        #region dtgFacTypes_MouseDoubleClick
        private void dtgFacTypes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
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
                int IndexCol = Wpf256.DataGridHelper.GetColumnDisplayIndex(cell);
                if (IndexCol == 4)
                {
                    CheckIsDefault();
                }
            }
        }
        #endregion

        #region dtgFacTypes_IsDefaultCheck_Events
        private void dtgFacTypes_IsDefaultCheck_Events(object sender, RoutedEventArgs e)
        {
            CheckIsDefault();
        }
        private void CheckIsDefault()
        {
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
            int i = dtgFacTypes.SelectedIndex;
            if (i > -1 & i < obj.FacTypes.Count)
            {
                if (obj.FacTypes[i].IsDefault)
                {
                    obj.FacTypes[i].Active = true;
                    for (int j = 0; j < obj.FacTypes.Count; j++)
                    {
                        if (j != i & obj.FacTypes[j].IsDefault)
                        {
                            obj.FacTypes[j].IsDefault = false;
                            break;
                        }
                    }
                    Edl256.dgRow objItem = (Edl256.dgRow)dtgFacTypes.Items[i];
                    obj.DropItemList(objItem, i, 0);
                    for (int j = 0; j < obj.FacTypes.Count; j++)
                    {
                        obj.FacTypes[j].OrdNum = j;
                    }
                }
            }
        }
        #endregion

        #region dtgEmails_DataGridRowDelete
        private void dtgEmails_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
            Wpf256.CustomControls.ceDataGrid dtg = (Wpf256.CustomControls.ceDataGrid)sender;
            obj.Notifications[dtgNotifications.SelectedIndex].Emails.RemoveAt(dtg.SelectedIndex);
        }
        #endregion

        #region dtgNotications_RowDetailsVisibilityChanged
        private void dtgNotifications_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            DataGrid dgp = (DataGrid)sender;
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            {
                try
                {
                    dtg.SetCtrls(FormAction, dgp.IsReadOnly);
                    dtg.ItemsSource = obj.Notifications[dtgNotifications.SelectedIndex].Emails;
                }
                catch { }
            }
        }
        #endregion
        public override void Debug()
        {
            EdlDRO.cmCrudCustomer obj = (EdlDRO.cmCrudCustomer)_oEntContext;
        }
    }
}

