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
    public partial class cnRegsReEntries : Wpf256.cnRegs
    {
        public cnRegsReEntries()
        {
            _oEntContext = new EdlDRO.cmReEntries();
            EdlDRO.cmReEntries def = new EdlDRO.cmReEntries();
            Wpf256.InpcHelper.ResetProperties(def);
            def.CreDate = DateTime.Now;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmReEntries obj = (EdlDRO.cmReEntries)_oEntContext;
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
                    ucr.btnEnabled(true, true);
                }
                dtgPackagesBoxCod.IsEnabled = true;
                btnPanel.IsEnabled = true;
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
            EdlDRO.cmReEntries obj = (EdlDRO.cmReEntries)_oEntContext;
            for (int i = 0; i < obj.PackagesDetail.Count; i++)
            {
                if (obj.PackagesDetail[i].BoxDes > 0 & obj.PackagesDetail[i].BoxFal > 0)
                    RetVal = RetVal + obj.PackagesDetail[i].PackCode + " " + obj.PackagesDetail[i].LogAgentName + Environment.NewLine;
            }
            if (RetVal != "")
                RetVal = "LOS SIGUIENTES ENVIOS TIENEN REINGRESOS PARCIALES" + Environment.NewLine + Environment.NewLine + RetVal;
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
                EdlDRO.cmReEntries obj = (EdlDRO.cmReEntries)_oEntContext;
                pgbUpdate(5);
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                RetVal = oBrl.UpdReEntries(obj, Wpf256.bcApplication._UserLog);
                obj.REntID = Wpf256.BaseHelper.ConvertToInt32(RetVal);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region dtgPackagesBoxCod
        private void dtgPackagesBoxCod_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmReEntries obj = (EdlDRO.cmReEntries)_oEntContext;
            if (obj != null)
            {
                string PackCode = obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].PackCode.ToString();
                EdlDRO.dgPackage PackBox = new EdlDRO.dgPackage();
                try
                {
                    BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                    oBrl.GetPackageBox(PackBox, PackCode);
                    dtgPackagesBoxCod.ValidErrorMsg = "";
                    if (PackBox.PackID==0)
                    {
                        dtgPackagesBoxCod.ValidErrorMsg = "NO EXISTE NINGUN ENVIO CON ESTE CODIGO DE BARRAS";
                    }
                    else
                    {
                        obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].LogAgentName = PackBox.LogAgentName;
                        obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].IsLocked = true;
                        if (PackBox.ShipID==0)
                        {
                            dtgPackagesBoxCod.ValidErrorMsg = "ESTE ENVIO NO HA SIDO DESPACHADO";
                        }
                        else
                        {
                            bool IsExist = false;
                            for (int i = 0; i < obj.PackagesDetail.Count; i++)
                            {
                                if (obj.PackagesDetail[i].PackID==PackBox.PackID)
                                {
                                    obj.PackagesDetail[i].BoxDes = obj.PackagesDetail[i].BoxDes + 1;
                                    IsExist = true;
                                    break;
                                }
                            }
                            if (IsExist)
                            {
                                obj.UpdateSum();
                            }
                            else
                            {
                                obj.PackagesDetail.Add(new EdlDRO.dgPackage()
                                {
                                    ShipTypeID = PackBox.ShipTypeID,
                                    PackID = PackBox.PackID,
                                    Boxes = PackBox.Boxes,
                                    BoxDes = PackBox.BoxDes,
                                    ColdType = PackBox.ColdType,
                                    EntityName = PackBox.EntityName,
                                    LogAgentName = PackBox.LogAgentName,
                                    ProvinceID = PackBox.ProvinceID,
                                    CityName = PackBox.CityName,
                                    Priority = PackBox.Priority,
                                    DeliveryPayment = PackBox.DeliveryPayment,
                                    NotDispatch = PackBox.NotDispatch,
                                    LargeVolume = PackBox.LargeVolume,
                                    ReEntry = PackBox.ReEntry
                                });
                            }
                        }
                    }
                    if (dtgPackagesBoxCod.ValidErrorMsg != "")
                    {
                        EdlDRO.dgPackRen PackRen = new EdlDRO.dgPackRen();
                        obj.PackagesReEnt.Add(new EdlDRO.dgPackRen()
                        {
                            PackCode = PackCode,
                            LogAgentName = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode, ""),
                            Note = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode, "")
                        });
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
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
