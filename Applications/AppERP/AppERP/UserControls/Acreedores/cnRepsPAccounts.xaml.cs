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
    public partial class cnRepsPAccounts : Wpf256.cnReps
    {
        public cnRepsPAccounts()
        {
            EdlERP.Acreedores.rfAccount def = new EdlERP.Acreedores.rfAccount();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.rfAccount();
            ReportTypes.Add(new Edl256.edReportType { Name = "ACREEDORES PENDIENTE FECHA DE EMISION" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ACREEDORES PENDIENTE FECHA DE VTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ACREEDORES RESUMEN CUENTA CORRIENTE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ACREEDORES RESUMEN GENERAL" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ACREEDORES PENDIENTE HISTORICO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "ACREEDORES RESUMEN GENERAL HISTORICO" });
            ReportOrders = "PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR,PROVINCIA";
            ReportGroups = "PROVEEDOR,TIPO DE COMPRA,TIPO DE PROVEEDOR,PROVINCIA";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.Acreedores.rfAccount obj = (EdlERP.Acreedores.rfAccount)_oEntContext;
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
                EdlERP.Acreedores.rfAccount obj = (EdlERP.Acreedores.rfAccount)_oEntContext;
                BrlERP.Acreedores.brRepAccounts oBiz = new BrlERP.Acreedores.brRepAccounts();
                int EntityID = 0;
                decimal AmountSum = 0;
                switch (obj.Report)
                {
                    case 0:
                    case 4:
                        #region AccountPen
                        List<EdlERP.Acreedores.rpAccountPen> oCol1 = oBiz.RepAccountsPen(obj.Report, obj.SupplierID, obj.InvTypeID,
                            obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.InvTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.SuppTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.ProvinceName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                        }
                        Reports.Acreedores.dsRepAcreedores.dtAccountsPenDataTable dt1 = new Reports.Acreedores.dsRepAcreedores.dtAccountsPenDataTable();
                        foreach (EdlERP.Acreedores.rpAccountPen item in SortedList1)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.InvTypeName;
                                    break;
                                case 2:
                                    grupo = item.SuppTypeName;
                                    break;
                                case 3:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            if (EntityID != item.SupplierID)
                            {
                                EntityID = item.SupplierID;
                                AmountSum = 0;
                            }
                            AmountSum += item.AmountDeu;
                            dt1.AdddtAccountsPenRow(item.DocDate,
                                item.Doc,
                                item.Note,
                                item.ExpDate,
                                item.ExpDays,
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5),
                                item.SupplierName,
                                item.CityName,
                                item.ProvCode,
                                Wpf256.BaseHelper.StrZero(item.SuppInvID, 5, true),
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
                        FormRep.BuildReport(new Reports.Acreedores.rpPAccountPen(), dt1, oCF);
                        break;
                    #endregion
                    case 1:
                        #region AccountExp
                        List<EdlERP.Acreedores.rpAccountPen> oCol0 = oBiz.RepAccountsPen(obj.Report, obj.SupplierID, obj.InvTypeID,
                            obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.SupplierName).ThenBy(x => x.ExpDate).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.InvTypeName).ThenBy(x => x.SupplierName).ThenBy(x => x.ExpDate).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.SuppTypeName).ThenBy(x => x.SupplierName).ThenBy(x => x.ExpDate).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.ProvinceName).ThenBy(x => x.SupplierName).ThenBy(x => x.ExpDate).ThenBy(x => x.Doc);
                                break;
                        }
                        Reports.Acreedores.dsRepAcreedores.dtAccountsPenDataTable dt0 = new Reports.Acreedores.dsRepAcreedores.dtAccountsPenDataTable();
                        foreach (EdlERP.Acreedores.rpAccountPen item in SortedList0)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.InvTypeName;
                                    break;
                                case 2:
                                    grupo = item.SuppTypeName;
                                    break;
                                case 3:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            if (EntityID != item.SupplierID)
                            {
                                EntityID = item.SupplierID;
                                AmountSum = 0;
                            }
                            AmountSum += item.AmountDeu;
                            dt0.AdddtAccountsPenRow(item.DocDate,
                                item.Doc,
                                item.Note,
                                item.ExpDate,
                                item.ExpDays,
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5),
                                item.SupplierName,
                                item.CityName,
                                item.ProvCode,
                                Wpf256.BaseHelper.StrZero(item.SuppInvID, 5, true),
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
                        FormRep.BuildReport(new Reports.Acreedores.rpPAccountExp(), dt0, oCF);
                        break;
                    #endregion
                    case 2:
                        #region AccountBal
                        List<EdlERP.Acreedores.rpAccountBal> oCol3 = oBiz.RepAccountsBal(obj.Report, obj.SupplierID, obj.InvTypeID,
                            obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList3 = oCol3.OrderBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList3 = oCol3.OrderBy(x => x.InvTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 2:
                                SortedList3 = oCol3.OrderBy(x => x.SuppTypeName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                            case 3:
                                SortedList3 = oCol3.OrderBy(x => x.ProvinceName).ThenBy(x => x.SupplierName).ThenBy(x => Edl256.Helper.DateToYYYYMMDD(x.DocDate)).ThenBy(x => x.Doc);
                                break;
                        }
                        Reports.Acreedores.dsRepAcreedores.dtAccountsBalDataTable dt3 = new Reports.Acreedores.dsRepAcreedores.dtAccountsBalDataTable();
                        foreach (EdlERP.Acreedores.rpAccountBal item in SortedList3)
                        {
                            string grupo = "";
                            switch (obj.Orders)
                            {
                                case 1:
                                    grupo = item.InvTypeName;
                                    break;
                                case 2:
                                    grupo = item.SuppTypeName;
                                    break;
                                case 3:
                                    grupo = item.ProvinceName;
                                    break;
                            }
                            if (item.SupplierID != EntityID)
                            {
                                EntityID = item.SupplierID;
                                AmountSum = 0;
                            }
                            AmountSum += item.AmountDeb - item.AmountHab;
                            dt3.AdddtAccountsBalRow(item.DocDate,
                                item.Doc,
                                item.Note,
                                item.ExpDate,
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5),
                                item.SupplierName,
                                item.CityName,
                                item.ProvCode,
                                Wpf256.BaseHelper.StrZero(item.SuppInvID, 5, true),
                                item.SubAccount,
                                item.AmountDeb,
                                item.AmountHab,
                                AmountSum,
                                grupo);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "SubCuenta", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Acreedores.rpPAccountBal(), dt3, oCF);
                        break;
                    #endregion
                    case 3:
                    case 5:
                        #region AccountSum
                        int decimals = 2;
                        List<EdlERP.Acreedores.rpAccountSum> oCol4 = oBiz.RepAccountsSum(obj.Report, obj.SupplierID, obj.InvTypeID,
                            obj.GroupID, obj.SuppTypeID, obj.ProvinceID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList4 = oCol4.Select(x => new EdlERP.General.rpSummary
                        {
                            ParentID = "",
                            ParentName = obj.Orders == 0 ? "" : obj.Orders == 1 ? x.InvTypeName : obj.Orders == 2 ? x.SuppTypeName : x.ProvinceName,
                            EntityID = Wpf256.BaseHelper.StrZero(x.SupplierID, 5),
                            EntityName = x.SupplierName,
                            EntityDet = "",
                            Total = x.AmountSal
                        }).OrderBy(x => x.EntityName).ToList();
                        Reports.Estadisticas.dsRepPeriod.SummaryDataTable dt4 = new Reports.Estadisticas.dsRepPeriod.SummaryDataTable();
                        foreach (EdlERP.General.rpSummary item in SortedList4)
                        {
                            dt4.AddSummaryRow(item.ParentID, item.ParentName, item.EntityID, item.EntityName, item.EntityDet, item.Total, decimals);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.General.rpGenResumen(), dt4, oCF);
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