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
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE VENTA", VerticalOrientation = true });
            ReportOrders = "FECHA,CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rfInvoice obj = (EdlERP.Deudores.rfInvoice)_oEntContext;
                BrlERP.Deudores.brRepInvoices oBiz = new BrlERP.Deudores.brRepInvoices();
                switch (obj.Report)
                {
                    case 0:
                        #region InvoiceDet
                        List<EdlERP.Deudores.rpInvoiceDet> oCol0 = oBiz.RepInvoicesDet(obj.CustomerID,
                            obj.InvTypeID, obj.SPersonID, obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.Doc, obj.StdID, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.DocDate).ThenBy(x => x.DocNum);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x=>x.DocNum);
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
                        Reports.Deudores.dsRepDeudores.dtInvoicesDetDataTable dt0 = new Reports.Deudores.dsRepDeudores.dtInvoicesDetDataTable();
                        foreach (EdlERP.Deudores.rpInvoiceDet item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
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