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
    public partial class cnRepsStockSerials : Wpf256.cnReps
    {
        EdlDRO.rfStockSerial objRep;
        public cnRepsStockSerials()
        {
            EdlDRO.rfStockSerial def = new EdlDRO.rfStockSerial();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfStockSerial();
            ReportTypes.Add(new Edl256.edReportType { Name = "SERIES ACTIVAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR SERIE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR PRODUCTO", VerticalOrientation = false });
            ReportOrders = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,TEMPERATURA";
            InitializeComponent();
            objRep = (EdlDRO.rfStockSerial)_oEntContext;
            objRep.WarehID = 5;
            objRep.StockID = 1;
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            try
            {
                switch (objRep.Report)
                {
                    case 0:
                        OrdersEnabled = true;
                        SerialID.Visibility = Visibility.Collapsed;
                        ProductID.Visibility = Visibility.Visible;
                        BatchID.Visibility = Visibility.Visible;
                        StockID.Visibility = Visibility.Visible;
                        WarehID.Visibility = Visibility.Visible;
                        DateIni.Visibility = Visibility.Collapsed;
                        DateEnd.Visibility = Visibility.Collapsed;
                        ProductID.IsEnabled = true;
                        BatchID.IsEnabled = true;
                        StockID.IsEnabled = true;
                        WarehID.IsEnabled = true;
                        LaboratoryID.IsEnabled = true;
                        DrugID.IsEnabled = true;
                        PTypeID.IsEnabled = true;
                        CTempID.IsEnabled = true;
                        GroupID.IsEnabled = true;
                        break;
                    case 1:
                        OrdersEnabled = false;
                        SerialID.Visibility = Visibility.Visible;
                        ProductID.Visibility = Visibility.Collapsed;
                        BatchID.Visibility = Visibility.Collapsed;
                        StockID.Visibility = Visibility.Collapsed;
                        WarehID.Visibility = Visibility.Visible;
                        DateIni.Visibility = Visibility.Collapsed;
                        DateEnd.Visibility = Visibility.Collapsed;
                        ProductID.IsEnabled = false;
                        BatchID.IsEnabled = false;
                        StockID.IsEnabled = false;
                        WarehID.IsEnabled = false;
                        LaboratoryID.IsEnabled = false;
                        DrugID.IsEnabled = false;
                        PTypeID.IsEnabled = false;
                        CTempID.IsEnabled = false;
                        GroupID.IsEnabled = false;
                        break;
                    default:
                        OrdersEnabled = false;
                        SerialID.Visibility = Visibility.Collapsed;
                        ProductID.Visibility = Visibility.Visible;
                        BatchID.Visibility = Visibility.Visible;
                        StockID.Visibility = Visibility.Visible;
                        WarehID.Visibility = Visibility.Collapsed;
                        DateIni.Visibility = Visibility.Visible;
                        DateEnd.Visibility = Visibility.Visible;
                        ProductID.IsEnabled = true;
                        BatchID.IsEnabled = true;
                        StockID.IsEnabled = true;
                        WarehID.IsEnabled = false;
                        LaboratoryID.IsEnabled = false;
                        DrugID.IsEnabled = false;
                        PTypeID.IsEnabled = false;
                        CTempID.IsEnabled = false;
                        GroupID.IsEnabled = false;
                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            BrlDRO.brStockSerials oBiz = new BrlDRO.brStockSerials();
            switch (objRep.Report)
            {
                #region Series Activas
                case 0:
                    if (objRep.ProductID == 0)
                        MsgRep = "NO HA SELECCIONADO EL PRODUCTO";
                    else
                    {
                        List<EdlDRO.rpStockSerialAct> oCol0 = oBiz.RepStockSerialsAct(objRep.ProductID, objRep.BatchID,
                        objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID, objRep.PTypeID,
                        objRep.CTempID, objRep.GroupID, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ProductID).
                            ThenBy(x => x.VtoDateOrd).ThenBy(x => x.BatchName).ThenBy(x => x.TraceCode);
                        switch (objRep.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.LaboratoryName).
                                    ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ProductID).
                                    ThenBy(x => x.VtoDateOrd).ThenBy(x => x.BatchName).ThenBy(x => x.TraceCode);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.DrugName).
                                    ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ProductID).
                                    ThenBy(x => x.VtoDateOrd).ThenBy(x => x.BatchName).ThenBy(x => x.TraceCode);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.PTypeName).
                                    ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ProductID).
                                    ThenBy(x => x.VtoDateOrd).ThenBy(x => x.BatchName).ThenBy(x => x.TraceCode);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.CTempName).
                                    ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ProductID).
                                    ThenBy(x => x.VtoDateOrd).ThenBy(x => x.BatchName).ThenBy(x => x.TraceCode);
                                break;
                        }
                        Reports.Stock.dsRepStocks.dtStockSerialsActDataTable dt0 = new Reports.Stock.dsRepStocks.dtStockSerialsActDataTable();
                        foreach (EdlDRO.rpStockSerialAct oEnt in SortedList0)
                        {
                            string Grupo = oEnt.StockName.Trim() + " ";
                            switch (objRep.Orders)
                            {
                                case 1:
                                    Grupo += oEnt.LaboratoryName;
                                    break;
                                case 2:
                                    Grupo += oEnt.DrugName;
                                    break;
                                case 3:
                                    Grupo += oEnt.PTypeName;
                                    break;
                                case 4:
                                    Grupo += oEnt.CTempName;
                                    break;
                            }
                            dt0.AdddtStockSerialsActRow(oEnt.StockName, Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                oEnt.ProductName, oEnt.Detail, oEnt.BatchName, oEnt.VtoDate,
                                oEnt.TraceCode, oEnt.TraceGS1, oEnt.LabelCode, oEnt.UnitItem, Grupo);
                        }
                        FormRep.BuildReport(new Reports.Stock.rpStockSerialsAct(), dt0, oCF);
                    }
                    break;
                #endregion
                #region Trazabiliad por Serie
                case 1:
                    if (objRep.SerialID == 0)
                        MsgRep = "NO HA SELECCIONADO LA SERIE";
                    else
                    {
                        List<EdlDRO.rpStockSerialMov> oCol1 = oBiz.RepStockSerialsTra(objRep.SerialID,
                        Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.ProductName).ThenBy(x => x.Detail).
                            ThenBy(x => x.ProductID).ThenBy(x => x.TraceCode).ThenBy(x => x.UpdDate);
                        Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable dt1 = new Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable();
                        foreach (EdlDRO.rpStockSerialMov oEnt in SortedList1)
                        {
                            string estado = (bool)oEnt.Active ? "ACTIVO" : "INACTIVO";
                            dt1.AdddtStockSerialsMovRow(oEnt.UpdDate, oEnt.Doc,
                                Wpf256.BaseHelper.StrZero(oEnt.DocID, 8),
                                oEnt.TraceCode, oEnt.TraceGS1, oEnt.LabelCode, estado,
                                Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5), oEnt.ProductName, oEnt.Detail,
                                oEnt.BatchName, oEnt.VtoDate,
                                oEnt.StockName, oEnt.WarehName, oEnt.Document,
                                Wpf256.BaseHelper.StrZero(oEnt.EntityID, 5, true), oEnt.EntityName,
                                Wpf256.BaseHelper.StrZero(oEnt.AgentID, 5, true), oEnt.AgentName,
                                oEnt.UpdUser, oEnt.UnitItem);
                        }
                        FormRep.BuildReport(new Reports.Stock.rpStockSerialsTra(), dt1, oCF);
                    }
                    break;
                #endregion
                #region Trazabilidad por Producto
                case 2:
                    if (objRep.ProductID == 0)
                        MsgRep = "NO HA SELECCIONADO EL PRODUCTO";
                    else
                    {
                        List<EdlDRO.rpStockSerialMov> oCol2 = oBiz.RepStockSerialsPro(objRep.ProductID, objRep.BatchID,
                            objRep.StockID, objRep.DateIni, objRep.DateEnd,
                            Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.ProductName).ThenBy(x => x.Detail).
                            ThenBy(x => x.ProductID).ThenBy(x => x.UpdDate).ThenBy(x => x.TraceCode);
                        Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable dt2 = new Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable();
                        foreach (EdlDRO.rpStockSerialMov oEnt in SortedList2)
                        {
                            string estado = "";
                            dt2.AdddtStockSerialsMovRow(oEnt.UpdDate, oEnt.Doc,
                               Wpf256.BaseHelper.StrZero(oEnt.DocID, 8),
                               oEnt.TraceCode, oEnt.TraceGS1, oEnt.LabelCode, estado,
                               Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5), oEnt.ProductName, oEnt.Detail,
                               oEnt.BatchName, oEnt.VtoDate,
                               oEnt.StockName, oEnt.WarehName, oEnt.Document,
                               Wpf256.BaseHelper.StrZero(oEnt.EntityID, 5, true), oEnt.EntityName,
                               Wpf256.BaseHelper.StrZero(oEnt.AgentID, 5, true), oEnt.AgentName,
                               oEnt.UpdUser, oEnt.UnitItem);
                        }
                        FormRep.BuildReport(new Reports.Stock.rpStockSerialsPro(), dt2, oCF);
                    }
                    break;
                    #endregion
            }
        }
        #endregion

        #region ProductID_ValueChanged
        private void ProductID_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            BatchID.UpdList(objRep.ProductID);
        }
        #endregion
    }
}