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
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                try
                {
                    //oBrl.GetPenDispatchs(obj.PackagesDetail, obj.CarrierID, obj.CarrierZoneID,
                    //    Wpf256.bcApplication._UserLog);
                    //if (obj.PackagesDetail.Count == 0)
                    //    Wpf256.CustomControls.TaskDialog.Show("REGISTRO DE PREDESPACHOS", "NO EXISTEN ENVIOS PENDIENTES DE DESPACHOS");
                    //else
                    //{
                    //    SCarrierID.IsEnabled = false;
                    //    SCarrierZoneID.IsEnabled = false;
                    //    btnSearch.IsEnabled = false;
                    //    if (UserLevelID == 1)
                    //    {
                    //        CarrierID.IsEnabled = true;
                    //        CarrierZoneID.IsEnabled = true;
                    //        DCarrierID.IsEnabled = obj.DCarrierID != 0 ? true : false;
                    //    }
                    //    dtgPackagesBoxCod.IsEnabled = true;
                    //    dtgPackagesBoxCod.SelectedIndex = 0;
                    //    PrinterDoc.IsEnabled = true;
                    //    Copies.IsEnabled = true;
                    //    PrinterLab.IsEnabled = obj.DCarrierID != 0 ? true : false; ;
                    //    Boxes.IsEnabled = obj.DCarrierID != 0 ? true : false;
                    //    btnPanel.IsEnabled = true;
                    //    DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgPackagesBoxCod, 0, 0);
                    //    if (FirstCell != null) FirstCell.Focus();
                    //}
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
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

