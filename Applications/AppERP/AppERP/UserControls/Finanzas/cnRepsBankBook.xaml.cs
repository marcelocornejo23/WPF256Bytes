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
    public partial class cnRepsBankBook : Wpf256.cnReps
    {
        public cnRepsBankBook()
        {
            EdlERP.rfBankBook def = new EdlERP.rfBankBook();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfBankBook();
            ReportTypes.Add(new Edl256.edReportType { Name = "CUENTAS BANCARIAS SALDOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CUENTAS BANCARIAS RESUMEN" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfBankBook obj = (EdlERP.rfBankBook)_oEntContext;
            DateIni.IsEnabled = obj.Report == 1 ? false : true;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfBankBook obj = (EdlERP.rfBankBook)_oEntContext;
                BrlERP.brBankBook oBiz = new BrlERP.brBankBook();
                switch (obj.Report)
                {
                    case 0:
                        #region Balance
                        List<EdlERP.rpBankBookBal> oCol0 = oBiz.RepDataBal(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.BankID).ThenBy(x => x.BankDate);
                        Reports.Finanzas.dsRepFinanzas.dtAccountsBalDataTable dt0 = new Reports.Finanzas.dsRepFinanzas.dtAccountsBalDataTable();
                        int EntityID = 0;
                        decimal Saldo = 0;
                        foreach (EdlERP.rpBankBookBal item in SortedList0)
                        {
                            if (item.BankID != EntityID)
                            {
                                EntityID = item.BankID;
                                Saldo = 0;
                            }
                            Saldo = Saldo + item.AmountDeb - item.AmountCre;
                            dt0.AdddtAccountsBalRow(Wpf256.BaseHelper.StrZero(item.BankID, 5),
                                item.BankName,
                                item.BankDate,
                                item.Descrip,
                                item.TypeName,
                                item.AmountDeb,
                                item.AmountCre,
                                Saldo);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpFAccountBal(), dt0, oCF);
                        break;
                        #endregion
                    case 1:
                        #region Resumen
                        int decimals = 2;
                        List<EdlERP.rpBankBookSum> oCol1 = oBiz.RepDataSum(obj.BankID,
                            obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.Select(x => new EdlERP.Estadisticas.rpSummary
                        {
                            ParentID = "",
                            ParentName = "",
                            EntityID = Wpf256.BaseHelper.StrZero(x.BankID, 5),
                            EntityName = x.BankName,
                            EntityDet = "",
                            Total = x.AmountSal
                        }).OrderBy(x => x.EntityName).ToList();
                        Reports.Estadisticas.dsRepPeriod.SummaryDataTable dt1 = new Reports.Estadisticas.dsRepPeriod.SummaryDataTable();
                        foreach (EdlERP.Estadisticas.rpSummary item in SortedList1)
                        {
                            dt1.AddSummaryRow(item.ParentID, item.ParentName, item.EntityID, item.EntityName, item.EntityDet, item.Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Estadisticas.rpSttSumm(), dt1, oCF);
                        break;
                        #endregion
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