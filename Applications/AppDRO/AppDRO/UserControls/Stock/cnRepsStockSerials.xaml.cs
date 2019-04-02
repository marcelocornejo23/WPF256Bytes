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
        public cnRepsStockSerials()
        {
            EdlDRO.rfStockSerial def = new EdlDRO.rfStockSerial();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfStockSerial();
            ReportTypes.Add(new Edl256.edReportType { Name = "SERIES ACTIVAS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR SERIE" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR PRODUCTO" });
            ReportOrders = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,TEMPERATURA";
            InitializeComponent();
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.rfStockSerial obj = (EdlDRO.rfStockSerial)_oEntContext;
                switch (obj.Report)
                {
                    case 0:
                        OrdersEnabled = true;
                        SerialID.Visibility = Visibility.Collapsed;
                        ProductID.Visibility = Visibility.Visible;
                        BatchID.Visibility = Visibility.Visible;
                        StockID.Visibility = Visibility.Visible;
                        WareHID.Visibility = Visibility.Visible;
                        DateIni.Visibility = Visibility.Collapsed;
                        DateEnd.Visibility = Visibility.Collapsed;
                        ProductID.IsEnabled = true;
                        BatchID.IsEnabled = true;
                        StockID.IsEnabled = true;
                        WareHID.IsEnabled = true;
                        LaboratoryID.IsEnabled = true;
                        DrugID.IsEnabled = true;
                        PTypeID.IsEnabled = true;
                        CTempID.IsEnabled = true;
                        ProdGroupID.IsEnabled = true;
                        break;
                    case 1:
                        OrdersEnabled = false;
                        SerialID.Visibility = Visibility.Visible;
                        ProductID.Visibility = Visibility.Collapsed;
                        BatchID.Visibility = Visibility.Collapsed;
                        StockID.Visibility = Visibility.Collapsed;
                        WareHID.Visibility = Visibility.Visible;
                        DateIni.Visibility = Visibility.Collapsed;
                        DateEnd.Visibility = Visibility.Collapsed;
                        ProductID.IsEnabled = false;
                        BatchID.IsEnabled = false;
                        StockID.IsEnabled = false;
                        WareHID.IsEnabled = false;
                        LaboratoryID.IsEnabled = false;
                        DrugID.IsEnabled = false;
                        PTypeID.IsEnabled = false;
                        CTempID.IsEnabled = false;
                        ProdGroupID.IsEnabled = false;
                        break;
                    default:
                        OrdersEnabled = false;
                        SerialID.Visibility = Visibility.Collapsed;
                        ProductID.Visibility = Visibility.Visible;
                        BatchID.Visibility = Visibility.Visible;
                        StockID.Visibility = Visibility.Visible;
                        WareHID.Visibility = Visibility.Collapsed;
                        DateIni.Visibility = Visibility.Visible;
                        DateEnd.Visibility = Visibility.Visible;
                        ProductID.IsEnabled = true;
                        BatchID.IsEnabled = true;
                        StockID.IsEnabled = true;
                        WareHID.IsEnabled = false;
                        LaboratoryID.IsEnabled = false;
                        DrugID.IsEnabled = false;
                        PTypeID.IsEnabled = false;
                        CTempID.IsEnabled = false;
                        ProdGroupID.IsEnabled = false;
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
            try
            {
                EdlDRO.rfStockSerial obj = (EdlDRO.rfStockSerial)_oEntContext;
                BrlDRO.brStockSerials oBiz = new BrlDRO.brStockSerials();
                switch (obj.Report)
                {
                    case 0:
                        List<EdlDRO.rpStockSerialAct> oCol0 = oBiz.RepStockSerialsAct(obj.ProductID, obj.BatchID,
                            obj.StockID, obj.WareHID, obj.LaboratoryID, obj.DrugID, obj.PTypeID,
                            obj.CTempID, obj.ProdGroupID, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.ProductName).ThenBy(x => x.TraceCode);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.TraceCode);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.TraceCode);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.TraceCode);
                                break;
                            case 4:
                                SortedList0 = oCol0.OrderBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.TraceCode);
                                break;
                        }
                        Reports.Stock.dsRepStocks.dtStockSerialsActDataTable dt0 = new Reports.Stock.dsRepStocks.dtStockSerialsActDataTable();
                        foreach (EdlDRO.rpStockSerialAct oEnt in SortedList0)
                        {
                            string Grupo = "";
                            switch (obj.Groups)
                            {
                                case 2:
                                    Grupo = oEnt.LaboratoryName;
                                    break;
                                case 3:
                                    Grupo = oEnt.DrugName;
                                    break;
                                case 4:
                                    Grupo = oEnt.PTypeName;
                                    break;
                                case 5:
                                    Grupo = oEnt.CTempName;
                                    break;
                            }
                            dt0.AdddtStockSerialsActRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                oEnt.ProductName, oEnt.Detail, oEnt.BatchName, oEnt.VtoDate,
                                oEnt.TraceCode, oEnt.UnitItem, Grupo);
                        }
                        oCF.Clear();
                        //FormRep.BuildReport(new Reports.Productos.rpStockSerialsAct(), dt0, oCF);
                        break;
                    case 1:
                        List<EdlDRO.rpStockSerialMov> oCol1 = oBiz.RepStockSerialsTra(obj.SerialID,
                            Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.ProductName).ThenBy(x => x.TraceCode);
                        Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable dt1 = new Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable();
                        foreach (EdlDRO.rpStockSerialMov oEnt in SortedList1)
                        {
                            dt1.AdddtStockSerialsMovRow(oEnt.UpdDate,oEnt.Doc,
                                Wpf256.BaseHelper.StrZero(oEnt.DocID, 8), oEnt.TraceCode,
                                Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5), oEnt.ProductName, oEnt.Detail,
                                oEnt.BatchName, oEnt.VtoDate,
                                oEnt.StockName, oEnt.WareHName, oEnt.Document,
                                Wpf256.BaseHelper.StrZero(oEnt.EntityID, 5), oEnt.EntityName,
                                Wpf256.BaseHelper.StrZero(oEnt.LogAgentID, 5), oEnt.LogAgentName,
                                oEnt.UpdUser);
                        }
                        oCF.Clear();
                        //FormRep.BuildReport(new Reports.Products.rpStockSerialsTra(), dt1, oCF);
                        break;
                    case 2:
                        List<EdlDRO.rpStockSerialMov> oCol2 = oBiz.RepStockSerialsPro(obj.ProductID, obj.BatchID,
                            obj.StockID, obj.DateIni, obj.DateEnd,
                            Wpf256.bcApplication._UserLog);
                        var SortedList2 = oCol2.OrderBy(x => x.ProductName).ThenBy(x=>x.UpdDate).ThenBy(x => x.TraceCode);
                        Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable dt2 = new Reports.Stock.dsRepStocks.dtStockSerialsMovDataTable();
                        foreach (EdlDRO.rpStockSerialMov oEnt in SortedList2)
                        {
                            dt2.AdddtStockSerialsMovRow(oEnt.UpdDate, oEnt.Doc,
                               Wpf256.BaseHelper.StrZero(oEnt.DocID, 8), oEnt.TraceCode,
                               Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5), oEnt.ProductName, oEnt.Detail,
                               oEnt.BatchName, oEnt.VtoDate,
                               oEnt.StockName, oEnt.WareHName, oEnt.Document,
                               Wpf256.BaseHelper.StrZero(oEnt.EntityID, 5), oEnt.EntityName,
                               Wpf256.BaseHelper.StrZero(oEnt.LogAgentID, 5), oEnt.LogAgentName,
                               oEnt.UpdUser);
                        }
                        oCF.Clear();
                        //FormRep.BuildReport(new Reports.Productos.rpStockSerialsPro(), dt2, oCF);
                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        //private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        //{
        //    EdlDRO.rfStockSerial obj = (EdlDRO.rfStockSerial)_oEntContext;
        //    if (obj.BatchID == 0)
        //        obj.ProductID = 0;
        //    else
        //    {
        //        EdlDRO.enBatch oEntity = (EdlDRO.enBatch)BatchID.oEntity;
        //        if(!String.IsNullOrEmpty(oEntity.Batch))
        //            obj.ProductID = oEntity.ProductID;
        //    }
        //}
    }

}