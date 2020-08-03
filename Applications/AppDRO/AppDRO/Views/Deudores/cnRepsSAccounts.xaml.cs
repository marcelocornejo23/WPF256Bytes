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
    public partial class cnRepsSAccounts : Wpf256.cnReps
    {
        public cnRepsSAccounts()
        {
            EdlERP.Deudores.rfAccount def = new EdlERP.Deudores.rfAccount();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Deudores.rfAccount();
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE FECHA DE EMISION" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE FECHA DE VTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES RESUMEN CUENTA CORRIENTE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES RESUMEN GENERAL" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES PENDIENTE HISTORICO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "DEUDORES RESUMEN GENERAL HISTORICO" });
            ReportOrders = "CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            ReportGroups = "CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.Deudores.rfAccount obj = (EdlERP.Deudores.rfAccount)_oEntContext;
            obj.DateIni = DateTime.ParseExact("20010101", "yyyyMMdd", null);
            obj.DateEnd = DateTime.Now;
            bool GroupIsEnabled = obj.Report == 3 || obj.Report == 5 ? true : false;
            bool OrderIsEnabled = obj.Report == 3 || obj.Report == 5 ? false : true;
            DateIni.IsEnabled = obj.Report == 3 || obj.Report == 5 ? false : true;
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
                EdlERP.Deudores.rfAccount obj = (EdlERP.Deudores.rfAccount)_oEntContext;
                BrlERP.Deudores.brRepAccounts oBiz = new BrlERP.Deudores.brRepAccounts();
                int EntityID = 0;
                decimal AmountSum = 0;
                switch (obj.Report)
                {
                    case 0:
                    case 4:
                        #region AccountPen
                        List<EdlERP.Deudores.rpAccountPen> oCol1 = oBiz.RepAccountsPen(obj.Report, obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.InvTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 4:
                                SortedList1 = oCol1.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                        }
                        AppERP.Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable dt1 = new AppERP.Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable();
                        foreach (EdlERP.Deudores.rpAccountPen item in SortedList1)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.InvTypeName;
                                    break;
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
                            if (EntityID != item.CustomerID)
                            {
                                EntityID = item.CustomerID;
                                AmountSum = 0;
                            }
                            AmountSum += item.AmountDeu;
                            dt1.AdddtAccountsPenRow(item.DocDate,
                                item.Doc,
                                item.Note,
                                item.DueDate,
                                item.DueDays,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvCode,
                                Wpf256.BaseHelper.StrZero(item.CustInvID, 5, true),
                                item.SubAccount,
                                item.AmountDoc,
                                item.AmountPay,
                                item.AmountFin,
                                item.AmountDeu,
                                AmountSum,
                                grupo);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "DiasVto", MaxLength = 4, Format = "I" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "SubCuenta", MaxLength = 0, Format = "X" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "DeudaFin", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Deudores.rpSAccountPen(), dt1, oCF);
                        break;
                    #endregion
                    case 1:
                        #region AccountDue
                        List<EdlERP.Deudores.rpAccountPen> oCol0 = oBiz.RepAccountsPen(obj.Report, obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.InvTypeName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => x.DueDate).ThenBy(x => x.Doc);
                                break;
                        }
                        AppERP.Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable dt0 = new AppERP.Reports.Deudores.dsRepDeudores.dtAccountsPenDataTable();
                        foreach (EdlERP.Deudores.rpAccountPen item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.InvTypeName;
                                    break;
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
                            if (EntityID != item.CustomerID)
                            {
                                EntityID = item.CustomerID;
                                AmountSum = 0;
                            }
                            AmountSum += item.AmountDeu;
                            dt0.AdddtAccountsPenRow(item.DocDate,
                                item.Doc,
                                item.Note,
                                item.DueDate,
                                item.DueDays,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvCode,
                                Wpf256.BaseHelper.StrZero(item.CustInvID, 5, true),
                                item.SubAccount,
                                item.AmountDoc,
                                item.AmountPay,
                                item.AmountFin,
                                item.AmountDeu,
                                AmountSum,
                                grupo);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "DiasVto", MaxLength = 4, Format = "I" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "SubCuenta", MaxLength = 0, Format = "X" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "DeudaFin", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Deudores.rpSAccountDue(), dt0, oCF);
                        break;
                    #endregion
                    case 2:
                        #region AccountBal
                        List<EdlERP.Deudores.rpAccountBal> oCol3 = oBiz.RepAccountsBal(obj.Report, obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList3 = oCol3.OrderBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList3 = oCol3.OrderBy(x => x.InvTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList3 = oCol3.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList3 = oCol3.OrderBy(x => x.CustTypeName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 4:
                                SortedList3 = oCol3.OrderBy(x => x.ProvinceName).ThenBy(x => x.CustomerName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                        }
                        AppERP.Reports.Deudores.dsRepDeudores.dtAccountsBalDataTable dt3 = new AppERP.Reports.Deudores.dsRepDeudores.dtAccountsBalDataTable();
                        foreach (EdlERP.Deudores.rpAccountBal item in SortedList3)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.InvTypeName;
                                    break;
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
                            if (item.CustomerID != EntityID)
                            {
                                EntityID = item.CustomerID;
                                AmountSum = 0;
                            }
                            AmountSum += item.AmountDeb - item.AmountHab;
                            dt3.AdddtAccountsBalRow(item.DocDate,
                                item.Doc,
                                item.Note,
                                item.DueDate,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.CityName,
                                item.ProvCode,
                                Wpf256.BaseHelper.StrZero(item.CustInvID, 5, true),
                                item.SubAccount,
                                item.AmountDeb,
                                item.AmountHab,
                                AmountSum,
                                grupo);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "SubCuenta", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new AppERP.Reports.Deudores.rpSAccountBal(), dt3, oCF);
                        break;
                    #endregion
                    case 3:
                    case 5:
                        #region AccountSum
                        int decimals = 2;
                        List<EdlERP.Deudores.rpAccountSum> oCol4 = oBiz.RepAccountsSum(obj.Report, obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupID, obj.CustTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList4 = oCol4.Select(x => new EdlERP.General.rpSummary
                        {
                            ParentID = "",
                            ParentName = obj.Orders == 0 ? "" : obj.Orders == 2 ? x.InvTypeName : obj.Orders == 3 ? x.SPersonName : obj.Orders == 4 ? x.CustTypeName : x.ProvinceName,
                            EntityID = Wpf256.BaseHelper.StrZero(x.CustomerID, 5),
                            EntityName = x.CustomerName,
                            EntityDet = "",
                            Total = x.AmountSal
                        }).OrderBy(x => x.EntityName).ToList();
                        AppERP.Reports.Estadisticas.dsRepPeriod.SummaryDataTable dt4 = new AppERP.Reports.Estadisticas.dsRepPeriod.SummaryDataTable();
                        foreach (EdlERP.General.rpSummary item in SortedList4)
                        {
                            dt4.AddSummaryRow(item.ParentID, item.ParentName, item.EntityID, item.EntityName, item.EntityDet, item.Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new AppERP.Reports.General.rpGenResumen(), dt4, oCF);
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