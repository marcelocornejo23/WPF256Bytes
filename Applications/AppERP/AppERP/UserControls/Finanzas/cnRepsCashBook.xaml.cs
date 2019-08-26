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
    public partial class cnRepsCashBook : Wpf256.cnReps
    {
        public cnRepsCashBook()
        {
            EdlERP.rfCashBook def = new EdlERP.rfCashBook();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfCashBook();
            ReportTypes.Add(new Edl256.edReportType { Name = "CAJAS SALDOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CAJAS RESUMEN" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfCashBook obj = (EdlERP.rfCashBook)_oEntContext;
            DateIni.IsEnabled = obj.Report == 1 ? false : true;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfCashBook obj = (EdlERP.rfCashBook)_oEntContext;
                BrlERP.brCashBook oBiz = new BrlERP.brCashBook();
                switch (obj.Report)
                {
                    case 0:
                        #region Balance
                        List<EdlERP.rpCashBookBal> oCol0 = oBiz.RepDataBal(obj.CashID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.CashID).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate));
                        Reports.Finanzas.dsRepFinanzas.dtAccountsBalDataTable dt0 = new Reports.Finanzas.dsRepFinanzas.dtAccountsBalDataTable();
                        int EntityID = 0;
                        decimal Saldo = 0;
                        foreach (EdlERP.rpCashBookBal item in SortedList0)
                        {
                            if (item.CashID != EntityID)
                            {
                                EntityID = item.CashID;
                                Saldo = 0;
                            }
                            Saldo = Saldo + item.AmountDeb - item.AmountCre;
                            dt0.AdddtAccountsBalRow(Wpf256.BaseHelper.StrZero(item.CashID, 5),
                                item.CashName,
                                item.DocDate,
                                item.Descrip,
                                "",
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
                        List<EdlERP.rpCashBookSum> oCol1 = oBiz.RepDataSum(obj.CashID,
                            obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.Select(x => new EdlERP.Estadisticas.rpSummary
                        {
                            ParentID = "",
                            ParentName = "",
                            EntityID = Wpf256.BaseHelper.StrZero(x.CashID, 5),
                            EntityName = x.CashName,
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