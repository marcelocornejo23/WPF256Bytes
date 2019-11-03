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
    public partial class cnRepsSttSPayments : Wpf256.cnReps
    {
        public cnRepsSttSPayments()
        {
            EdlERP.Estadisticas.rfDeudores def = new EdlERP.Estadisticas.rfDeudores();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Estadisticas.rfDeudores();
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE RESUMEN", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE MENSUAL", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE DIARIO SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE DIARIO MENSUAL", VerticalOrientation = false });
            ReportSTypes = "COBRANZAS,PENDIENTES,VENCIMIENTOS";
            ReportOrders = "CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            ReportOrdSub = "IMPORTE,ALFABETICAMENTE";
            ReportGroups = "CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Estadisticas.rfDeudores obj = (EdlERP.Estadisticas.rfDeudores)_oEntContext;
                BrlERP.Estadisticas.brRepSPayments oBiz = new BrlERP.Estadisticas.brRepSPayments();
                int decimals = 2;
                switch(obj.Report)
                {
                    case 0:
                        #region RepSttSum
                        List<EdlERP.Estadisticas.rpDeudoresSum> oCol1 = oBiz.RepSttSum(obj.Report, obj.STypes,
                            obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.Select(x => new EdlERP.General.rpSummary
                        {
                            ParentID = "",
                            ParentName = obj.Orders == 2 ? x.SPersonName : obj.Orders == 3 ? x.CustTypeName : obj.Orders == 4 ? x.InvTypeName : obj.Orders == 5 ? x.ProvinceName : "",
                            EntityID = Wpf256.BaseHelper.StrZero(x.CustomerID, 5),
                            EntityName = x.CustomerName,
                            EntityDet = "",
                            Total = x.TOT
                        }).OrderBy(x => x.ParentName).ThenBy(x => x.EntityName).ToList();
                        Reports.Estadisticas.dsRepPeriod.SummaryDataTable dt1 = new Reports.Estadisticas.dsRepPeriod.SummaryDataTable();
                        foreach (EdlERP.General.rpSummary item in SortedList1)
                        {
                            dt1.AddSummaryRow(item.ParentID, item.ParentName, item.EntityID, item.EntityName, item.EntityDet, item.Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.General.rpGenResumen(), dt1, oCF);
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