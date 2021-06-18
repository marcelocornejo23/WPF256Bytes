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
    public partial class cnRepsChecks : Wpf256.cnReps
    {
        public cnRepsChecks()
        {
            EdlERP.rfCheck def = new EdlERP.rfCheck();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfCheck();
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EN CARTERA" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EN CARTERA POR CLIENTES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES DEPOSITADOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS POR VENCIMIENTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS POR EMISION" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECIBIDOS EN COBRANZAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECIBIDOS EN ING.VARIOS" });

            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES PROVEEDORES POR VENCIMIENTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES PROVEEDORES POR REGISTRO" });

            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES EMITIDOS EN PAGOS VARIOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECHAZADOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CHEQUES RECHAZADOS ND PENDIENTE" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfCheck obj = (EdlERP.rfCheck)_oEntContext;
            BankID.IsEnabled = obj.Report == 2 || obj.Report == 3 || obj.Report == 4 ? true : false;
            BankID.Visibility = obj.Report == 2 || obj.Report == 3 || obj.Report == 4 || obj.Report == 6 || obj.Report == 9 ? Visibility.Visible : Visibility.Collapsed;
            CustomerID.IsEnabled = obj.Report == 0 || obj.Report == 1 || obj.Report == 5 || obj.Report == 10 || obj.Report == 11 ? true : false;
            CustomerID.Visibility = obj.Report == 0 || obj.Report == 1 || obj.Report == 5 || obj.Report == 10 || obj.Report == 11 ? Visibility.Visible : Visibility.Collapsed;
            SupplierID.IsEnabled = obj.Report == 7 || obj.Report == 8 ? true : false;
            SupplierID.Visibility = obj.Report == 7 || obj.Report == 8 ? Visibility.Visible : Visibility.Collapsed;
            CityID.IsEnabled = obj.Report == 0 || obj.Report == 1 || obj.Report == 5 || obj.Report == 10 || obj.Report == 11 ? true : false;
            CityID.Visibility = obj.Report == 0 || obj.Report == 1 || obj.Report == 5 || obj.Report == 10 || obj.Report == 11 ? Visibility.Visible : Visibility.Collapsed;
            BantID.IsEnabled = obj.Report == 0 || obj.Report == 1 || obj.Report == 5 || obj.Report == 10 || obj.Report == 11 ? true : false;
            BantID.Visibility = obj.Report == 0 || obj.Report == 1 || obj.Report == 5 || obj.Report == 10 || obj.Report == 11 ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfCheck obj = (EdlERP.rfCheck)_oEntContext;
                BrlERP.brRepChecks oBiz = new BrlERP.brRepChecks();
                Reports.Finanzas.dsRepFinanzas.dtChecksDataTable dt = new Reports.Finanzas.dsRepFinanzas.dtChecksDataTable();
                bool OrdFecReg = false;
                switch (obj.Report)
                {
                    case 0:
                        #region CheckTPend
                        List<EdlERP.rpCheckBook> oCol0 = oBiz.RepCheckTPend(obj.CustomerID, obj.CityID, obj.BantID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList0)
                        {
                            string bankname = item.BankName;
                            dt.AdddtChecksRow(item.CreDate,item.CheckDate,
                                item.CheckNum,
                                bankname,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                item.EntityName,
                                "", "", OrdFecReg);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Comprobante1", MaxLength = 0, Format = "X" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Comprobante2", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckPend(), dt, oCF);
                        break;
                    #endregion
                    case 1:
                        #region CheckTPend
                        List<EdlERP.rpCheckBook> oCol9 = oBiz.RepCheckTPend(obj.CustomerID, obj.CityID, obj.BantID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList9 = oCol9.OrderBy(x => x.EntityName).ThenBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList9)
                        {
                            string bankname = item.BankName;
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                bankname,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                item.EntityName,
                                "", "",OrdFecReg);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Comprobante1", MaxLength = 0, Format = "X" });
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Comprobante2", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckPend(), dt, oCF);
                        break;
                    #endregion
                    case 2:
                        #region CheckTDepo
                        List<EdlERP.rpCheckBook> oCol1 = oBiz.RepCheckTDepo(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList1)
                        {
                            string entityname = item.EntityName.Trim() + "     " + item.BankAccount.Trim() + " " + item.BTypeName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 3:
                        #region CheckPBook
                        List<EdlERP.rpCheckBook> oCol2 = oBiz.RepCheckPBook(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList2)
                        {
                            string entityname = item.BankName.Trim() + "     " + item.BankAccount.Trim();
                            string bankname = item.BankName.Trim() + "     " + item.ProvCode + " " + item.CityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                bankname,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.BankID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 4:
                        #region CheckPFReg
                        List<EdlERP.rpCheckBook> oColA = oBiz.RepCheckPFReg(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedListA = oColA.OrderBy(x => x.CreDate);
                        foreach (EdlERP.rpCheckBook item in SortedListA)
                        {
                            string entityname = item.BankName.Trim() + "     " + item.BankAccount.Trim();
                            string bankname = item.BankName.Trim() + "     " + item.ProvCode + " " + item.CityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                bankname,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.BankID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, true);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 5:
                        #region CheckTCust
                        List<EdlERP.rpCheckBook> oCol3 = oBiz.RepChecKTCust(obj.CustomerID, obj.CityID, obj.BantID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList3 = oCol3.OrderBy(x => x.EntityName).ThenBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList3)
                        {
                            string entityname = item.EntityName.Trim() + "     " + item.EntityProvCode + " " + item.EntityCityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 6:
                        #region CheckPVarI
                        List<EdlERP.rpCheckBook> oCol4 = oBiz.RepCheckTVarI(
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList4 = oCol4.OrderBy(x => x.DocI).ThenBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList4)
                        {
                            string bankname = item.BankName.Trim() + "     " + item.ProvCode + " " + item.CityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                bankname,
                                item.Amount,
                                item.DocI.Substring(10, 5),
                                item.EntityName,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 7:
                        #region CheckPSupp
                        List<EdlERP.rpCheckBook> oCol5 = oBiz.RepCheckPSupp(obj.SupplierID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList5 = oCol5.OrderBy(x => x.EntityName).ThenBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList5)
                        {
                            string entityname = item.EntityName.Trim() + "     " + item.EntityProvCode + " " + item.EntityCityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Comprobante2", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 8:
                        #region CheckPSReg
                        List<EdlERP.rpCheckBook> oColB = oBiz.RepCheckPSReg(obj.SupplierID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedListB = oColB.OrderBy(x => x.EntityName).ThenBy(x => x.CreDate);
                        foreach (EdlERP.rpCheckBook item in SortedListB)
                        {
                            string entityname = item.EntityName.Trim() + "     " + item.EntityProvCode + " " + item.EntityCityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Comprobante2", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 9:
                        #region CheckPVarE
                        List<EdlERP.rpCheckBook> oCol6 = oBiz.RepCheckPVarE(
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList6 = oCol6.OrderBy(x=>x.DocI).ThenBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList6)
                        {
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                item.DocI.Substring(10,5),
                                item.EntityName,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        oCF.Add(new Edl256.dtColumnFormat { Caption = "Comprobante2", MaxLength = 0, Format = "X" });
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 10:
                        #region CheckTRech
                        List<EdlERP.rpCheckBook> oCol7 = oBiz.RepCheckTRech(obj.CustomerID, obj.CityID, obj.BantID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList7 = oCol7.OrderBy(x => x.EntityName).ThenBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList7)
                        {
                            string entityname = item.EntityName.Trim() + "     " + item.EntityProvCode + " " + item.EntityCityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
                        break;
                    #endregion
                    case 11:
                        #region CheckTRPen
                        List<EdlERP.rpCheckBook> oCol8 = oBiz.RepCheckTRPen(obj.CustomerID, obj.CityID, obj.BantID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList8 = oCol8.OrderBy(x => x.EntityName).ThenBy(x => x.CheckDate);
                        foreach (EdlERP.rpCheckBook item in SortedList8)
                        {
                            string entityname = item.EntityName.Trim() + "     " + item.EntityProvCode + " " + item.EntityCityName.Trim();
                            dt.AdddtChecksRow(item.CreDate, item.CheckDate,
                                item.CheckNum,
                                item.BankName,
                                item.Amount,
                                Wpf256.BaseHelper.StrZero(item.EntityID, 5),
                                entityname,
                                item.DocI,
                                item.DocO, OrdFecReg);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpCheckBook(), dt, oCF);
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