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
    public partial class cnRepsEntries : Wpf256.cnReps
    {
        public cnRepsEntries()
        {
            EdlERP.rfEntry def = new EdlERP.rfEntry();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfEntry();
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTABILIDAD RESUMEN SUBDIARIO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTABILIDAD LISTADO SUBDIARIO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTABILIDAD LISTADO MAYOR" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTABILIDAD MAYOR CON SALDOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTABILIDAD LISTADO DE SALDOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTABILIDAD BALANCE DE SALDOS" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfEntry obj = (EdlERP.rfEntry)_oEntContext;
            switch (obj.Report)
            {
                case 0:
                    SubDiaID.IsEnabled = true;
                    AccIniID.IsEnabled = false;
                    AccEndID.IsEnabled = false;
                    EntryIni.IsEnabled = false;
                    EntryEnd.IsEnabled = false;
                    AccountID.IsEnabled = false;
                    EntDesc.IsEnabled = false;
                    break;
                case 1:
                    SubDiaID.IsEnabled = true;
                    AccIniID.IsEnabled = false;
                    AccEndID.IsEnabled = false;
                    EntryIni.IsEnabled = true;
                    EntryEnd.IsEnabled = true;
                    AccountID.IsEnabled = true;
                    EntDesc.IsEnabled = true;
                    break;
                case 2:
                case 3:
                case 4:
                    SubDiaID.IsEnabled = false;
                    AccIniID.IsEnabled = true;
                    AccEndID.IsEnabled = true;
                    EntryIni.IsEnabled = false;
                    EntryEnd.IsEnabled = false;
                    AccountID.IsEnabled = false;
                    EntDesc.IsEnabled = false;
                    break;
                case 5:
                    SubDiaID.IsEnabled = false;
                    AccIniID.IsEnabled = false;
                    AccEndID.IsEnabled = false;
                    EntryIni.IsEnabled = false;
                    EntryEnd.IsEnabled = false;
                    AccountID.IsEnabled = false;
                    EntDesc.IsEnabled = false;
                    break;
            }
            EntryIni.Visibility = obj.Report == 1 ? Visibility.Visible : Visibility.Collapsed;
            EntryEnd.Visibility = obj.Report == 1 ? Visibility.Visible : Visibility.Collapsed;
            AccountID.Visibility = obj.Report == 1 ? Visibility.Visible : Visibility.Collapsed;
            EntDesc.Visibility = obj.Report == 1 ? Visibility.Visible : Visibility.Collapsed;
            AccIniID.Visibility = obj.Report == 1 ? Visibility.Collapsed : Visibility.Visible;
            AccEndID.Visibility = obj.Report == 1 ? Visibility.Collapsed : Visibility.Visible;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfEntry obj = (EdlERP.rfEntry)_oEntContext;
                BrlERP.brRepEntries oBiz = new BrlERP.brRepEntries();
                switch (obj.Report)
                {
                    case 0:
                        #region SubDiario Resumen
                        List<EdlERP.rpSubDiariosR> oCol0 = oBiz.RepSubDiariosR(obj.Report, obj.SubDiaID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.SubDiaID).ThenBy(x => x.AccountID);
                        Reports.Contabilidad.dsRepContabilidad.dtSubdiarioResumenDataTable dt0 = new Reports.Contabilidad.dsRepContabilidad.dtSubdiarioResumenDataTable();
                        foreach (EdlERP.rpSubDiariosR item in SortedList0)
                        {
                            dt0.AdddtSubdiarioResumenRow(item.SubDiaID, item.SubDiaName,
                                item.AccountID, item.AccountName, item.AmountDeb, item.AmountHab);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpSubDiarioR(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region SubDiario Listado
                        List<EdlERP.rpSubDiariosL> oCol1 = oBiz.RepSubDiariosL(obj.Report, obj.SubDiaID, obj.EntryIni, obj.EntryEnd, obj.EntDesc, obj.AccountID, 
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.SubDiaID).ThenBy(x => x.EntDate).ThenBy(x => x.EntryID).ThenByDescending(x => x.IsDebit).ThenBy(x => x.AccountID);
                        Reports.Contabilidad.dsRepContabilidad.dtSubdiarioListadoDataTable dt1 = new Reports.Contabilidad.dsRepContabilidad.dtSubdiarioListadoDataTable();
                        foreach (EdlERP.rpSubDiariosL item in SortedList1)
                        {
                            dt1.AdddtSubdiarioListadoRow(item.SubDiaID, item.SubDiaName,
                                item.EntDate, Wpf256.BaseHelper.StrZero(item.EntryID, 8), item.Description,
                                item.AccountID, item.AccountName, item.AmountDeb, item.AmountHab);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpSubDiarioL(), dt1, oCF);
                        break;
                    #endregion
                    case 2:
                    case 3:
                        #region Mayor
                        List<EdlERP.rpCtasMayor> oCol2 = oBiz.RepCtasMayor(obj.AccIniID, obj.AccEndID,
                            obj.DateIni, obj.DateEnd, obj.Report == 2 ? false : true, Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.AccountID).ThenBy(x => x.EntDate).ThenBy(x => x.EntryID);
                        Reports.Contabilidad.dsRepContabilidad.dtMayorDataTable dt2 = new Reports.Contabilidad.dsRepContabilidad.dtMayorDataTable();
                        decimal saldo = 0;
                        string accountid = "xxxxxxx";
                        foreach (EdlERP.rpCtasMayor item in SortedList2)
                        {
                            if (item.AccountID != accountid)
                            {
                                accountid = item.AccountID;
                                saldo = 0;
                            }
                            saldo = saldo + item.AmountDeb - item.AmountHab;
                            dt2.AdddtMayorRow(item.EntDate, Wpf256.BaseHelper.StrZero(item.EntryID, 8, true),
                                item.SubDiaName, item.Description,
                                item.AccountID, item.AccountName, item.AmountDeb, item.AmountHab, saldo, 
                                item.AmountDeb-item.AmountHab);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpCtasMayor(), dt2, oCF);
                        break;
                    #endregion
                    case 4:
                        #region Saldos
                        List<EdlERP.rpCtasSaldos> oCol4 = oBiz.RepCtasSaldos(obj.AccIniID, obj.AccEndID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList4 = oCol4.OrderBy(x => x.AccountID);
                        Reports.Contabilidad.dsRepContabilidad.dtSaldosDataTable dt4 = new Reports.Contabilidad.dsRepContabilidad.dtSaldosDataTable();
                        foreach (EdlERP.rpCtasSaldos item in SortedList4)
                        {
                            dt4.AdddtSaldosRow(item.AccountID, item.AccountName, item.AmountDeb, item.AmountHab, item.AmountSalDeu, item.AmountSalAcr);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpCtasSaldos(), dt4, oCF);
                        break;
                    #endregion
                    case 5:
                        #region Balance
                        List<EdlERP.rpCtasBalance> oCol5 = oBiz.RepCtasBalance(
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList5 = oCol5.OrderBy(x => x.AccountID);
                        Reports.Contabilidad.dsRepContabilidad.dtBalanceDataTable dt5 = new Reports.Contabilidad.dsRepContabilidad.dtBalanceDataTable();
                        foreach (EdlERP.rpCtasBalance item in SortedList5)
                        {
                            dt5.AdddtBalanceRow(item.AccountID, Wpf256.BaseHelper.AccountFormat(item.AccountID, item.AccountName), 
                                item.AmountDeb, item.AmountHab);
                        }
                        FormRep.BuildReport(new Reports.Contabilidad.rpCtasBalance(), dt5, oCF);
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

        private void AccIniID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.rfEntry obj = (EdlERP.rfEntry)_oEntContext;
            if (String.IsNullOrEmpty(obj.AccIniID)) obj.AccIniID = "";
            obj.AccEndID = obj.AccIniID;
        }

        private void AccEndID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.rfEntry obj = (EdlERP.rfEntry)_oEntContext;
            if (String.IsNullOrEmpty(obj.AccEndID)) obj.AccEndID = "";
        }
    }
}