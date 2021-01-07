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
    public partial class cnRepsPInvoices : Wpf256.cnReps
    {
        public cnRepsPInvoices()
        {
            EdlERP.Acreedores.rfInvoice def = new EdlERP.Acreedores.rfInvoice();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.rfInvoice();
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE COMPRA", VerticalOrientation = true });
            ReportOrders = "FECHA,PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Acreedores.rfInvoice obj = (EdlERP.Acreedores.rfInvoice)_oEntContext;
                BrlERP.Acreedores.brRepInvoices oBiz = new BrlERP.Acreedores.brRepInvoices();
                switch (obj.Report)
                {
                    case 0:
                        #region InvoiceDet
                        List<EdlERP.Acreedores.rpInvoiceDet> oCol0 = oBiz.RepInvoicesDet(obj.SupplierID,
                            obj.InvTypeID, obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.Doc, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.DocDate);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate));
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.InvTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate));
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.SuppTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate));
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate));
                                break;
                        }
                        Reports.Acreedores.dsRepAcreedores.dtInvoicesDetDataTable dt0 = new Reports.Acreedores.dsRepAcreedores.dtInvoicesDetDataTable();
                        foreach (EdlERP.Acreedores.rpInvoiceDet item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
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
                            dt0.AdddtInvoicesDetRow(item.DocDate,
                                item.Doc + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 5) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.StdID,
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5),
                                item.SupplierName,
                                item.CityName,
                                item.ProvCode,
                                item.Amount, grupo);
                        }
                        FormRep.BuildReport(new Reports.Acreedores.rpPInvoicesDet(), dt0, oCF);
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