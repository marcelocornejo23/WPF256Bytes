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
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.rfInvoice();
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE COMPRA DETALLADO", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE COMPRA RESUMEN", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "FACTURACION DE COMPRA MENSUAL", VerticalOrientation = false });
            ReportOrders = "FECHA,PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR,PROVINCIA";
            ReportGroups = "PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR,PROVINCIA";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.Acreedores.rfInvoice obj = (EdlERP.Acreedores.rfInvoice)_oEntContext;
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
                EdlERP.Acreedores.rfInvoice obj = (EdlERP.Acreedores.rfInvoice)_oEntContext;
                BrlERP.Acreedores.brRepInvoices oBiz = new BrlERP.Acreedores.brRepInvoices();
                int decimals = 2;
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
                    case 1:
                        #region InvoiceSum
                        List<EdlERP.Acreedores.rpInvoiceSum> oCol1 = oBiz.RepInvoicesSum(obj.SupplierID,
                            obj.InvTypeID, obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.Doc, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.Select(x => new EdlERP.Estadisticas.rpSummary
                        {
                            ParentID="",
                            ParentName= obj.Orders == 2 ? x.InvTypeName : obj.Orders == 3 ? x.SuppTypeName : obj.Orders == 4 ? x.ProvinceName : "",
                            EntityID = Wpf256.BaseHelper.StrZero(x.SupplierID, 5),
                            EntityName = x.SupplierName,
                            EntityDet = "",
                            Total = x.Amount
                        }).OrderBy(x=>x.EntityName).ToList();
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
                        List<EdlERP.Acreedores.rpInvoiceMen> oCol2 = oBiz.RepInvoicesMen(obj.SupplierID,
                            obj.InvTypeID, obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.Doc, obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.SupplierName);
                        switch (obj.Orders)
                        {
                            case 2:
                                SortedList2 = oCol2.OrderBy(x => x.InvTypeName).ThenBy(x => x.SupplierName);
                                break;
                            case 3:
                                SortedList2 = oCol2.OrderBy(x => x.SuppTypeName).ThenBy(x => x.SupplierName);
                                break;
                            case 4:
                                SortedList2 = oCol2.OrderBy(x => x.ProvinceName).ThenBy(x => x.SupplierName);
                                break;
                        }
                        Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable dt2 = new Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable();
                        foreach (EdlERP.Acreedores.rpInvoiceMen item in SortedList2)
                        {
                            int ParentID = 0;
                            string ParentName = "";
                            int EntityID = item.SupplierID;
                            string EntityName = item.SupplierName.Trim()+" "+item.ProvCode+" "+item.CityName.Trim();
                            string EntityDet = "";
                            decimal Total = item.ENE + item.FEB + item.MAR + item.ABR +
                                item.MAY + item.JUN + item.JUL + item.AGO +
                                item.SEP + item.OCT + item.NOV + item.DIC;
                            switch (obj.Orders)
                            {
                                case 2:
                                    ParentName = item.InvTypeName;
                                    break;
                                case 3:
                                    ParentName = item.SuppTypeName;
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