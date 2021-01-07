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
    public partial class cnRepsDocsFin : Wpf256.cnReps
    {
        public cnRepsDocsFin()
        {
            EdlERP.rfFinDocs def = new EdlERP.rfFinDocs();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfFinDocs();
            ReportTypes.Add(new Edl256.edReportType { Name = "DEPOSITOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS BANCARIAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS A CAJAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "PAGOS VARIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "INGRESOS VARIOS" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfFinDocs obj = (EdlERP.rfFinDocs)_oEntContext;
            BankID.IsEnabled = obj.Report == 0 || obj.Report == 1 ? true : false;
            BankID.Visibility = obj.Report == 0 || obj.Report == 1 ? Visibility.Visible : Visibility.Collapsed;
            CashID.IsEnabled = obj.Report == 2 ? true : false;
            CashID.Visibility = obj.Report == 2 ? Visibility.Visible : Visibility.Collapsed;

        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfFinDocs obj = (EdlERP.rfFinDocs)_oEntContext;
                BrlERP.Finanzas.brRepFinDocs oBiz = new BrlERP.Finanzas.brRepFinDocs();
                List<EdlERP.rpFinDocs> oCol = oBiz.RepData(obj.Report, obj.BankID, obj.CashID, obj.DateIni, obj.DateEnd,
                    Wpf256.bcApplication._UserLog);
                var SortedList = oCol.OrderBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                Reports.Finanzas.dsRepFinanzas.dtDocumentsDataTable dt = new Reports.Finanzas.dsRepFinanzas.dtDocumentsDataTable();
                foreach (EdlERP.rpFinDocs item in SortedList)
                {
                    dt.AdddtDocumentsRow(item.DocDate,
                        item.DocTyp + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                        item.StdID,
                        Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                        item.Description,
                        obj.Report == 1 || obj.Report == 2 ? item.Funds : item.Note,
                        item.Amount);
                }
                switch(obj.Report)
                {
                    case 0:
                        FormRep.BuildReport(new Reports.Finanzas.rpDeposits(), dt, oCF);
                        break;
                    case 1:
                        FormRep.BuildReport(new Reports.Finanzas.rpBankTransfers(), dt, oCF);
                        break;
                    case 2:
                        FormRep.BuildReport(new Reports.Finanzas.rpCashTransfers(), dt, oCF);
                        break;
                    case 3:
                    case 4:
                        FormRep.BuildReport(new Reports.Finanzas.rpPaymentsVar(), dt, oCF);
                        break;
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