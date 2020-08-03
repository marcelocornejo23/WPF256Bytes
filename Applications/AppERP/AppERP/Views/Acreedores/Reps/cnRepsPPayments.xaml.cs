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
    public partial class cnRepsPPayments : Wpf256.cnReps
    {
        public cnRepsPPayments()
        {
            EdlERP.Acreedores.rfPayment def = new EdlERP.Acreedores.rfPayment();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.rfPayment();
            ReportTypes.Add(new Edl256.edReportType { Name = "PAGOS REGISTRADOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "VENCIMIENMTOS PENDIENTES" });
            ReportOrders = "FECHA,PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Acreedores.rfPayment obj = (EdlERP.Acreedores.rfPayment)_oEntContext;
                switch (obj.Report)
                {
                    case 0:
                        #region PaymentDet
                        BrlERP.Acreedores.brRepPayments oBiz0 = new BrlERP.Acreedores.brRepPayments();
                        List<EdlERP.Acreedores.rpPaymentDet> oCol0 = oBiz0.RepPaymentsDet(obj.SupplierID, obj.InvTypeID,
                            obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.InvTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.SuppTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.DocNum);
                                break;
                        }
                        Reports.Acreedores.dsRepAcreedores.dtPaymentsDetDataTable dt0 = new Reports.Acreedores.dsRepAcreedores.dtPaymentsDetDataTable();
                        foreach (EdlERP.Acreedores.rpPaymentDet item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.SupplierName;
                                    break;
                                case 2:
                                    grupo = item.InvTypeName;
                                    break;
                                case 3:
                                    grupo = item.SuppTypeName;
                                    break;
                                case 4:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            dt0.AdddtPaymentsDetRow(item.DocDate,
                                item.DocTyp + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.StdID,
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5),
                                item.SupplierName,
                                item.CityName,
                                item.ProvCode,
                                item.Amount, grupo);
                        }
                        FormRep.BuildReport(new Reports.Acreedores.rpPPaymentsDet(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region AccountExp
                        BrlERP.Acreedores.brRepAccounts oBiz1 = new BrlERP.Acreedores.brRepAccounts();
                        List<EdlERP.Acreedores.rpAccountPen> oCol1 = oBiz1.RepAccountsPen(0, obj.SupplierID, obj.InvTypeID,
                            obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.DueDate).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.SupplierName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.InvTypeName).ThenBy(x => x.SupplierName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.SuppTypeName).ThenBy(x => x.SupplierName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 4:
                                SortedList1 = oCol1.OrderBy(x => x.ProvinceName).ThenBy(x => x.SupplierName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                        }
                        Reports.Acreedores.dsRepAcreedores.dtPaymentsDetDataTable dt1 = new Reports.Acreedores.dsRepAcreedores.dtPaymentsDetDataTable();
                        foreach (EdlERP.Acreedores.rpAccountPen item in SortedList1)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.SupplierName;
                                    break;
                                case 2:
                                    grupo = item.InvTypeName;
                                    break;
                                case 3:
                                    grupo = item.SuppTypeName;
                                    break;
                                case 4:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            dt1.AdddtPaymentsDetRow(item.DueDate,
                                item.Doc,
                                "",
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5),
                                item.SupplierName,
                                item.CityName,
                                item.ProvCode,
                                item.AmountDeu, grupo);
                        }
                        FormRep.BuildReport(new Reports.Acreedores.rpPPaymentsDet(), dt1, oCF);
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