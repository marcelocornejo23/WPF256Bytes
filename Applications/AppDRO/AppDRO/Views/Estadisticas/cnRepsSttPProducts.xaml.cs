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
    public partial class cnRepsSttPProducts : Wpf256.cnReps
    {
        public cnRepsSttPProducts()
        {
            EdlERP.Deudores.rfInvoice def = new EdlERP.Deudores.rfInvoice();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rfInvoice();
            ReportTypes.Add(new Edl256.edReportType { Name = "RESUMEN", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "MENSUAL", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "DIARIO SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "DIARIO MENSUAL", VerticalOrientation = false });
            SubRepTypes.Add(new Edl256.edReportType { Name = "UNIDADES" });
            SubRepTypes.Add(new Edl256.edReportType { Name = "COMPRAS", UserLevelID = 1 });
            ReportOrders = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR";
            ReportOrdSub = "VALOR,ALFABETICAMENTE";
            ReportGroups = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rfInvoice obj = (EdlERP.Deudores.rfInvoice)_oEntContext;
                BrlERP.Deudores.brRepInvoices oBiz = new BrlERP.Deudores.brRepInvoices();
                int decimals = obj.STypes == 0 ? 0 : 2;

            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}