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
            Edl256.InpcHelper.ResetProperties(def);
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
            dtgDetail.FormAction = Wpf256.Forms.Action.Insert;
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
                CarrierZoneID.IsEnabled = true;
                ProvinceID.IsEnabled = true;
                CityID.IsEnabled = true;
                SearchType.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgDetail.IsEnabled = false;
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
            obj.ZonDeliveryHour = CarrierZoneID.oEntity.DeliveryHour;
            obj.ZonDMon = CarrierZoneID.oEntity.DMon;
            obj.ZonDTue = CarrierZoneID.oEntity.DTue;
            obj.ZonDWed = CarrierZoneID.oEntity.DWed;
            obj.ZonDThu = CarrierZoneID.oEntity.DThu;
            obj.ZonDFri = CarrierZoneID.oEntity.DFri;
            obj.ZonDSat = CarrierZoneID.oEntity.DSat;
            obj.ZonCDay = CarrierZoneID.oEntity.CDay;
            obj.ZonCFri = CarrierZoneID.oEntity.CFri;
            obj.ZonCSat = CarrierZoneID.oEntity.CSat;
            obj.ZonDeliveryPayment = CarrierZoneID.oEntity.DeliveryPayment;
            obj.ZonLargeVolumes = CarrierZoneID.oEntity.LargeVolumes;
            obj.ZonHighValue = CarrierZoneID.oEntity.HighValue;
            obj.ZonFragile = CarrierZoneID.oEntity.Fragile;
            obj.ZonDevOrders = CarrierZoneID.oEntity.DevOrders;
            obj.ZonDocuments = CarrierZoneID.oEntity.Documents;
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
                CarrierID.IsEnabled = false;
                CarrierZoneID.IsEnabled = false;
                ProvinceID.IsEnabled = false;
                CityID.IsEnabled = false;
                SearchType.IsEnabled = false;
                btnSearch.IsEnabled = false;
                dtgDetail.IsEnabled = true;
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
            SetTemplate();
        }
        private void SetTemplate()
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
            int i = dtgDetail.SelectedIndex;
            if (i > -1)
            {
                EdlDRO.dgCoverageDetail item = obj.Detail[i];
                if (item.Active)
                {
                    item.DeliveryHour = obj.ZonDeliveryHour;
                    item.DMon = obj.ZonDMon;
                    item.DTue = obj.ZonDTue;
                    item.DWed = obj.ZonDWed;
                    item.DThu = obj.ZonDThu;
                    item.DFri = obj.ZonDFri;
                    item.DSat = obj.ZonDSat;
                    item.CDay = obj.ZonCDay;
                    item.CFri = obj.ZonCFri;
                    item.CSat = obj.ZonCSat;
                    item.DeliveryPayment = obj.ZonDeliveryPayment;
                    item.LargeVolumes = obj.ZonLargeVolumes;
                    item.HighValue = obj.ZonHighValue;
                    item.Fragile = obj.ZonFragile;
                    item.DevOrders = obj.ZonDevOrders;
                    item.Documents = obj.ZonDocuments;
                }
                obj.CheckIsCustom();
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
                if (IndexCol == 4)
                {
                    if (Enabled)
                    {
                        foreach (EdlDRO.dgCoverageDetail item in obj.Detail)
                        {
                            if (!item.IsCustom)
                            {
                                item.Active = true;
                                item.DeliveryHour = obj.ZonDeliveryHour;
                                item.DMon = obj.ZonDMon;
                                item.DTue = obj.ZonDTue;
                                item.DWed = obj.ZonDWed;
                                item.DThu = obj.ZonDThu;
                                item.DFri = obj.ZonDFri;
                                item.DSat = obj.ZonDSat;
                                item.CDay = obj.ZonCDay;
                                item.CFri = obj.ZonCFri;
                                item.CSat = obj.ZonCSat;
                                item.DeliveryPayment = obj.ZonDeliveryPayment;
                                item.LargeVolumes = obj.ZonLargeVolumes;
                                item.HighValue = obj.ZonHighValue;
                                item.Fragile = obj.ZonFragile;
                                item.DevOrders = obj.ZonDevOrders;
                                item.Documents = obj.ZonDocuments;
                            }
                        }
                    }
                    else
                    {
                        obj.Detail.Update(x => x.Active = false);
                    }
                }
            }
            obj.CheckIsCustom();
        }
        #endregion

        #region TemplateParamValueChanged
        private void TemplateParam_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
            obj.CheckIsCustom();
        }
        #endregion
        public override void Debug()
        {
            EdlDRO.cmCarrierCoverage obj = (EdlDRO.cmCarrierCoverage)_oEntContext;
        }
    }
}

