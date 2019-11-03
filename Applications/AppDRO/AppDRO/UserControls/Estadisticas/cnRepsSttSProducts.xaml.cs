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
    public partial class cnRepsSttSProducts : Wpf256.cnReps
    {
        public cnRepsSttSProducts()
        {
            EdlERP.Deudores.rfInvoice def = new EdlERP.Deudores.rfInvoice();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rfInvoice();
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE RESUMEN", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE MENSUAL", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE DIARIO SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "REPORTE DIARIO MENSUAL", VerticalOrientation = false });
            ReportSTypes = "VENTA,RENTABILIDAD,UNIDADES";
            ReportOrders = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            ReportOrdSub = "IMPORTE,ALFABETICAMENTE";
            ReportGroups = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rfInvoice obj = (EdlERP.Deudores.rfInvoice)_oEntContext;
                BrlERP.Deudores.brRepInvoices oBiz = new BrlERP.Deudores.brRepInvoices();
                int decimals = 2;

            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}