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
        EdlDRO.cmReEntries objReg;
        public cnRegsReEntries()
        {
            _oEntContext = new EdlDRO.cmReEntries();
            EdlDRO.cmReEntries def = new EdlDRO.cmReEntries();
            Edl256.InpcHelper.ResetProperties(def);
            def.CreDate = DateTime.Now;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmReEntries)_oEntContext;
            dtgPackagesDetail.ItemsSource = objReg.PackagesDetail;
            dtgPackagesBoxCod.ItemsSource = objReg.PackagesBoxCod;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgPackagesBoxCod.FormAction = Wpf256.Forms.Action.Insert;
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
            for (int i = 0; i < objReg.PackagesDetail.Count; i++)
            {
                if (objReg.PackagesDetail[i].BoxDes > 0 & objReg.PackagesDetail[i].BoxFal > 0)
                    RetVal = RetVal + objReg.PackagesDetail[i].PackCode + " " + objReg.PackagesDetail[i].AgentName + Environment.NewLine;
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
                pgbUpdate(5);
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                RetVal = oBrl.UpdReEntries(objReg, Wpf256.bcApplication._UserLog);
                objReg.REntID = Wpf256.BaseHelper.ConvertToInt32(RetVal);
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
            string PackCode = objReg.PackagesBoxCod[objReg.PackagesBoxCod.Count - 1].PackCode.ToString();
            if (!String.IsNullOrEmpty(PackCode))
            {
                if (PackCode.ToString().Trim().Length != 13)
                {
                    dtgPackagesBoxCod.ValidErrorMsg = "EL CODIGO DE LA ETIQUETA ES INVALIDO";
                }
                else
                {
                    EdlDRO.dgPackage PackBox = new EdlDRO.dgPackage();
                    try
                    {
                        BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                        oBrl.GetPackageBox(PackBox, PackCode);
                        dtgPackagesBoxCod.ValidErrorMsg = "";
                        if (PackBox.PackID == 0)
                        {
                            dtgPackagesBoxCod.ValidErrorMsg = "NO EXISTE NINGUN ENVIO CON ESTE CODIGO DE BARRAS";
                        }
                        else
                        {
                            objReg.PackagesBoxCod[objReg.PackagesBoxCod.Count - 1].AgentName = PackBox.AgentName;
                            objReg.PackagesBoxCod[objReg.PackagesBoxCod.Count - 1].IsLocked = true;
                            if (PackBox.ShipID == 0)
                            {
                                dtgPackagesBoxCod.ValidErrorMsg = "ESTE ENVIO NO HA SIDO DESPACHADO";
                            }
                            else
                            {
                                objReg.PackagesBoxCod[objReg.PackagesBoxCod.Count - 1].ShipID = PackBox.ShipID;
                                bool IsExist = false;
                                for (int i = 0; i < objReg.PackagesDetail.Count; i++)
                                {
                                    if (objReg.PackagesDetail[i].PackID == PackBox.PackID)
                                    {
                                        objReg.PackagesDetail[i].BoxDes = objReg.PackagesDetail[i].BoxDes + 1;
                                        IsExist = true;
                                        break;
                                    }
                                }
                                if (IsExist)
                                {
                                    objReg.UpdateSum();
                                }
                                else
                                {
                                    objReg.PackagesDetail.Add(new EdlDRO.dgPackage()
                                    {
                                        ShipTypeID = PackBox.ShipTypeID,
                                        PackID = PackBox.PackID,
                                        Boxes = PackBox.Boxes,
                                        BoxDes = PackBox.BoxDes,
                                        ColdType = PackBox.ColdType,
                                        EntityName = PackBox.EntityName,
                                        AgentName = PackBox.AgentName,
                                        ProvCode = PackBox.ProvCode,
                                        CityName = PackBox.CityName,
                                        Priority = PackBox.Priority,
                                        DeliveryPayment = PackBox.DeliveryPayment,
                                        ReEntry = PackBox.ReEntry,
                                        ShipID = PackBox.ShipID
                                    });
                                }
                            }
                        }
                        if (dtgPackagesBoxCod.ValidErrorMsg != "")
                        {
                            EdlDRO.dgPackRen PackRen = new EdlDRO.dgPackRen();
                            objReg.PackagesReEnt.Add(new EdlDRO.dgPackRen()
                            {
                                PackCode = PackCode,
                                AgentName = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode, ""),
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

        public override void Debug()
        {
        }
    }
}
