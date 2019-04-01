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
    public partial class cnRepsSAccounts : Wpf256.cnReps
    {
        public cnRepsSAccounts()
        {
            EdlERP.Deudores.rfAccount def = new EdlERP.Deudores.rfAccount();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rfAccount();
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE FECHA DE VTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE FECHA DE EMISION" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE HISTORICO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES BALANCE GENERAL" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES RESUMEN GENERAL" });
            ReportOrders = "TIPO DE VENTA,CLIENTE,TIPO DE CLIENTE,PROVINCIA";
            ReportGroups = "COMPROBANTE,TIPO DE VENTA,CLIENTE,TIPO DE CLIENTE,PROVINCIA";

            InitializeComponent();
        }


        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.Deudores.rfAccount obj = (EdlERP.Deudores.rfAccount)_oEntContext;
                BrlERP.Deudores.brRepAccounts oBiz = new BrlERP.Deudores.brRepAccounts();
                switch(obj.Report)
                {
                    case 1:
                        #region AccountPen
                        List<EdlERP.Deudores.rpAccountPen> oCol0 = oBiz.RepAccountsPen(obj.CustomerID,
                            obj.CustGroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.DocDate).ThenBy(x => x.DocNum);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.CustomerName).ThenBy(x => x.DocDate).ThenBy(x => x.DocNum);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => x.DocDate).ThenBy(x => x.DocNum);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => x.DocDate).ThenBy(x => x.DocNum);
                                break;
                        }
                        Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable dt0 = new Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable();
                        foreach (EdlERP.Deudores.rpAccountPen item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 2:
                                    grupo = item.ProvinceName;
                                    break;
                                case 3:
                                    grupo = item.CustTypeName;
                                    break;
                            }
                            dt0.AdddtAccountsPenRow(item.DocDate,
                                item.Doc + item.DocLet + Wpf256.BaseHelper.StrZero(item.DocPto, 4) + Wpf256.BaseHelper.StrZero(item.DocNum, 8),
                                item.Note,
                                item.ExpDate,
                                item.ExpDays,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvinceID,
                                item.SubAccount,
                                item.AmountDoc, 
                                item.AmountPay,
                                item.AmountDeu,0,
                                grupo);
                        }
                        oCF.Clear();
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
    }
}