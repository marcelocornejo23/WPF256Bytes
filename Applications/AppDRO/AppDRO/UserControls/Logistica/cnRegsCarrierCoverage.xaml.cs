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
    public partial class cnRegsCarrierCoverage : Wpf256.cnRegs
    {
        public cnRegsCarrierCoverage()
        {
            _oEntContext = new EdlDRO.cmCarrierCoverage();
            EdlDRO.cmCarrierCoverage def = new EdlDRO.cmCarrierCoverage();
            Wpf256.InpcHelper.ResetProperties(def);
            def.SearchType = 1;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            //dtgPackagesBoxCod._Action = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
                CarrierID.IsEnabled = true;
                //CarrierZoneID.IsEnabled = false;
                btnSearch.IsEnabled = false;
                //dtgPackagesBoxCod.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;

            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
                pgbUpdate(5);
                BrlDRO.brCarrierCoverage oBrl = new BrlDRO.brCarrierCoverage();
                RetVal = oBrl.UpdData(obj, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region CarrierID_RaiseValueChanged
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
            CarrierZoneID.IsEnabled = true;
            if (obj.CarrierID == 999)
            {
                CarrierZoneID.cntIsRequiredChanged(false);
            }
            else
            {
                CarrierZoneID.cntIsRequiredChanged(true);
                CarrierZoneID.UpdList(obj.CarrierID, true);
                CarrierZoneID.IsEnabled = true;
            }
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            btnSearch.IsEnabled = true;
        }
        #endregion

        #region CarrierZoneID_RaiseValueChanged
        private void CarrierZoneID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
            obj.DeliveryHour = CarrierZoneID.oEntity.DeliveryHour;
            obj.DMon = CarrierZoneID.oEntity.DMon;
            obj.DTue = CarrierZoneID.oEntity.DTue;
            obj.DWed = CarrierZoneID.oEntity.DWed;
            obj.DThu = CarrierZoneID.oEntity.DThu;
            obj.DFri = CarrierZoneID.oEntity.DFri;
            obj.DSat = CarrierZoneID.oEntity.DSat;
            obj.CDay = CarrierZoneID.oEntity.CDay;
            obj.CFri = CarrierZoneID.oEntity.CFri;
            obj.CSat = CarrierZoneID.oEntity.CSat;
            obj.DeliveryPayment = CarrierZoneID.oEntity.DeliveryPayment;
            obj.LargeVolumes = CarrierZoneID.oEntity.LargeVolumes;
            obj.HighValue = CarrierZoneID.oEntity.HighValue;
            obj.Fragile = CarrierZoneID.oEntity.Fragile;
            obj.DevOrders = CarrierZoneID.oEntity.DevOrders;
            obj.Documents = CarrierZoneID.oEntity.Documents;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
            if (obj.CarrierID == 0 || obj.CarrierZoneID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICAR EL TRANSPORTE Y LA ZONA");
            }
            else
            { 
                BrlDRO.brCarrierCoverage oBrl = new BrlDRO.brCarrierCoverage();
                try
                {
                    oBrl.GetData(obj.Detail, obj.CarrierID, obj.CarrierZoneID,
                        obj.ProvinceID, obj.CityID, obj.SearchType,
                        Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region dtgDetail_RowDetailsVisibilityChanged
        private void dtgDetail_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            try
            {
                Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
                int ctrEn = 0;
                foreach (Wpf256.CustomControls.ccLblBase ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(e.DetailsElement))
                {
                    ctrEn++;
                    Wpf256.ControlsHelper.SetCtrEnabled(Wpf256.Forms.Action.Insert, !dgp.IsReadOnly, ctrl, ctrEn);
                }
            }
            catch { }
        }
        #endregion

        #region dtgDetail_Active_Events
        private void dtgDetail_Active_Events(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
            int i = dtgDetail.SelectedIndex;
            if (i > -1)
            {
                EdlDRO.dgCoverageDetail item = obj.Detail[i];
                if (item.Active)
                {
                    item.DeliveryHour = obj.DeliveryHour;
                    item.DMon = obj.DMon;
                    item.DTue = obj.DTue;
                    item.DWed = obj.DWed;
                    item.DThu = obj.DThu;
                    item.DFri = obj.DFri;
                    item.DSat = obj.DSat;
                    item.CDay = obj.CDay;
                    item.CFri = obj.CFri;
                    item.CSat = obj.CSat;
                    item.DeliveryPayment = obj.DeliveryPayment;
                    item.LargeVolumes = obj.LargeVolumes;
                    item.HighValue = obj.HighValue;
                    item.Fragile = obj.Fragile;
                    item.DevOrders = obj.DevOrders;
                    item.Documents = obj.Documents;
                }
            }
        }
        #endregion

        #region dtgDetail_MouseDoubleClick
        private void dtgDetail_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_MouseClick(e, false);
        }

        private void dtgDetail_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_MouseClick(e, true);
        }
        private void dtgDetail_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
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
                int IndexCol = columnHeader.DisplayIndex;
                if(IndexCol==4)
                {
                    if (Enabled)
                    {
                        foreach (EdlDRO.dgCoverageDetail item in obj.Detail)
                        {
                            item.Active = true;
                            item.DeliveryHour = obj.DeliveryHour;
                            item.DMon = obj.DMon;
                            item.DTue = obj.DTue;
                            item.DWed = obj.DWed;
                            item.DThu = obj.DThu;
                            item.DFri = obj.DFri;
                            item.DSat = obj.DSat;
                            item.CDay = obj.CDay;
                            item.CFri = obj.CFri;
                            item.CSat = obj.CSat;
                            item.DeliveryPayment = obj.DeliveryPayment;
                            item.LargeVolumes = obj.LargeVolumes;
                            item.HighValue = obj.HighValue;
                            item.Fragile = obj.Fragile;
                            item.DevOrders = obj.DevOrders;
                            item.Documents = obj.Documents;
                        }
                    }
                    else
                    {
                        obj.Detail.Update(x => x.Active = false);
                    }
                }
            }
        }
        #endregion
        public override void Debug()
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
        }
    }
}

