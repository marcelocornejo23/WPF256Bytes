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
    public partial class cnRepsSInvoices : Wpf256.cnReps
    {
        public cnRepsSInvoices()
        {
            EdlERP.Deudores.rfInvoice def = new EdlERP.Deudores.rfInvoice();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rfInvoice();
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE VENTA DETALLADO", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE VENTA RESUMEN", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE VENTA MENSUAL", VerticalOrientation = false });
            ReportOrders = "FECHA,CLIENTE,VENDEDOR,TIPO DE CLIENTE,TIPO DE VENTA,PROVINCIA";
            ReportGroups = "CLIENTE,VENDEDOR,TIPO DE CLIENTE,TIPO DE VENTA,PROVINCIA";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.Deudores.rfInvoice obj = (EdlERP.Deudores.rfInvoice)_oEntContext;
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
                EdlERP.Deudores.rfInvoice obj = (EdlERP.Deudores.rfInvoice)_oEntContext;
                BrlERP.Deudores.brRepInvoices oBiz = new BrlERP.Deudores.brRepInvoices();
                int decimals = 2;
                switch (obj.Report)
                {
                    case 0:
                        #region InvoiceDet
                        List<EdlERP.Deudores.rpInvoiceDet> oCol0 = oBiz.RepInvoicesDet(obj.CustomerID,
                            obj.InvTypeID, obj.SPersonID, obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.Doc, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.DocDate).ThenBy(x => x.DocNum);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x=>x.DocNum);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.InvTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 5:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                        }
                        Reports.Deudores.dsRepDeudores.dtInvoicesDetDataTable dt0 = new Reports.Deudores.dsRepDeudores.dtInvoicesDetDataTable();
                        foreach (EdlERP.Deudores.rpInvoiceDet item in SortedList0)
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
                                    grupo = item.InvTypeName;
                                    break;
                                case 5:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            dt0.AdddtInvoicesDetRow(item.DocDate,
                                item.Doc + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.StdID,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvCode,
                                item.Amount, grupo);
                        }
                        FormRep.BuildReport(new Reports.Deudores.rpSInvoicesDet(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region InvoiceSum
                        List<EdlERP.Deudores.rpInvoiceSum> oCol1 = oBiz.RepInvoicesSum(obj.CustomerID,
                            obj.InvTypeID, obj.SPersonID, obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.Doc, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.Select(x => new EdlERP.Estadisticas.rpSummary
                        {
                            ParentID = "",
                            ParentName = obj.Orders == 2 ? x.SPersonName : obj.Orders == 3 ? x.CustTypeName : obj.Orders == 4 ? x.InvTypeName : obj.Orders == 5 ? x.ProvinceName : "",
                            EntityID = Wpf256.BaseHelper.StrZero(x.CustomerID, 5),
                            EntityName = x.CustomerName,
                            EntityDet = "",
                            Total = x.Amount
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
                    case 2:
                        #region InvoiceMen
                        List<EdlERP.Deudores.rpInvoiceMen> oCol2 = oBiz.RepInvoicesMen(obj.CustomerID,
                            obj.InvTypeID, obj.SPersonID, obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.Doc, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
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
                                SortedList2 = oCol2.OrderBy(x => x.InvTypeName).ThenBy(x => x.CustomerName);
                                break;
                            case 5:
                                SortedList2 = oCol2.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName);
                                break;
                        }
                        Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable dt2 = new Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable();
                        foreach (EdlERP.Deudores.rpInvoiceMen item in SortedList2)
                        {
                            int ParentID = 0;
                            string ParentName = "";
                            int EntityID = item.CustomerID;
                            string EntityName = item.CustomerName.Trim() + " " + item.ProvCode + " " + item.CityName.Trim();
                            string EntityDet = "";
                            decimal Total = item.ENE + item.FEB + item.MAR + item.ABR +
                                item.MAY + item.JUN + item.JUL + item.AGO +
                                item.SEP + item.OCT + item.NOV + item.DIC;
                            switch (obj.Orders)
                            {
                                case 2:
                                    ParentName = item.SPersonName;
                                    break;
                                case 3:
                                    ParentName = item.CustTypeName;
                                    break;
                                case 4:
                                    ParentName = item.InvTypeName;
                                    break;
                                case 5:
                                    ParentName = item.ProvinceName;
                                    break;
                            }
                            dt2.AdddtMonthlyRow(ParentID, ParentName, EntityID, EntityName, EntityDet,
                                item.ENE, item.FEB, item.MAR, item.ABR,
                                item.MAY, item.JUN, item.JUL, item.AGO,
                                item.SEP, item.OCT, item.NOV, item.DIC, Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Estadisticas.rpSttMonthly(), dt2, oCF);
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