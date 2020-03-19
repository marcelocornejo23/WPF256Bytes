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
                List<EdlERP.Deudores.enCtrlNumsInv> oCol011 = oBiz.RepData(obj.DateIni, obj.DateEnd, 011, obj.DocPto, Wpf256.bcApplication._UserLog);
                List<EdlERP.Deudores.enCtrlNumsInv> oCol012 = oBiz.RepData(obj.DateIni, obj.DateEnd, 012, obj.DocPto, Wpf256.bcApplication._UserLog);
                List<EdlERP.Deudores.enCtrlNumsInv> oCol013 = oBiz.RepData(obj.DateIni, obj.DateEnd, 013, obj.DocPto, Wpf256.bcApplication._UserLog);
                List<EdlERP.Deudores.enCtrlNumsInv> oCol211 = oBiz.RepData(obj.DateIni, obj.DateEnd, 211, obj.DocPto, Wpf256.bcApplication._UserLog);
                //List<EdlERP.Deudores.enCtrlNumsInv> oCol212 = oBiz.RepData(obj.DateIni, obj.DateEnd, 212, obj.DocPto, Wpf256.bcApplication._UserLog);
                //List<EdlERP.Deudores.enCtrlNumsInv> oCol213 = oBiz.RepData(obj.DateIni, obj.DateEnd, 213, obj.DocPto, Wpf256.bcApplication._UserLog);
                List<EdlERP.Deudores.enCtrlNumsInv> oCol = new List<EdlERP.Deudores.enCtrlNumsInv>();
                oCol.AddRange(oCol011);
                oCol.AddRange(oCol012);
                oCol.AddRange(oCol013);
                oCol.AddRange(oCol211);
                //oCol.AddRange(oCol212);
                //oCol.AddRange(oCol213);
                var SortedList=oCol.OrderBy(x => x.DocDate).ThenBy(x=>x.CbteTipo).ThenBy(x => x.DocNum);
                Reports.Deudores.dsRepDeudores.dtCtrlNumsInvDataTable dt = new Reports.Deudores.dsRepDeudores.dtCtrlNumsInvDataTable();
                foreach (EdlERP.Deudores.enCtrlNumsInv item in SortedList)
                {
                    dt.AdddtCtrlNumsInvRow(item.DocDate, Wpf256.BaseHelper.StrZero(item.CbteTipo, 3) + "-" + item.Doc + "-" +
                        Wpf256.BaseHelper.StrZero(item.DocPto, 5) + "-" + Wpf256.BaseHelper.StrZero(item.DocNum, 8));
                }
                FormRep.BuildReport(new Reports.Deudores.rpCtrlNumsInv(), dt, oCF);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}