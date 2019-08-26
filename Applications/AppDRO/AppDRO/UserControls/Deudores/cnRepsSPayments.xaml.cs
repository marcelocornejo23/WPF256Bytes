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

namespace AppDRO
{
    public partial class cnRepsSPayments : Wpf256.cnReps
    {
        public cnRepsSPayments()
        {
            EdlDRO.Deudores.rfPayment def = new EdlDRO.Deudores.rfPayment();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Deudores.rfPayment();
            ReportTypes.Add(new Edl256.edReportType { Name = "COBRANZAS DETALLADO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "COBRANZAS RESUMEN" });
            ReportTypes.Add(new Edl256.edReportType { Name = "COBRANZAS MENSUAL" });
            ReportOrders = "FECHA,CLIENTE,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            ReportGroups = "COMPROBANTE,CLIENTE,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";

            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlDRO.Deudores.rfPayment obj = (EdlDRO.Deudores.rfPayment)_oEntContext;
            bool GroupIsEnabled = obj.Report == 1 ? true : false;
            bool OrderIsEnabled = obj.Report == 1 ? false : true;
            DockPanel dpParent = Wpf256.ControlsHelper.FindParent<DockPanel>(this);
            if (dpParent != null)
            {
                Wpf256.bcChildWindow ucParent = Wpf256.ControlsHelper.FindParent<Wpf256.bcChildWindow>(dpParent);
                if (ucParent != null)
                {
                    DockPanel dkg = (DockPanel)ucParent.FindName("dkpGroups");
                    if (dkg != null)
                    {
                        Wpf256.CustomControls.ccLblComboLis ctr = (Wpf256.CustomControls.ccLblComboLis)dkg.FindName("Groups");
                        if (ctr != null)
                        {
                            Wpf256.CustomControls.bcComboBox val = ctr.Template.FindName("cbo", ctr) as Wpf256.CustomControls.bcComboBox;
                            if (val != null)
                            {
                                val.IsEnabled = GroupIsEnabled;
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.Deudores.rfPayment obj = (EdlDRO.Deudores.rfPayment)_oEntContext;
                BrlDRO.Deudores.brRepPayments oBiz = new BrlDRO.Deudores.brRepPayments();
                int decimals = 2;
                switch (obj.Report)
                {
                    case 0:
                        #region PaymentDet
                        List<EdlDRO.Deudores.rpPaymentDet> oCol0 = oBiz.RepPaymentsDet(obj.CustomerID, obj.SPersonID,
                            obj.CustGroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x=>x.DocNum);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                        }
                        AppERP.Reports.Deudores.dsRepDeudores.dtPaymentsDetDataTable dt0 = new AppERP.Reports.Deudores.dsRepDeudores.dtPaymentsDetDataTable();
                        foreach (EdlDRO.Deudores.rpPaymentDet item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 2:
                                    grupo = item.SPersonName;
                                    break;
                                case 3:
                                    grupo = item.CustTypeName;
                                    break;
                                case 4:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            dt0.AdddtPaymentsDetRow(item.DocDate,
                                item.DocTyp + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 4) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.StdID,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvinceID,
                                item.Amount, grupo);
                        }
                        FormRep.BuildReport(new AppERP.Reports.Deudores.rpSPaymentsDet(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region PaymentSum
                        List<EdlDRO.Deudores.rpPaymentSum> oCol1 = oBiz.RepPaymentsSum(obj.CustomerID, obj.SPersonID,
                            obj.CustGroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.Select(x => new EdlERP.Estadisticas.rpSummary
                        {
                            ParentID = "",
                            ParentName = "",
                            EntityID = Wpf256.BaseHelper.StrZero(x.CustomerID, 5),
                            EntityName = x.CustomerName,
                            EntityDet = "",
                            Total = x.Amount
                        }).OrderBy(x => x.EntityName).ToList();
                        AppERP.Reports.Estadisticas.dsRepPeriod.SummaryDataTable dt1 = new AppERP.Reports.Estadisticas.dsRepPeriod.SummaryDataTable();
                        foreach (EdlERP.Estadisticas.rpSummary item in SortedList1)
                        {
                            dt1.AddSummaryRow(item.ParentID, item.ParentName, item.EntityID, item.EntityName, item.EntityDet, item.Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttSumm(), dt1, oCF);
                        break;
                    #endregion
                    case 2:
                        #region PaymentMen
                        List<EdlDRO.Deudores.rpPaymentMen> oCol2 = oBiz.RepPaymentsMen(obj.CustomerID, obj.SPersonID,
                            obj.CustGroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.CustomerName);
                        switch (obj.Orders)
                        {
                            case 2:
                                SortedList2 = oCol2.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName);
                                break;
                            case 3:
                                SortedList2 = oCol2.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName);
                                break;
                            case 4:
                                SortedList2 = oCol2.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName);
                                break;
                        }
                        AppERP.Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable dt2 = new AppERP.Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable();
                        foreach (EdlDRO.Deudores.rpPaymentMen item in SortedList2)
                        {
                            int ParentID = 0;
                            string ParentName = "";
                            int EntityID = item.CustomerID;
                            string EntityName = item.CustomerName.Trim() + " " + item.ProvinceID + " " + item.CityName.Trim();
                            string EntityDet = "";
                            decimal Total = item.ENE + item.FEB + item.MAR + item.ABR +
                                item.MAY + item.JUN + item.JUL + item.AGO +
                                item.SEP + item.OCT + item.NOV + item.DIC;
                            switch (obj.Orders)
                            {
                                case 2:
                                    ParentID = item.SPersonID;
                                    ParentName = item.SPersonName;
                                    break;
                                case 3:
                                    ParentID = item.CustTypeID;
                                    ParentName = item.CustTypeName;
                                    break;
                                case 4:
                                    ParentName = item.ProvinceName;
                                    break;
                            }
                            dt2.AdddtMonthlyRow(ParentID, ParentName, EntityID, EntityName, EntityDet,
                                item.ENE, item.FEB, item.MAR, item.ABR,
                                item.MAY, item.JUN, item.JUL, item.AGO,
                                item.SEP, item.OCT, item.NOV, item.DIC, Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttMonthly(), dt2, oCF);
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