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
    public partial class cnRepsAccountingFiles : Wpf256.cnReps
    {
        public cnRepsAccountingFiles()
        {
            EdlERP.Contabilidad.rpAppFiles def = new EdlERP.Contabilidad.rpAppFiles();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Contabilidad.rpAppFiles();
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS PERCEPCIONES IB ACTIVO", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS PERCEPCIONES IB PASIVO", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS RETENCIONES IB ACTIVO", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS RETENCIONES IB PASIVO", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS RETENCIONES DE GANANCIAS", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS IVA VENTAS DIGITAL", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS IVA COMPRAS DIGITAL", VerticalOrientation = false });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Contabilidad.rpAppFiles obj = (EdlERP.Contabilidad.rpAppFiles)_oEntContext;
                BrlERP.Contabilidad.brAppFiles oBiz = new BrlERP.Contabilidad.brAppFiles();
                switch (obj.Report)
                {
                    case 5:
                    case 6:
                        List<EdlERP.Contabilidad.cmIvaDigital> oCol0 = oBiz.RepIvaDigital(obj.Report, "",
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.Periodo).ThenBy(x => x.RegDate).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                        Reports.Contabilidad.dsRepContabilidad.dtIvaDetDataTable dt0 = new Reports.Contabilidad.dsRepContabilidad.dtIvaDetDataTable();
                        foreach (EdlERP.Contabilidad.cmIvaDigital item in SortedList0)
                        {
                            dt0.AdddtIvaDetRow(item.Periodo, item.RegDate, item.DocDate,
                                item.Doc + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.Cuit, item.TaxName,
                                item.Doc == "NC" ? item.AmountGrav * -1 : item.AmountGrav,
                                item.Doc == "NC" ? item.AmountIva * -1 : item.AmountIva,
                                item.Doc == "NC" ? item.AmountExe * -1 : item.AmountExe,
                                item.Doc == "NC" ? item.AmountOTri * -1 : item.AmountOTri,
                                item.Doc == "NC" ? item.AmountIInt * -1 : item.AmountIInt,
                                item.Doc == "NC" ? item.AmountNGra * -1 : item.AmountNGra,
                                item.Doc == "NC" ? item.AmountPMun * -1 : item.AmountPMun,
                                item.Doc == "NC" ? item.AmountPIBr * -1 : item.AmountPIBr,
                                item.Doc == "NC" ? item.AmountPIva * -1 : item.AmountPIva,
                                item.Doc == "NC" ? item.Amount * -1 : item.Amount);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpIvaLib(), dt0, oCF);
                        break;
                    default:
                        List<EdlERP.Contabilidad.cmPerRetenciones> oCol = oBiz.RepDataPerRet(obj.Report,
                            obj.ProvinceID, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList = oCol.OrderBy(x => x.Aplicativo).ThenBy(x => x.Periodo).ThenBy(x => x.DocDate);
                        Reports.Contabilidad.dsArcContabilidad.dtReporteDataTable dt = new Reports.Contabilidad.dsArcContabilidad.dtReporteDataTable();
                        string Periodo = "";
                        int Index = 0;
                        foreach (EdlERP.Contabilidad.cmPerRetenciones item in SortedList)
                        {
                            if (Periodo != item.Periodo)
                            {
                                Index = 0;
                                Periodo = item.Periodo;
                            }
                            Index++;
                            dt.AdddtReporteRow(Index, item.Aplicativo.ToUpper(), item.Periodo, item.AfipCode, item.DocDate,
                                item.Doc + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 4) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.Cuit, Wpf256.BaseHelper.StrZero(item.CerPto, 4, true) + item.CerNum,
                                item.AsoDoc + item.AsoLet + Wpf256.BaseHelper.StrZero(item.AsoPto, 4, true) + Wpf256.BaseHelper.StrZero(item.AsoNum, 8, true),
                                item.AmountGrav, item.Tasa, item.AmountTax);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpAppArchivos(), dt, oCF);
                        break;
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