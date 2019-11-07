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
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.rfTransfer();
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS PENDIENTES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS POR CLIENTES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS POR BANCOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS RECIBIDAS POR VENDEDORES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS EMITIDAS POR VENCIMIENTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS EMITIDAS POR REGISTRO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS EMITIDAS POR BANCOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRANSFERENCIAS EMITIDAS POR PROVEEDORES" });
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            EdlERP.rfTransfer obj = (EdlERP.rfTransfer)_oEntContext;
            CustomerID.IsEnabled = obj.Report == 0 ? false : true;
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
                            dt4.AdddtTransPBookRow(item.RegDate,item.DocDate,item.BankName,item.Amount,item.Description,item.Doc,
                                
                                
                                (Wpf256.BaseHelper.StrZero(item.CustomerID, 5),
                                item.CustomerName,
                                item.BankDate,
                                item.TTypeName,
                                item.Amount,
                                item.DocO,
                                Wpf256.BaseHelper.StrZero(item.BankID, 5),
                                item.BankName, "", "");
                        }
                        FormRep.BuildReport(new Reports.Finanzas.rpTransPBook(), dt4, oCF);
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