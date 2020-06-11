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
            _oEntContext = new EdlDRO.cmDispatch();
            EdlDRO.cmDispatch def = new EdlDRO.cmDispatch();
            Wpf256.InpcHelper.ResetProperties(def);
            def.CreDate = DateTime.Now;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            dtgDetail.ItemsSource = obj.PackagesDetail;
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
                EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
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
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            if (obj.Copies != 0 & String.IsNullOrEmpty(obj.PrinterDoc))
                RetVal = "DEBE SELECCIONAR LA IMPRESORA PARA IMPRIMIR LA PLANILLA";
            else
            {
                for (int i = 0; i < obj.PackagesDetail.Count; i++)
                {
                    if (obj.PackagesDetail[i].BoxDes > 0 & obj.PackagesDetail[i].BoxFal > 0)
                        RetVal = RetVal + obj.PackagesDetail[i].PackCode + " " + obj.PackagesDetail[i].LogAgentName + Environment.NewLine;
                }
                if (RetVal != "")
                    RetVal = "LOS SIGUIENTES ENVIOS TIENEN DESPACHOS PARCIALES" + Environment.NewLine + Environment.NewLine + RetVal;
                else
                {
                    if (obj.SumPacFal > 0 & obj.CarrierID != 999)
                        RetVal = "*QUEDAN ENVIOS PENDIENTE DE DESPACHO";
                }
                if ((String.IsNullOrEmpty(RetVal) || RetVal.Substring(0, 1) == "*") && obj.DCarrierID != 0)
                {
                    if (obj.Boxes == 0)
                    {
                        RetVal = "DEBE ESPECIFICAR LA CANTIDAD DE BULTOS DEL CONSOLIDADO";
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(obj.PrinterLab))
                            RetVal = "DEBE SELECCIONAR LA IMPRESORA PARA IMPRIMIR LAS ETIQUETAS DE DESPACHO";
                        else
                        {
                            try
                            {
                                obj.Package.ShipTypeID = 9;
                                obj.Package.Boxes = obj.Boxes;
                                bool ColdType1 = false;
                                bool ColdType2 = false;
                                bool ColdType3 = false;
                                bool LargeVolumes = false;
                                int Priority = 9;
                                for (int i = 0; i < obj.PackagesDetail.Count; i++)
                                {
                                    if (obj.PackagesDetail[i].BoxDes > 0 & obj.PackagesDetail[i].BoxFal > 0)
                                        RetVal = RetVal + obj.PackagesDetail[i].PackCode + " " + obj.PackagesDetail[i].LogAgentName + Environment.NewLine;
                                    if (obj.PackagesDetail[i].LargeVolumes) ColdType1 = true;
                                    if (obj.PackagesDetail[i].ColdType == 2) ColdType2 = true;
                                    if (obj.PackagesDetail[i].ColdType == 3) ColdType3 = true;
                                    if (obj.PackagesDetail[i].Priority > Priority) Priority = obj.PackagesDetail[i].Priority;
                                }
                                obj.Package.ColdType = ColdType3 || (ColdType1 & ColdType2) ? 3 : ColdType2 ? 2 : 1;
                                obj.Package.LargeVolumes = LargeVolumes;
                                obj.Package.Priority = Priority;
                                obj.Package.Urgent = Priority == 1 ? true : false;
                                BrlDRO.brPackages oBrl = new BrlDRO.brPackages();
                                EdlDRO.enCarrierZone oZon = oBrl.GetCarrierZone(obj.Package.CarrierID, obj.Package.ProvCode, obj.Package.CityID, obj.Package.LogType, obj.Package.LogAgentID);
                                obj.Package.CarrierZoneID = oZon.CarrierZoneID;
                                obj.Package.CarrierZoneName = oZon.Name;
                                EdlDRO.cmServiceType oCod = oBrl.GetServiceCode(obj.Package.CarrierID, obj.Package.ShipTypeID,
                                    obj.Package.ColdType, obj.Package.Urgent, Wpf256.bcApplication._UserLog);
                                obj.Package.ServiceTypeID = oCod.ServiceTypeID;
                                obj.Package.ServiceTypeName = oCod.Name;
                                obj.Package.ServiceCode = oCod.ServiceCode;
                            }
                            catch (Exception exCmd)
                            {
                                throw (exCmd);
                            }
                        }
                    }
                }
            }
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
                EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
                pgbUpdate(5);
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                RetVal = oBrl.UpdShipments(obj, Wpf256.bcApplication._UserLog);
                obj.ShipID = Wpf256.BaseHelper.ConvertToInt32(RetVal.Substring(0, 10));
                obj.Package.PackID = Wpf256.BaseHelper.ConvertToInt32(RetVal.Substring(10, 10));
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
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            //CarrierID.SetIndex(obj.CarrierID);
            //obj.DCarrierID = CarrierID.oEntity.DCarrierID;
            //obj.DCarrierName = CarrierID.oEntity.DCarrierName;
            //DCarrierID.SetIndex(obj.DCarrierID);
            CarrierZoneID.UpdList(obj.Package.LogAgentID, true);
            CarrierZoneID.IsEnabled = true;
            if (obj.SCarrierID == 999)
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
            //EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            //CarrierZoneID.SetIndex(obj.CarrierZoneID);
        }
        #endregion


        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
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

        #region dtgPackagesBoxCod
        private void dtgPackagesBoxCod_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            //if (obj != null)
            //{
            //    string PackCode = obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].PackCode.ToString();
            //    dtgPackagesBoxCod.ValidErrorMsg = "EL ENVIO " + PackCode.Substring(0, 10) + " NO ESTA SOLICITADO EN ESTE DESPACHO";
            //    int PackID = Convert.ToInt32(PackCode.Substring(1, 9));
            //    for (int i = 0; i < obj.PackagesDetail.Count; i++)
            //    {
            //        if (PackID == obj.PackagesDetail[i].PackID)
            //        {
            //            if (!Wpf256.DataGridHelper.IsUniqueRow(obj.PackagesBoxCod.Cast<Edl256.dgRow>().ToList()))
            //            {
            //                dtgPackagesBoxCod.ValidErrorMsg = "ESTA ETIQUETA YA FUE LEIDA " + PackCode;
            //                break;
            //            }
            //            else
            //            {
            //                if (obj.PackagesDetail[i].Boxes == obj.PackagesDetail[i].BoxDes)
            //                {
            //                    dtgPackagesBoxCod.ValidErrorMsg = "EL ENVIO " + PackCode.Substring(0, 10) + " YA FUE COMPLETADO";
            //                    break;
            //                }
            //                else
            //                {
            //                    obj.PackagesDetail[i].BoxDes += 1;
            //                    obj.UpdateSum();
            //                }
            //                dtgPackagesBoxCod.ValidErrorMsg = "";
            //            }
            //            obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].LogAgentName = obj.PackagesDetail[i].LogAgentName;
            //            obj.PackagesBoxCod[obj.PackagesBoxCod.Count - 1].IsLocked = true;
            //            break;
            //        }
            //    }
            //    if (dtgPackagesBoxCod.ValidErrorMsg != "")
            //    {
            //        EdlDRO.dgPackRen PackRen = new EdlDRO.dgPackRen();
            //        obj.PackagesReEnt.Add(new EdlDRO.dgPackRen()
            //        {
            //            PackCode = PackCode,
            //            LogAgentName = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode, ""),
            //            Note = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode, "")
            //        });
            //    }
            //}
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
        }
    }
}

