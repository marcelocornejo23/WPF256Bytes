using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnRepsDispatchs : Wpf256.cnReps
    {
        public cnRepsDispatchs()
        {
            EdlDRO.rfDispatch def = new EdlDRO.rfDispatch();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfDispatch();
            ReportTypes.Add(new Edl256.edReportType { Name = "DESPACHOS REGISTRADOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DESPACHOS PENDIENTES" });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.rfDispatch obj = (EdlDRO.rfDispatch)_oEntContext;
                BrlDRO.brRepShipments oBiz = new BrlDRO.brRepShipments();
                switch (obj.Report)
                {
                    case 0:
                        #region Shipments
                        List<EdlDRO.rpPackage> oCol0 = oBiz.RepShipments(obj.ShipID, obj.CarrierID, obj.CarrierZoneID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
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
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "DespachoFecha", MaxLength = 17, Format = "T" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "GuiaFecha", MaxLength = 8, Format = "D" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Bultos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Reingresos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "CompCantidad", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        FormRep.BuildReport(new Reports.Logistica.rpDispatchs(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region PenDispactchs
                        List<EdlDRO.rpPackage> oCol1 = oBiz.RepPenDispatchs(obj.CarrierID, obj.CarrierZoneID, false, 
                            Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.RouteOrd).ThenBy(x => x.ProvCode).
                            ThenBy(x => x.CityName).ThenBy(x => x.LogAgentName);
                        Reports.Logistica.dsRepLogistica.dtPenDispatchsDataTable dt1 = new Reports.Logistica.dsRepLogistica.dtPenDispatchsDataTable();
                        foreach (EdlDRO.rpPackage oEnt in SortedList1)
                        {
                            dt1.AdddtPenDispatchsRow(Wpf256.BaseHelper.StrZero(oEnt.CarrierID, 3) + Wpf256.BaseHelper.StrZero(oEnt.CarrierZoneID, 3),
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
                                oEnt.BoxDes,
                                oEnt.BoxFal);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Bultos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "BultosDespachados", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "BultosFaltantes", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "GuiaFecha", MaxLength = 8, DecimalPrecision = 0, Format = "D" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Reingresos", MaxLength = 3, DecimalPrecision = 0, Format = "Z" });
                        FormRep.BuildReport(new Reports.Logistica.rpPenDispatchs(), dt1, oCF);
                        break;
                        #endregion
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlDRO.rfDispatch obj = (EdlDRO.rfDispatch)_oEntContext;
            ShipID.IsEnabled = obj.Report == 0 ? true : false;
            CarrierID.IsEnabled = obj.ShipID == 0 || obj.Report == 1 ? true : false;
            CarrierZoneID.IsEnabled = obj.ShipID == 0 || obj.Report == 1 ? true : false;
            DateIni.IsEnabled = obj.Report == 0 & obj.ShipID == 0 ? true : false;
            DateEnd.IsEnabled = obj.Report == 0 & obj.ShipID == 0 ? true : false;
        }
        #endregion

        #region ShipID_ValueChanged
        private void ShipID_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.rfDispatch obj = (EdlDRO.rfDispatch)_oEntContext;
            CarrierID.IsEnabled = obj.ShipID == 0 ? true : false;
            CarrierZoneID.IsEnabled = obj.ShipID == 0 ? true : false;
            DateIni.IsEnabled = obj.Report == 0 & obj.ShipID == 0 ? true : false;
            DateEnd.IsEnabled = obj.Report == 0 & obj.ShipID == 0 ? true : false;
        }
        #endregion

        #region CarrierID_RaiseValueChanged
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.rfDispatch obj = (EdlDRO.rfDispatch)_oEntContext;
            CarrierZoneID.UpdList(obj.CarrierID, true);
            CarrierZoneID.IsEnabled = true;
        }
        #endregion
    }
}