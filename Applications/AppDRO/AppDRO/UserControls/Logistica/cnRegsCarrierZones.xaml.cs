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
    public partial class cnRegsCarrierZones : Wpf256.cnRegs
    {
        public cnRegsCarrierZones()
        {
            _oEntContext = new EdlDRO.cmRegsCarrierZone();
            EdlDRO.cmRegsCarrierZone def = new EdlDRO.cmRegsCarrierZone();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;
            dtgDetail.ItemsSource = obj.ZoneItems;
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
                EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;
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
            EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;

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
                EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;
                pgbUpdate(5);
                //BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                //RetVal = oBrl.UpdShipments(obj, Wpf256.bcApplication._UserLog);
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
            EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;
            //CarrierID.SetIndex(obj.CarrierID);
            //obj.DCarrierID = CarrierID.oEntity.DCarrierID;
            //obj.DCarrierName = CarrierID.oEntity.DCarrierName;
            //DCarrierID.SetIndex(obj.DCarrierID);
            //CarrierZoneID.UpdList(obj.Package.LogAgentID, true);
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
            //EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;
            //CarrierZoneID.SetIndex(obj.CarrierZoneID);
        }
        #endregion


        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;
            if ((obj.CarrierID != 0 & obj.CarrierZoneID != 0) || obj.CarrierID == 999)
            {
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                //try
                //{
                //    oBrl.GetPenDispatchs(obj.PackagesDetail, obj.CarrierID, obj.CarrierZoneID,
                //        Wpf256.bcApplication._UserLog);
                //    if (obj.PackagesDetail.Count == 0)
                //        Wpf256.CustomControls.TaskDialog.Show("REGISTRO DE PREDESPACHOS", "NO EXISTEN ENVIOS PENDIENTES DE DESPACHOS");
                //    else
                //    {
                //        SCarrierID.IsEnabled = false;
                //        SCarrierZoneID.IsEnabled = false;
                //        btnSearch.IsEnabled = false;
                //        if (UserLevelID == 1)
                //        {
                //            CarrierID.IsEnabled = true;
                //            CarrierZoneID.IsEnabled = true;
                //            DCarrierID.IsEnabled = obj.DCarrierID != 0 ? true : false;
                //        }
                //        dtgPackagesBoxCod.IsEnabled = true;
                //        dtgPackagesBoxCod.SelectedIndex = 0;
                //        PrinterDoc.IsEnabled = true;
                //        Copies.IsEnabled = true;
                //        PrinterLab.IsEnabled = obj.DCarrierID != 0 ? true : false; ;
                //        Boxes.IsEnabled = obj.DCarrierID != 0 ? true : false;
                //        btnPanel.IsEnabled = true;
                //        DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgPackagesBoxCod, 0, 0);
                //        if (FirstCell != null) FirstCell.Focus();
                //    }
                //}
                //catch (Exception exCmd)
                //{
                //    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                //}
            }
        }
        #endregion



        public override void Debug()
        {
            EdlDRO.cmRegsCarrierZone obj = (EdlDRO.cmRegsCarrierZone)_oEntContext;
        }
    }
}

