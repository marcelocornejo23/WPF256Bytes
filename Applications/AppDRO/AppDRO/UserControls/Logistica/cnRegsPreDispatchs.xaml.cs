using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public partial class cnRegsPreDispatchs : Wpf256.cnRegs
    {
        public cnRegsPreDispatchs()
        {
            _oEntContext = new EdlDRO.cmPreDispatch();
            EdlDRO.cmPreDispatch def = new EdlDRO.cmPreDispatch();
            Wpf256.InpcHelper.ResetProperties(def);
            def.CreDate = DateTime.Now;
            def.ServiceTypeID = 1;
            def.ShipTypeID = 9;
            def.Priority = 2;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)_oEntContext;
            dtgPackagesDetail.ItemsSource = obj.PackagesDetail;
            dtgPackagesBoxCod.ItemsSource = obj.PackagesBoxCod;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgPackagesBoxCod._Action = Wpf256.Forms.Action.Insert;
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
                CarrierID.IsEnabled = true;
                CarrierZoneID.IsEnabled = false;
                btnSearch.IsEnabled = false;
                dtgPackagesBoxCod.IsEnabled = false;
                PrintDoc.IsEnabled = false;
                PrintLabel.IsEnabled = false;
                Boxes.IsEnabled = false;
                btnPanel.IsEnabled = false;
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
            bool ColdType1 = false;
            bool ColdType2 = false;
            bool ColdType3 = false;
            bool LargeVolume = false;
            string RetVal = "";
            EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)_oEntContext;
            for (int i = 0; i < obj.PackagesDetail .Count; i++)
            {
                if (obj.PackagesDetail[i].BoxDes > 0 & obj.PackagesDetail[i].BoxFal > 0)
                    RetVal = RetVal+obj.PackagesDetail[i].PackCode + " " + obj.PackagesDetail[i].LogAgentName+Environment.NewLine;
                if (obj.PackagesDetail[i].LargeVolume) LargeVolume = true;
                if (obj.PackagesDetail[i].ColdType == 1) ColdType1 = true;
                if (obj.PackagesDetail[i].ColdType == 2) ColdType2 = true;
                if (obj.PackagesDetail[i].ColdType == 3) ColdType3 = true;
            }
            obj.ColdType = ColdType3 || (ColdType1 & ColdType2) ? 3 : ColdType2 ? 2 : 1;
            obj.LargeVolume = LargeVolume;
            if (RetVal != "")
                RetVal = "LOS SIGUIENTES ENVIOS TIENEN DESPACHOS PARCIALES" + Environment.NewLine + Environment.NewLine + RetVal;
            else
                if (obj.SumPacFal > 0)
                RetVal = "*QUEDAN ENVIOS PENDIENTE DE DESPACHO";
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
                EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)_oEntContext;
                pgbUpdate(5);
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                RetVal = oBrl.UpdPreDispatchs(obj, Wpf256.bcApplication._UserLog);
                obj.PackID = Wpf256.BaseHelper.ConvertToInt32(RetVal);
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
            EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)_oEntContext;
            obj.DCarrierID = CarrierID.oEntity.DCarrierID;
            obj.DCarrierName = CarrierID.oEntity.DCarrierName;
            obj.CarrierID = CarrierID.oEntity.CarrierID;
            obj.LogAgentID = CarrierID.oEntity.CarrierID;
            obj.LogAgentName = CarrierID.oEntity.Name;
            obj.EntityName = obj.LogAgentName;
            obj.Address = CarrierID.oEntity.Address;
            obj.PostalCode = CarrierID.oEntity.PostalCode;
            obj.CityID = CarrierID.oEntity.CityID;
            obj.CityName = CarrierID.oEntity.CityName;
            obj.ProvinceID = CarrierID.oEntity.ProvinceID;
            CarrierZoneID.UpdList(obj.LogAgentID, true);
            CarrierZoneID.IsEnabled = true;
            BrlDRO.brCarriers oBrl = new BrlDRO.brCarriers();
            try
            {
                EdlDRO.enCarrierZone DCarrierZone = new EdlDRO.enCarrierZone();
                oBrl.GetCarrierZone(DCarrierZone, obj.DCarrierID, obj.ProvinceID, obj.CityID, "T", obj.LogAgentID);
                if(DCarrierZone.CarrierZoneID!=0)
                {
                    obj.DCarrierZoneID = DCarrierZone.CarrierZoneID;
                    obj.DCarrierZone = DCarrierZone.Name;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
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
            EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)_oEntContext;
            if (obj.CarrierID != 0 & obj.CarrierZoneID != 0)
            {
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                try
                {
                    oBrl.GetPenDispatchs(obj.PackagesDetail, obj.CarrierID, obj.CarrierZoneID,
                        Wpf256.bcApplication._UserLog);
                    if (obj.PackagesDetail.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("REGISTRO DE PREDESPACHOS", "NO EXISTEN ENVIOS PENDIENTES DE DESPACHOS");
                    else
                    {
                        CarrierID.IsEnabled = false;
                        CarrierZoneID.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        dtgPackagesBoxCod.IsEnabled = true;
                        dtgPackagesBoxCod.SelectedIndex = 0;
                        PrintDoc.IsEnabled = true;
                        PrintLabel.IsEnabled = true;
                        Boxes.IsEnabled = true;
                        btnPanel.IsEnabled = true;
                        DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgPackagesBoxCod, 0, 0);
                        if (FirstCell != null) FirstCell.Focus();
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region dtgPackagesBoxCod
        private void dtgPackagesBoxCod_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmPreDispatch obj = (EdlDRO.cmPreDispatch)_oEntContext;
            if (obj != null)
            {
                string PackCode = obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].PackCode.ToString();
                dtgPackagesBoxCod.ValidErrorMsg = "EL ENVIO " + PackCode.Substring(0, 10) + " NO ESTA SOLICITADO EN ESTE DESPACHO";
                int PackID = Convert.ToInt32(PackCode.Substring(1, 9));
                for (int i = 0; i < obj.PackagesDetail.Count; i++)
                {
                    if (PackID == obj.PackagesDetail[i].PackID)
                    {
                        if (!Wpf256.DataGridHelper.IsUniqueRow(obj.PackagesBoxCod.Cast<Edl256.dgRow>().ToList()))
                        {
                            dtgPackagesBoxCod.ValidErrorMsg = "ESTA ETIQUETA YA FUE LEIDA " + PackCode;
                            break;
                        }     
                        else
                        {
                            if (obj.PackagesDetail[i].Boxes == obj.PackagesDetail[i].BoxDes)
                            {
                                dtgPackagesBoxCod.ValidErrorMsg = "EL ENVIO " + PackCode.Substring(0, 10) + " YA FUE COMPLETADO";
                                break;
                            }
                            else
                            {
                                obj.PackagesDetail[i].BoxDes += 1;
                                obj.UpdateSum();
                            }
                            dtgPackagesBoxCod.ValidErrorMsg = "";
                        }
                        obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].LogAgentName = obj.PackagesDetail[i].LogAgentName;
                        obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].IsLocked = true;
                        break;
                    }
                }
                if (dtgPackagesBoxCod.ValidErrorMsg != "")
                {
                    EdlDRO.dgPackRen PackRen = new EdlDRO.dgPackRen();
                    obj.PackagesReEnt.Add(new EdlDRO.dgPackRen()
                    {
                        PackCode = PackCode,
                        LogAgentName = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode,""),
                        Note = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode, "")
                    });
                }
            }
        }
        #endregion

        #region dtgReEnPackages
        private void btnPanel_Click(object sender, RoutedEventArgs e)
        {
            if (btnPanel.HasUpperCase & dtgPackagesBoxCod.Items.Count > 0)
            {
                DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgPackagesBoxCod, dtgPackagesBoxCod.Items.Count - 1, 0);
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
    }
}

