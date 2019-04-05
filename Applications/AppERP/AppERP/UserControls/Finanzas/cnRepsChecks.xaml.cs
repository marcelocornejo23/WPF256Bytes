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
    public partial class cnRepsChecks : Wpf256.cnReps
    {
        public cnRepsChecks()
        {
            EdlERP.rfCheck def = new EdlERP.rfCheck();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfCheck();
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EN CARTERA" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES DEPOSITADOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECIBIDOS EN COBRANZAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECIBIDOS EN ING.VARIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS EN PAGOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS EN PAGOS VARIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECHAZADOS" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfCashBook obj = (EdlERP.rfCashBook)_oEntContext;
            BankID.IsEnabled = obj.Report == 1 ? true : false;
            CustomerID.IsEnabled = obj.Report == 3 ? true : false;
            SupplierID.IsEnabled = obj.Report == 5 ? true : false;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfCheck obj = (EdlERP.rfCheck)_oEntContext;
                BrlERP.brCustomers oBiz = new BrlERP.brCustomers();
                //List<EdlERP.cmCustomer> oCol = oBiz.RepData(obj.Report, obj.CustomerGroupID, obj.CustomerLevelID,
                //    Wpf256.bcApplication._UserLog);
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
        #endregion
    }
}