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
    public partial class cnRepsAccounts : Wpf256.cnReps
    {
        public cnRepsAccounts()
        {
            Edl256.cmReps def = new Edl256.cmReps();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new Edl256.cmReps();
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTABILIDAD PLAN DE CUENTAS" });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                Edl256.cmReps obj = (Edl256.cmReps)_oEntContext;
                BrlERP.brRepAccounts oBiz = new BrlERP.brRepAccounts();
                List<EdlERP.enAccount> oCol = oBiz.RepData(Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => x.AccountID);
                Reports.Contabilidad.dsRepContabilidad.dtAccountsDataTable dt = new Reports.Contabilidad.dsRepContabilidad.dtAccountsDataTable();
                foreach (EdlERP.enAccount oEnt in SortedList)
                {
                    dt.AdddtAccountsRow(oEnt.AccountID, Wpf256.BaseHelper.AccountFormat(oEnt.AccountID, oEnt.Name, oEnt.Entries));
                }
                oCF.Clear();
                FormRep.BuildReport(new Reports.Contabilidad.rpAccounts(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}