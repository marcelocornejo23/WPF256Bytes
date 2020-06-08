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

namespace AppDRO
{
    public partial class cnCrudCarriers : Wpf256.cnCRUD
    {
        private bool Tab0Refresh = false;
        private bool Tab1Refresh = false;

        public cnCrudCarriers()
        {
            _UpdateTabDetail = true;
            EdlDRO.cmCrudCarrier def = new EdlDRO.cmCrudCarrier();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudCarrier();
            _oBrl = new BrlDRO.brCrudCarriers();
            InitializeComponent();
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
            dtgCarrierZones.ItemsSource = obj.CarrierZones;
        }

        #region ItemDetails
        public override void ItemDetailClear()
        {
            Tab0Refresh = false;
            Tab1Refresh = false;
        }
        public override void ItemDetailNew()
        {
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
            BrlDRO.brCrudCarriers oBrl = new BrlDRO.brCrudCarriers();
            try
            {
                oBrl.GetCrudCarrierZones(obj.CarrierZones, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
            if (obj.CarrierID != 0)
            {
                BrlDRO.brCrudCarriers oBrl = new BrlDRO.brCrudCarriers();
                try
                {
                    if (FormAction == Wpf256.Forms.Action.Update)
                    {
                        GetDetail(obj, oBrl, "Tab1");
                        GetDetail(obj, oBrl, "Tab2");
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

        private void GetDetail(EdlDRO.cmCrudCarrier obj, BrlDRO.brCrudCarriers oBrl, string TabName)
        {
            switch (TabName)
            {
                case "Tab0":
                    if (!Tab0Refresh)
                    {
                        Tab0Refresh = true;
                    }
                    break;
                case "Tab1":
                    if (!Tab1Refresh)
                    {
                        Tab1Refresh = true;
                        oBrl.GetCrudCarrierZones(obj.CarrierZones, obj.CarrierID, Wpf256.bcApplication._UserLog);
                    }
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
                BrlDRO.brCrudCarriers oBrl = new BrlDRO.brCrudCarriers();
                try
                {
                    EdlDRO.cmCrudCarrier objEnt = (EdlDRO.cmCrudCarrier)_oEntContext;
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
            ItemDetailShow();
        }
        #endregion

        #region dtgCarrierZones_RowDetailsVisibilityChanged
        private void dtgCarrierZones_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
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
            }
            catch { }
        }
        #endregion

        #region dtgCarrierZones_SelectionChanged
        private void dtgCarrierZones_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //dtgSetControls();
        }
        private void dtgSetControls()
        {
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
            foreach (Grid grd in Wpf256.ControlsHelper.FindVisualChildren<Grid>(dtgCarrierZones))
            {
                foreach (Wpf256.CustomControls.ccLblBase ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(grd))
                {
                    TabIsReadOnly = false;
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

        #region dtgCarrierZones_MouseDoubleClick
        private void dtgCarrierZones_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                //int IndexCol = Wpf256.DataGridHelper.GetColumnDisplayIndex(cell);
                //if (IndexCol == 4)
                //{
                //    CheckIsDefault();
                //}
            }
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.cmCrudCarrier obj = (EdlDRO.cmCrudCarrier)_oEntContext;
        }
    }
}

