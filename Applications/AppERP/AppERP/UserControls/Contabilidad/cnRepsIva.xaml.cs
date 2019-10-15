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

namespace AppERP
{
    public partial class cnRepsIva : Wpf256.cnReps
    {
        public cnRepsIva()
        {
            Edl256.cmReps def = new Edl256.cmReps();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new Edl256.cmReps();
            ReportTypes.Add(new Edl256.edReportType { Name = "LIBRO DE IVA VENTAS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "LIBRO DE IVA COMPRAS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "RESUMEN IVA VENTAS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "RESUMEN IVA COMPRAS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "LISTADO IVA VENTAS", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "LISTADO IVA COMPRAS", VerticalOrientation = false });
            if (System.Configuration.ConfigurationManager.AppSettings["EmpresaIvaID"] == "1")
            {
                ReportTypes.Add(new Edl256.edReportType { Name = "PRESENTACION IVA SIAP", VerticalOrientation = true });
                ReportTypes.Add(new Edl256.edReportType { Name = "DETALLE IVA VENTAS", VerticalOrientation = false });
                ReportTypes.Add(new Edl256.edReportType { Name = "DETALLE IVA COMPRAS", VerticalOrientation = false });
            }
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                Edl256.cmReps obj = (Edl256.cmReps)_oEntContext;
                BrlERP.brRepIva oBiz = new BrlERP.brRepIva();
                switch (obj.Report)
                {
                    case 0:
                    case 1:
                    case 4:
                    case 5:
                        #region IvaDet
                        List<EdlERP.rpIvaDet> oCol0 = oBiz.RepIvaDet(obj.Report,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.Periodo).ThenBy(x => x.RegDate).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                        Reports.Contabilidad.dsRepContabilidad.dtIvaDetDataTable dt0 = new Reports.Contabilidad.dsRepContabilidad.dtIvaDetDataTable();
                        foreach (EdlERP.rpIvaDet item in SortedList0)
                        {
                            dt0.AdddtIvaDetRow(item.Periodo, item.RegDate, item.DocDate,
                                item.Doc + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.Cuit, item.TaxName,
                                item.AmountGrav, item.AmountIva,
                                item.AmountExe, item.AmountOTri,
                                item.AmountIInt, item.AmountNGra,
                                item.AmountPMun, item.AmountPIBr,
                                item.AmountPIva, item.Amount);
                        }
                        switch (obj.Report)
                        {
                            case 0:
                            case 1:
                                FormRep.BuildReport(new Reports.Contabilidad.rpIvaLib(), dt0, oCF);
                                break;
                            case 4:
                            case 5:
                                FormRep.BuildReport(new Reports.Contabilidad.rpIvaLis(), dt0, oCF);
                                break;
                        }
                        break;
                    #endregion
                    case 2:
                    case 3:
                        #region IvaMen
                        List<EdlERP.Estadisticas.rpMonthly> oCol2 = oBiz.RepIvaMen(obj.Report,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.Periodo).ThenBy(x => x.OrdNum);
                        Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable dt2 = new Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable();
                        int parentid = 0;
                        string parentname = "";
                        int entityid = 0;
                        string entityname = "";
                        string entitydet = "";
                        int decimals = 2;
                        foreach (EdlERP.Estadisticas.rpMonthly item in SortedList2)
                        {
                            decimal Total = item.ENE + item.FEB + item.MAR + item.ABR +
                               item.MAY + item.JUN + item.JUL + item.AGO +
                               item.SEP + item.OCT + item.NOV + item.DIC;
                            parentname = item.Periodo;
                            entityname = item.Concepto;
                            dt2.AdddtMonthlyRow(parentid, parentname, entityid, entityname, entitydet,
                                item.ENE, item.FEB, item.MAR, item.ABR,
                                item.MAY, item.JUN, item.JUL, item.AGO,
                                item.SEP, item.OCT, item.NOV, item.DIC, Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Estadisticas.rpSttMonthly(), dt2, oCF);
                        break;
                    #endregion
                    case 6:
                        #region IvaSia
                        List<EdlERP.rpIvaSia> oCol6 = oBiz.RepIvaSia(obj.Report,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList6 = oCol6.OrderBy(x => x.Periodo);
                        Reports.Contabilidad.dsRepContabilidad.dtIvaSiaDataTable dt6 = new Reports.Contabilidad.dsRepContabilidad.dtIvaSiaDataTable();
                        foreach (EdlERP.rpIvaSia item in SortedList6)
                        {
                            dt6.AdddtIvaSiaRow(item.Periodo, item.Tipo, item.Concepto, item.TasaIva,
                                item.Gravado, item.Iva, item.Facturado, item.Total, item.Saldo);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpIvaSia(), dt6, oCF);
                        break;
                    #endregion
                    case 7:
                    case 8:
                        #region IvaIns
                        List<EdlERP.rpIvaDet> oCol7 = oBiz.RepIvaIns(obj.Report,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList7 = oCol7.OrderBy(x => x.Periodo).ThenBy(x => x.RegDate).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                        Reports.Contabilidad.dsRepContabilidad.dtIvaInsDataTable dt7 = new Reports.Contabilidad.dsRepContabilidad.dtIvaInsDataTable();
                        foreach (EdlERP.rpIvaDet item in SortedList7)
                        {
                            dt7.AdddtIvaInsRow(item.Periodo, item.RegDate, item.DocDate,
                                item.Doc + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.Cuit, item.TaxName,
                                item.IvaTas1Grav, item.IvaTas1Tax,
                                item.IvaTas2Grav, item.IvaTas2Tax,
                                item.IvaTas3Grav, item.IvaTas3Tax,
                                item.IvaTas1Grav + item.IvaTas3Grav + item.IvaTas3Grav,
                                item.IvaTas1Tax + item.IvaTas3Tax + item.IvaTas3Tax,
                                item.AmountExe, item.AmountOTri,
                                item.AmountIInt, item.AmountNGra,
                                item.AmountPMun, item.AmountPIBr,
                                item.AmountPIva, item.Amount);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpIvaIns(), dt7, oCF);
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
    }
}