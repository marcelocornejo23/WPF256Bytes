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
    public partial class cnRegsDispatchs : Wpf256.cnRegs
    {
        public cnRegsDispatchs()
        {
            _oEntContext = new EdlDRO.cmDispatch();
            EdlDRO.cmDispatch def = new EdlDRO.cmDispatch();
            Wpf256.InpcHelper.ResetProperties(def);
            def.CreDate = DateTime.Now;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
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
                EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
                SCarrierID.IsEnabled = true;
                SCarrierZoneID.IsEnabled = false;
                CarrierID.IsEnabled = false;
                CarrierZoneID.IsEnabled = false;
                DCarrierZoneID.IsEnabled = false;
                DPersonID.IsEnabled = false;
                btnSearch.IsEnabled = false;
                dtgPackagesBoxCod.IsEnabled = false;
                PrinterDoc.IsEnabled = false;
                Copies.IsEnabled = false;
                PrinterLab.IsEnabled = false;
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
            string RetVal = "";
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            if (obj.CarrierID == 0 || obj.CarrierZoneID == 0)
                RetVal = "DEBE SELECCIONAR EL TRANSPORTE Y LA ZONA DE REPARTO";
            else
            {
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
                    if ((String.IsNullOrEmpty(RetVal) || RetVal.Substring(0, 1) == "*") && obj.DCarrierZoneID != 0)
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

        #region SCarrierID_RaiseValueChanged
        private void SCarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            if (obj.SCarrierID == 998)  // transporte sin asignar
            {
                CarrierID.SetIndex(0);
                obj.CarrierID = 0;
                obj.CarrierZoneID = 0;
            }
            else
            {
                CarrierID.SetIndex(obj.SCarrierID);
                obj.CarrierName = CarrierID.oEntity.Name;
                obj.DCarrierZoneID = CarrierID.oEntity.DCarrierZoneID;
                obj.DCarrierName = CarrierID.oEntity.DCarrierName;
                DCarrierZoneID.SetIndex(obj.DCarrierZoneID);
                SCarrierZoneID.UpdList(obj.Package.LogAgentID, true);
                SCarrierZoneID.IsEnabled = true;
            }
            if (obj.SCarrierID > 997)
            {
                obj.SCarrierZoneID = 0;
                SCarrierZoneID.IsEnabled = false;
                SCarrierZoneID.cntIsRequiredChanged(false);
            }
            else
            {
                SCarrierZoneID.cntIsRequiredChanged(true);
                SCarrierZoneID.UpdList(obj.CarrierID, true);
                SCarrierZoneID.IsEnabled = true;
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

        #region SCarrierZoneID_RaiseValueChanged
        private void SCarrierZoneID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            CarrierZoneID.SetIndex(obj.CarrierZoneID);
        }
        #endregion

        #region CarrierID_RaiseValueChanged
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            obj.CarrierName = CarrierID.oEntity.Name;
            obj.DCarrierName = CarrierID.oEntity.DCarrierName;
            obj.DCarrierZoneID = CarrierID.oEntity.DCarrierZoneID;
            if (obj.PreDispatch)
            {
                obj.Package.ShipTypeID = 9; // predespacho a comisionistas
                obj.Package.CarrierID = CarrierID.oEntity.DCarrierZoneID;
                obj.Package.CarrierName = CarrierID.oEntity.DCarrierName;
                obj.Package.LogAgentID = CarrierID.oEntity.CarrierID;
                obj.Package.LogAgentName = CarrierID.oEntity.Name;
                obj.Package.EntityName = CarrierID.oEntity.Name;
                obj.Package.Address = CarrierID.oEntity.Address;
                obj.Package.PostalCode = CarrierID.oEntity.PostalCode;
                obj.Package.CityID = CarrierID.oEntity.CityID;
                obj.Package.CityName = CarrierID.oEntity.CityName;
                obj.Package.ProvCode = CarrierID.oEntity.ProvCode;
            }
            CarrierZoneID.UpdList(obj.Package.LogAgentID, true);
            CarrierZoneID.IsEnabled = true;
            obj.OwnCarrier = CarrierID.oEntity.OwnCarrier;
            obj.PreDispatch = CarrierID.oEntity.PreDispatch;
            obj.Copies = obj.OwnCarrier || obj.PreDispatch ? 1 : 2;
            if (obj.CarrierID == 999)
            {
                obj.DirDispatch = true;
                CarrierZoneID.cntIsRequiredChanged(false);
            }
            else
            {
                CarrierZoneID.cntIsRequiredChanged(true);
                CarrierZoneID.UpdList(obj.CarrierID, true);
                CarrierZoneID.IsEnabled = CarrierID.IsEnabled;
                obj.DirDispatch = CarrierID.oEntity.DirDispatch;
            }
            obj.RCarrierName = obj.OwnCarrier ? obj.CarrierName : (obj.PreDispatch || !obj.DirDispatch ? obj.DCarrierName : obj.CarrierName);
            bool DeliveryPerson = obj.OwnCarrier ? true : obj.PreDispatch ? false : obj.DirDispatch ? false : true;
            DPersonID.IsEnabled = DeliveryPerson;
            DPersonID.cntIsRequiredChanged(DeliveryPerson);
            RCarrierName.Visibility = obj.PreDispatch ? Visibility.Collapsed : Visibility.Visible;
            DCarrierZoneID.Visibility = obj.PreDispatch ? Visibility.Visible : Visibility.Collapsed;
            DCarrierZoneID.IsEnabled = obj.PreDispatch;
            DCarrierZoneID.cntIsRequiredChanged(obj.PreDispatch ? true : false);
            PrinterLab.cntIsRequiredChanged(obj.PreDispatch ? true : false);
            Boxes.cntIsRequiredChanged(obj.PreDispatch ? true : false);
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            PrinterDoc.UpdList(PrinterDoc.cboParameter);
            PrinterLab.UpdList(PrinterLab.cboParameter);
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            if ((obj.SCarrierID != 0 & obj.SCarrierZoneID != 0) || obj.SCarrierID == 998 || obj.SCarrierID == 999)
            {
                BrlDRO.brShipments oBrl = new BrlDRO.brShipments();
                try
                {
                    oBrl.GetPenDispatchs(obj.PackagesDetail, obj.SCarrierID, obj.SCarrierZoneID,
                        Wpf256.bcApplication._UserLog);
                    if (obj.PackagesDetail.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("REGISTRO DE PREDESPACHOS", "NO EXISTEN ENVIOS PENDIENTES DE DESPACHOS");
                    else
                    {
                        SCarrierID.IsEnabled = false;
                        SCarrierZoneID.IsEnabled = false;
                        btnSearch.IsEnabled = false;
                        if (UserLevelID == 1 || obj.SCarrierID==998)
                        {
                            CarrierID.IsEnabled = true;
                            CarrierZoneID.IsEnabled = true;
                            DCarrierZoneID.IsEnabled = obj.PreDispatch ? true : false;
                        }
                        dtgPackagesBoxCod.IsEnabled = true;
                        dtgPackagesBoxCod.SelectedIndex = 0;
                        PrinterDoc.IsEnabled = true;
                        Copies.IsEnabled = true;
                        PrinterLab.IsEnabled = obj.PreDispatch ? true : false; ;
                        Boxes.IsEnabled = obj.PreDispatch ? true : false;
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
            else
            {
                Wpf256.CustomControls.TaskDialog.Show("REGISTRO DE PREDESPACHOS", "DEBE SELECCIONAR EL TRANSPORTE Y LA ZONA DEL REPARTO");
            }
        }
        #endregion

        #region dtgPackagesBoxCod
        private void dtgPackagesBoxCod_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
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
                        LogAgentName = dtgPackagesBoxCod.ValidErrorMsg.Replace(PackCode, ""),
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

        #region PrintDoc
        public override void PrintDoc()
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
            try
            {
                if (obj.ShipID != 0 & obj.Copies > 0)
                {
                    BrlDRO.brRepShipments oBiz = new BrlDRO.brRepShipments();
                    List<EdlDRO.rpPackage> oCol0 = oBiz.RepShipments(obj.ShipID, 0, 0,
                        DateTime.Now, DateTime.Now, Wpf256.bcApplication._UserLog);
                    var SortedList0 = oCol0.OrderBy(x => x.UpdDate).ThenBy(x => x.ShipID).
                        ThenBy(x => x.RouteOrd).ThenBy(x => x.ProvCode).
                        ThenBy(x => x.CityName).ThenBy(x => x.LogAgentName);
                    Reports.Logistica.dsRepLogistica.dtShipmentsDataTable dt0 = new Reports.Logistica.dsRepLogistica.dtShipmentsDataTable();
                    foreach (EdlDRO.rpPackage oEnt in SortedList0)
                    {
                        dt0.AdddtShipmentsRow(Wpf256.BaseHelper.StrZero(oEnt.ShipID, 9),
                            oEnt.ShipDate,
                            oEnt.DPersonName,
                            oEnt.CarrierName,
                            oEnt.CarrierZoneName,
                            oEnt.PackCode,
                            oEnt.UpdDate,
                            oEnt.LogAgentName,
                            oEnt.EntityName,
                            oEnt.ProvCode,
                            oEnt.CityName,
                            oEnt.PostalCode,
                            oEnt.Address,
                            oEnt.ShipPriority,
                            oEnt.ColdTypeName,
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.DeliveryPayment),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.LargeVolumes),
                            Wpf256.BaseHelper.BoolToString((bool)oEnt.NotDispatch),
                            oEnt.ReEntry,
                            oEnt.Boxes,
                            oEnt.ServiceTypeName,
                            oEnt.ShipPriority,
                            oEnt.ServiceCode,
                            oEnt.DocsCount,
                            oEnt.Docs);
                    }
                    PrintReport(new Reports.Logistica.rpDispatchs(), dt0, obj.PrinterDoc, obj.Copies);
                }
                if (obj.Package.Boxes > 0)
                {
                    Reports.Logistica.zplPackage pkg = new Reports.Logistica.zplPackage();
                    for (int i = 0; i < obj.Package.Boxes; i++)
                    {
                        string zplcommand = pkg.CreateZplCommand(obj.Package, i + 1);
                        pkg.SendDataByPrinterName(zplcommand, obj.PrinterLab);
                    }
                }
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException("ERROR EN EL PROCESO DE IMPRESION", ex);
            }
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.cmDispatch obj = (EdlDRO.cmDispatch)_oEntContext;
        }
    }
}

