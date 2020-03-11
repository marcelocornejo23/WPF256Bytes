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
    public partial class cnRepsCtrlLimCred : Wpf256.cnReps
    {
        public cnRepsCtrlLimCred()
        {
            Edl256.cmReps def = new Edl256.cmReps();
            Wpf256.InpcHelper.ResetProperties(def);
            def.DateIni = DateTime.Now;
            _oDefContext = def;
            _oEntContext = new Edl256.cmReps();
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTROL LIMITE DE CREDITO" });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                Edl256.cmReps obj = (Edl256.cmReps)_oEntContext;
                BrlERP.Deudores.brRepCtrlLimCred oBiz = new BrlERP.Deudores.brRepCtrlLimCred();
                List<EdlERP.Deudores.enCtrlLimCred> oCol = oBiz.RepData(obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                var SortedList=oCol.OrderBy(x => x.CustomerName).ThenBy(x=>x.CustomerID).ThenBy(x=>x.DocDate).ThenBy(x => x.DocNum);
                Reports.Deudores.dsRepDeudores.dtCtrlLimCredDataTable dt = new Reports.Deudores.dsRepDeudores.dtCtrlLimCredDataTable();
                foreach (EdlERP.Deudores.enCtrlLimCred item in SortedList)
                {
                    dt.AdddtCtrlLimCredRow(item.DocDate, Edl256.Helper.StrZero(item.CustomerID,5), item.CustomerName, item.DocFull,
                        item.AmountInv, item.AmountVal, item.AmountPen,
                        item.AmountInv + item.AmountVal + item.AmountPen,
                        item.AmountCre, item.AmountPev, 
                        item.PerTol, item.AmountExc, item.AmountCreVen, item.AmountExcVen);
                }
                FormRep.BuildReport(new Reports.Deudores.rpCtrlLimCred(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}