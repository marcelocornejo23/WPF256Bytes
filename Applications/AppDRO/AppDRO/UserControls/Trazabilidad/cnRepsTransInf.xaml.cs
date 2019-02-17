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
    public partial class cnRepsTransacInf : Wpf256.cnReps
    {
        public cnRepsTransacInf()
        {
            EdlDRO.Trazabilidad.rfTransacInf def = new EdlDRO.Trazabilidad.rfTransacInf();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Trazabilidad.rfTransacInf();
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSACCIONES INFORMADAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR COMPROBANTE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR SERIE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSMISIONES POR SERIE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR TRANSACCION" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD ESTADISTICO", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSACCIONES PENDIENTES" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.Trazabilidad.rfTransacInf obj = (EdlDRO.Trazabilidad.rfTransacInf)_oEntContext;
                switch (obj.Report)
                {
                    case 0:
                    case 5:
                    case 6:
                        Doc.Visibility = Visibility.Visible;
                        DateIni.Visibility = Visibility.Visible;
                        DateEnd.Visibility = Visibility.Visible;
                        SerialID.Visibility = Visibility.Collapsed;
                        DocPto.Visibility = Visibility.Collapsed;
                        DocNum.Visibility = Visibility.Collapsed;
                        TransNum.Visibility = Visibility.Collapsed;
                        break;
                    case 1:
                        Doc.Visibility = Visibility.Visible;
                        DateIni.Visibility = Visibility.Collapsed;
                        DateEnd.Visibility = Visibility.Collapsed;
                        SerialID.Visibility = Visibility.Collapsed;
                        DocPto.Visibility = Visibility.Visible;
                        DocNum.Visibility = Visibility.Visible;
                        TransNum.Visibility = Visibility.Collapsed;
                        break;
                    case 2:
                    case 3:
                        Doc.Visibility = Visibility.Collapsed;
                        DateIni.Visibility = Visibility.Collapsed;
                        DateEnd.Visibility = Visibility.Collapsed;
                        SerialID.Visibility = Visibility.Visible;
                        DocPto.Visibility = Visibility.Collapsed;
                        DocNum.Visibility = Visibility.Collapsed;
                        TransNum.Visibility = Visibility.Collapsed;
                        break;
                    case 4:
                        Doc.Visibility = Visibility.Visible;
                        DateIni.Visibility = Visibility.Collapsed;
                        DateEnd.Visibility = Visibility.Collapsed;
                        SerialID.Visibility = Visibility.Collapsed;
                        DocPto.Visibility = Visibility.Collapsed;
                        DocNum.Visibility = Visibility.Collapsed;
                        TransNum.Visibility = Visibility.Visible;
                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.Trazabilidad.rfTransacInf obj = (EdlDRO.Trazabilidad.rfTransacInf)_oEntContext;
                obj.Doc = String.IsNullOrEmpty(obj.Doc) ? "" : obj.Doc;
                BrlDRO.Trazabilidad.brRepTransacInf oBiz = new BrlDRO.Trazabilidad.brRepTransacInf();
                switch (obj.Report)
                {
                    case 0:
                        List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol0 = oBiz.RepTransacInfDet(obj.Doc, obj.DateIni, obj.DateEnd,
                            Wpf256.bcApplication._UserLog);
                        RepInfDet(FormRep, oCol0);
                        break;
                    case 1:
                        List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol1 = oBiz.RepTransacInfDoc(obj.Doc, obj.DocPto, obj.DocNum,
                            Wpf256.bcApplication._UserLog);
                        RepInfDet(FormRep, oCol1);
                        break;
                    case 2:
                        List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol2 = oBiz.RepTransacInfSer(obj.SerialID, 
                            Wpf256.bcApplication._UserLog);
                        RepInfDet(FormRep, oCol2);
                        break;
                    case 3:
                        List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol3 = oBiz.RepTransacInfFul(obj.SerialID,
                            Wpf256.bcApplication._UserLog);
                        RepInfDet(FormRep, oCol3);
                        break;
                    case 4:
                        List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol4 = oBiz.RepTransacInfTra(obj.TransNum,
                            Wpf256.bcApplication._UserLog);
                        RepInfDet(FormRep, oCol4);
                        break;
                    case 5:
                        #region Estadistica Mensual
                        List<EdlERP.Estadisticas.rpMonthly> oCol5 = oBiz.RepTransacInfStt(obj.Doc,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList5 = oCol5.OrderBy(x => x.Periodo).ThenBy(x => x.OrdNum);
                        AppERP.Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable dt5 = new AppERP.Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable();
                        int parentid = 0;
                        string parentname = "";
                        int entityid = 0;
                        string entityname = "";
                        string entitydet = "";
                        int decimals = 0;
                        foreach (EdlERP.Estadisticas.rpMonthly item in SortedList5)
                        {
                            decimal Total = item.ENE + item.FEB + item.MAR + item.ABR +
                               item.MAY + item.JUN + item.JUL + item.AGO +
                               item.SEP + item.OCT + item.NOV + item.DIC;
                            parentname = item.Periodo;
                            entityname = item.Concepto;
                            dt5.AdddtMonthlyRow(parentid, parentname, entityid, entityname, entitydet,
                                item.ENE, item.FEB, item.MAR, item.ABR,
                                item.MAY, item.JUN, item.JUL, item.AGO,
                                item.SEP, item.OCT, item.NOV, item.DIC, Total, decimals);
                        }
                        oCF.Clear();
                        FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttMonthly(), dt5, oCF);
                        break;
                    #endregion
                    case 6:
                        #region Pendientes
                        List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol6 = oBiz.RepTransacPenDet(obj.Doc, obj.DateIni, obj.DateEnd,
                            Wpf256.bcApplication._UserLog);
                        var SortedList = oCol6.OrderBy(x => x.DocDate).ThenBy(x => x.TransNum).ThenBy(x => x.DocPto).
                            ThenBy(x => x.DocPto).ThenBy(x => x.ProductName).ThenBy(x => x.GTIN).ThenBy(x => x.numero_serial);
                        Reports.Trazabilidad.dsRepTrazabilidad.dtTransacInfDetDataTable dt = new Reports.Trazabilidad.dsRepTrazabilidad.dtTransacInfDetDataTable();
                        foreach (EdlDRO.Trazabilidad.rpTransacInfDet item in SortedList)
                        {
                            dt.AdddtTransacInfDetRow(item.Doc, item.DocID, Wpf256.BaseHelper.StrZero(item.DocPto, 4),
                                Wpf256.BaseHelper.StrZero(item.DocNum, 8), item.DocDate, item.TransNum,
                                item.CreDate, item.Convenio, item.f_evento, item.h_evento, item.id_evento, item.evento, item.ErrMsg, item.State,
                                Wpf256.BaseHelper.StrZero(item.OperadorID, 5, true), item.Operador, item.GLN, item.CUIT,
                                Wpf256.BaseHelper.StrZero(item.EntidadID, 5, true), item.Entidad, item.n_remito, item.n_factura,
                                item.SerialID, item.GTIN, item.numero_serial, Wpf256.BaseHelper.StrZero(item.ProductID, 5, true),
                                item.ProductName, item.Detail, item.ProductName.TrimEnd() + " " + item.Detail.TrimEnd(),
                                item.lote, item.vencimiento,"");
                        }
                        oCF.Clear();
                        FormRep.BuildReport(new Reports.Trazabilidad.rpTransacPenDet(), dt, oCF);
                        #endregion
                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }

        private void RepInfDet(Wpf256.ucReps FormRep, List<EdlDRO.Trazabilidad.rpTransacInfDet> oCol)
        {
            try
            {
                var SortedList = oCol.OrderBy(x => x.DocDate).ThenBy(x => x.TransNum).ThenBy(x => x.DocPto).
                    ThenBy(x => x.DocPto).ThenBy(x => x.ProductName).ThenBy(x => x.GTIN).ThenBy(x => x.numero_serial);
                Reports.Trazabilidad.dsRepTrazabilidad.dtTransacInfDetDataTable dt = new Reports.Trazabilidad.dsRepTrazabilidad.dtTransacInfDetDataTable();
                foreach (EdlDRO.Trazabilidad.rpTransacInfDet item in SortedList)
                {
                    dt.AdddtTransacInfDetRow(item.Doc, item.DocID, Wpf256.BaseHelper.StrZero(item.DocPto,4), 
                        Wpf256.BaseHelper.StrZero(item.DocNum,8), item.DocDate, item.TransNum,
                        item.CreDate, item.Convenio, item.f_evento, item.h_evento, item.id_evento, item.evento, item.ErrMsg, item.State,
                        Wpf256.BaseHelper.StrZero(item.OperadorID, 5, true), item.Operador, item.GLN, item.CUIT,
                        Wpf256.BaseHelper.StrZero(item.EntidadID, 5, true), item.Entidad, item.n_remito, item.n_factura,
                        item.SerialID, item.GTIN, item.numero_serial, Wpf256.BaseHelper.StrZero(item.ProductID, 5, true),
                        item.ProductName, item.Detail, item.ProductName.TrimEnd() + " " + item.Detail.TrimEnd(), 
                        item.lote, item.vencimiento,"");
                }
                oCF.Clear();
                FormRep.BuildReport(new Reports.Trazabilidad.rpTransacInfDet(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}