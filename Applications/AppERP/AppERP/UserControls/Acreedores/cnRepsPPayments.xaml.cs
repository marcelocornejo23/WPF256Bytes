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
    public partial class cnRepsPPayments : Wpf256.cnReps
    {
        public cnRepsPPayments()
        {
            EdlERP.Acreedores.rfPayment def = new EdlERP.Acreedores.rfPayment();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.rfPayment();
            ReportTypes.Add(new Edl256.edReportType { Name = "PAGOS DETALLADO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "PAGOS RESUMEN" });
            ReportTypes.Add(new Edl256.edReportType { Name = "PAGOS MENSUAL" });
            ReportOrders = "FECHA,TIPO DE COMPRA,PROVEEDOR,TIPO DE PROVEEDOR,PROVINCIA";
            ReportGroups = "COMPROBANTE,TIPO DE COMPRA,PROVEEDOR,TIPO DE PROVEEDOR,PROVINCIA";

            InitializeComponent();
        }


        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Acreedores.rfPayment obj = (EdlERP.Acreedores.rfPayment)_oEntContext;
                BrlERP.brCustomers oBiz = new BrlERP.brCustomers();
                //List<EdlERP.cmCustomer> oCol = oBiz.RepData(obj.Report, obj.CustomerGroupID, obj.CustomerLevelID,
                //    Wpf256.bcApplication._CustomerLog);
                //var SortedList = oCol.OrderBy(x => x.CustomerGroupName).ThenBy(x => x.CustomerName);
                //Reports.dsRepUtilidades.dtCustomersDataTable dt = new Reports.dsRepUtilidades.dtCustomersDataTable();
                //foreach (EdlERP.cmCustomer oEnt in SortedList)
                //{
                //    dt.AdddtCustomersRow(Wpf256.BaseHelper.StrZero(oEnt.CustomerID, 3),
                //        oEnt.CustomerName,
                //        Wpf256.BaseHelper.BoolToString((bool)oEnt.Active),
                //        oEnt.Resolution,
                //        oEnt.FormZoom,
                //        oEnt.CustomerGroupName,
                //        oEnt.CustomerLevelName);
                //}
                //oCF.Clear();
                //FormRep.BuildReport(new Reports.Acreedores.rfPayments(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
    }
}