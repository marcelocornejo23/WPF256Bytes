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
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Contabilidad.rpAppFiles();
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS PERCEPCIONES IB ACTIVO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS PERCEPCIONES IB PASIVO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS RETENCIONES IB ACTIVO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS RETENCIONES IB PASIVO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS RETENCIONES DE GANANCIAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS IVA VENTAS DIGITAL" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ARCHIVOS IVA COMPRAS DIGITAL" });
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
                        break;
                    case 6:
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