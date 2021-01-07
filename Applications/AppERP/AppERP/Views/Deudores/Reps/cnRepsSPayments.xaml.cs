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
    public partial class cnRepsSPayments : Wpf256.cnReps
    {
        public cnRepsSPayments()
        {
            EdlERP.Deudores.rfPayment def = new EdlERP.Deudores.rfPayment();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rfPayment();
            ReportTypes.Add(new Edl256.edReportType { Name = "COBRANZAS REGISTRADAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "VENCIMIENMTOS PENDIENTES" });
            ReportOrders = "FECHA,CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rfPayment obj = (EdlERP.Deudores.rfPayment)_oEntContext;
                switch (obj.Report)
                {
                    case 0:
                        #region PaymentDet
                        BrlERP.Deudores.brRepPayments oBiz0 = new BrlERP.Deudores.brRepPayments();
                        List<EdlERP.Deudores.rpPaymentDet> oCol0 = oBiz0.RepPaymentsDet(obj.CustomerID,
                            obj.InvTypeID, obj.SPersonID,
                            obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.DocDate).ThenBy(x => x.DocNum);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.InvTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 5:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                        }
                        Reports.Deudores.dsRepDeudores.dtPaymentsDetDataTable dt0 = new Reports.Deudores.dsRepDeudores.dtPaymentsDetDataTable();
                        foreach (EdlERP.Deudores.rpPaymentDet item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.CustomerName;
                                    break;
                                case 2:
                                    grupo = item.InvTypeName;
                                    break;
                                case 3:
                                    grupo = item.SPersonName;
                                    break;
                                case 4:
                                    grupo = item.CustTypeName;
                                    break;
                                case 5:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            dt0.AdddtPaymentsDetRow(item.DocDate,
                                item.DocTyp + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.StdID,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvCode,
                                item.Amount, grupo);
                        }
                        FormRep.BuildReport(new Reports.Deudores.rpSPaymentsDet(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region AccountDue
                        BrlERP.Deudores.brRepAccounts oBiz1 = new BrlERP.Deudores.brRepAccounts();
                        List<EdlERP.Deudores.rpAccountPen> oCol1 = oBiz1.RepAccountsPen(0, obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.DueDate).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.InvTypeName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 4:
                                SortedList1 = oCol1.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 5:
                                SortedList1 = oCol1.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                        }
                        Reports.Deudores.dsRepDeudores.dtPaymentsDetDataTable dt1 = new Reports.Deudores.dsRepDeudores.dtPaymentsDetDataTable();
                        foreach (EdlERP.Deudores.rpAccountPen item in SortedList1)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.CustomerName;
                                    break;
                                case 2:
                                    grupo = item.InvTypeName;
                                    break;
                                case 3:
                                    grupo = item.SPersonName;
                                    break;
                                case 4:
                                    grupo = item.CustTypeName;
                                    break;
                                case 5:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            dt1.AdddtPaymentsDetRow(item.DocDate,
                                item.Doc, "",
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvCode,
                                item.AmountDeu, grupo);
                        }
                        FormRep.BuildReport(new Reports.Deudores.rpSPaymentsDet(), dt1, oCF);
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