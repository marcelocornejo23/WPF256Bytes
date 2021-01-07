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
    public partial class cnRepsTransfers : Wpf256.cnReps
    {
        public cnRepsTransfers()
        {
            EdlERP.rfTransfer def = new EdlERP.rfTransfer();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfTransfer();
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS PENDIENTES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS POR CLIENTES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS POR BANCOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS POR VENDEDORES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS EMITIDAS POR VENCIMIENTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS EMITIDAS POR REGISTRO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS EMITIDAS POR BANCOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS PROVEEDORES POR VENCIMIENTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS PROVEEDORES POR REGISTRO" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfTransfer obj = (EdlERP.rfTransfer)_oEntContext;
            CustomerID.IsEnabled = obj.Report == 1 || obj.Report == 2 || obj.Report == 3 ? true : false;
            SPersonID.IsEnabled = obj.Report == 1 || obj.Report == 2 || obj.Report == 3 ? true : false;
            SupplierID.IsEnabled = obj.Report == 7 || obj.Report ==8 ? true : false;
            CustomerID.Visibility = CustomerID.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
            SPersonID.Visibility = SPersonID.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
            SupplierID.Visibility = SupplierID.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlERP.rfTransfer obj = (EdlERP.rfTransfer)_oEntContext;
                BrlERP.brRepTransfers oBiz = new BrlERP.brRepTransfers();
                bool OrdFecReg = false;
                string Description = "";
                switch (obj.Report)
                {
                    case 0:
                        #region Recibidas Pendientes
                        List<EdlERP.rpTransTPend> oCol0 = oBiz.RepTransTPend(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.Amount);
                        Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable dt0 = new Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable();
                        foreach (EdlERP.rpTransTPend item in SortedList0)
                        {
                            dt0.AdddtTransTBookRow(Wpf256.BaseHelper.StrZero(item.BankID, 5),
                                item.BankName,
                                item.BankDate,
                                item.TTypeName,
                                item.Amount,
                                "", "", "", item.Note, item.Received);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransTPend(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region Recibidas Por Clientes
                        List<EdlERP.rpTransTBook> oCol1 = oBiz.RepTransTBook(obj.BankID, obj.CustomerID, obj.SPersonID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.CustomerName).ThenBy(x => x.CustomerID).ThenBy(x => x.BankDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable dt1 = new Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable();
                        foreach (EdlERP.rpTransTBook item in SortedList1)
                        {
                            dt1.AdddtTransTBookRow(Wpf256.BaseHelper.StrZero(item.BankID, 5),
                                item.BankName,
                                item.BankDate,
                                item.TTypeName,
                                item.Amount,
                                item.DocO,
                                Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName, "", "");
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransTBook(), dt1, oCF);
                        break;
                    #endregion
                    case 2:
                        #region Recibidas Por Bancos
                        List<EdlERP.rpTransTBook> oCol2 = oBiz.RepTransTBook(obj.BankID, obj.CustomerID, obj.SPersonID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.BankID).ThenBy(x => x.BankDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable dt2 = new Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable();
                        foreach (EdlERP.rpTransTBook item in SortedList2)
                        {
                            dt2.AdddtTransTBookRow(Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.BankDate,
                                item.TTypeName,
                                item.Amount,
                                item.DocO,
                                Wpf256.BaseHelper.StrZero(item.BankID, 5),
                                item.BankName, "", "");
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransTBook(), dt2, oCF);
                        break;
                    #endregion
                    case 3:
                        #region Recibidas Por Vendedores
                        List<EdlERP.rpTransTBook> oCol3 = oBiz.RepTransTBook(obj.BankID, obj.CustomerID, obj.SPersonID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList3 = oCol3.OrderBy(x => x.SPersonName).ThenBy(x => x.CustomerName).ThenBy(x => x.CustomerID).ThenBy(x => x.BankDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable dt3 = new Reports.Finanzas.dsRepFinanzas.dtTransTBookDataTable();
                        foreach (EdlERP.rpTransTBook item in SortedList3)
                        {
                            dt3.AdddtTransTBookRow(Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.BankDate,
                                item.TTypeName,
                                item.Amount,
                                item.DocO,
                                Wpf256.BaseHelper.StrZero(item.SPersonID, 5),
                                item.SPersonName, "", "");
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransTBook(), dt3, oCF);
                        break;
                    #endregion
                    case 4:
                        #region Emitidas por Vencimiento
                        List<EdlERP.rpTransPBook> oCol4 = oBiz.RepTransPBook(obj.BankID, 
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList4 = oCol4.OrderBy(x => x.DocDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable dt4 = new Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable();
                        foreach (EdlERP.rpTransPBook item in SortedList4)
                        {
                            Description = item.BankName.Trim() + " - " + item.Description;
                            dt4.AdddtTransPBookRow(item.RegDate,item.DocDate, item.Amount, Description, item.TTypeName,
                                item.DocI,item.DocO,OrdFecReg,"","");
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransPBook(), dt4, oCF);
                        break;
                    #endregion
                    case 5:
                        #region Emitidas por Registro
                        OrdFecReg = true;
                        List<EdlERP.rpTransPBook> oCol5 = oBiz.RepTransPFReg(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList5 = oCol5.OrderBy(x => x.RegDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable dt5 = new Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable();
                        foreach (EdlERP.rpTransPBook item in SortedList5)
                        {
                            Description = item.BankName.Trim() + " " + item.Description;
                            dt5.AdddtTransPBookRow(item.RegDate, item.DocDate, item.Amount, Description, item.TTypeName,
                                item.DocI, item.DocO, OrdFecReg, "", "");
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransPBook(), dt5, oCF);
                        break;
                    #endregion
                    case 6:
                        #region Emitidas por Banco
                        List<EdlERP.rpTransPBook> oCol6 = oBiz.RepTransPBook(obj.BankID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList6 = oCol6.OrderBy(x => x.BankID).ThenBy(x => x.DocDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable dt6 = new Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable();
                        foreach (EdlERP.rpTransPBook item in SortedList6)
                        {
                            Description = item.Description;
                            dt6.AdddtTransPBookRow(item.RegDate, item.DocDate, item.Amount, Description, item.TTypeName,
                                item.DocI, item.DocO, OrdFecReg,
                                Wpf256.BaseHelper.StrZero(item.BankID, 5), item.BankName);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransPBook(), dt6, oCF);
                        break;
                    #endregion
                    case 7:
                        #region Proveedor Vencimiento
                        List<EdlERP.rpTransPSupp> oCol7 = oBiz.RepTransPSupp(obj.BankID, obj.SupplierID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList7 = oCol7.OrderBy(x => x.SupplierName).ThenBy(x=>x.SupplierID).ThenBy(x=>x.DocDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable dt7 = new Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable();
                        foreach (EdlERP.rpTransPSupp item in SortedList7)
                        {
                            Description = item.BankName;
                            dt7.AdddtTransPBookRow(item.RegDate, item.DocDate, item.Amount, Description, item.TTypeName,
                                item.DocI, item.DocO, OrdFecReg, 
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5),item.SupplierName);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransPBook(), dt7, oCF);
                        break;
                    #endregion
                    case 8:
                        #region Proveedor Registro
                        List<EdlERP.rpTransPSupp> oCol8 = oBiz.RepTransPSReg(obj.BankID, obj.SupplierID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                        var SortedList8 = oCol8.OrderBy(x => x.SupplierName).ThenBy(x => x.SupplierID).ThenBy(x => x.RegDate);
                        Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable dt8 = new Reports.Finanzas.dsRepFinanzas.dtTransPBookDataTable();
                        foreach (EdlERP.rpTransPSupp item in SortedList8)
                        {
                            Description = item.BankName;
                            dt8.AdddtTransPBookRow(item.RegDate, item.DocDate, item.Amount, Description, item.TTypeName,
                                item.DocI, item.DocO, OrdFecReg,
                                Wpf256.BaseHelper.StrZero(item.SupplierID, 5), item.SupplierName);
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransPBook(), dt8, oCF);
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