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
    public partial class cnRepsFDocs : Wpf256.cnReps
    {
        public cnRepsFDocs()
        {
            Edl256.cmReps def = new Edl256.cmReps();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfEntry();
            ReportTypes.Add(new Edl256.edReportType { Name = "DEPOSITOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS BANCARIAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS A CAJAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "PAGOS VARIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "INGRESOS VARIOS" });
            InitializeComponent();
        }


        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                Edl256.cmReps obj = (Edl256.cmReps)_oEntContext;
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
                //FormRep.BuildReport(new Reports.rfEntrys(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
    }
}