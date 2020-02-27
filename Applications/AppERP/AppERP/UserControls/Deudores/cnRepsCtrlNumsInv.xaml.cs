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
    public partial class cnRepsCtrlNumsInv : Wpf256.cnReps
    {
        public cnRepsCtrlNumsInv()
        {
            EdlERP.Deudores.rpCtrlNumsInv def = new EdlERP.Deudores.rpCtrlNumsInv();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
        _oEntContext = new EdlERP.Deudores.rpCtrlNumsInv();
            EdlERP.Deudores.rpCtrlNumsInv obj = (EdlERP.Deudores.rpCtrlNumsInv)_oEntContext;
            obj.DateIni = DateTime.ParseExact("20181101", "yyyyMMdd", null);
            obj.CbteTipo = 11;
            obj.DocPto = 3;
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTROL DE NUMERACION" });
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rpCtrlNumsInv obj = (EdlERP.Deudores.rpCtrlNumsInv)_oEntContext;
                BrlERP.Deudores.brRepCtrlNumsInv oBiz = new BrlERP.Deudores.brRepCtrlNumsInv();
                List<EdlERP.Deudores.enCtrlNumsInv> oCol = oBiz.RepData(obj.DateIni, obj.DateEnd, obj.CbteTipo, obj.DocPto, Wpf256.bcApplication._UserLog);
                var SortedList=oCol.OrderBy(x => x.DocDate).ThenBy(x=>x.CbteTipo).ThenBy(x => x.DocNum);
                Reports.Deudores.dsRepDeudores.dtCtrlNumsInvDataTable dt = new Reports.Deudores.dsRepDeudores.dtCtrlNumsInvDataTable();
                foreach (EdlERP.Deudores.enCtrlNumsInv item in SortedList)
                {
                    dt.AdddtCtrlNumsInvRow(item.DocDate, Wpf256.BaseHelper.StrZero(item.CbteTipo, 3) + "-" + item.Doc + "-" +
                        Wpf256.BaseHelper.StrZero(item.DocPto, 5) + "-" + Wpf256.BaseHelper.StrZero(item.DocNum, 8));
                }
                FormRep.BuildReport(new Reports.Deudores.rpSPaymentsDet(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}