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
    public partial class cnRepsStockExps : Wpf256.cnReps
    {
        public cnRepsStockExps()
        {
            EdlDRO.rfStockExp def = new EdlDRO.rfStockExp();
            Edl256.InpcHelper.ResetProperties(def);
            def.StockID = 1;
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfStockExp();
            ReportTypes.Add(new Edl256.edReportType { Name = "VENCIMIENTO POR PRODUCTOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "VENCIMIENTO POR SERIES" });
            ReportDetail = "STOCK,DEPOSITOS";
            ReportOrders = "LABORATORIO,DROGA,TIPO DE PRODUCTO,TEMPERATURA";
            InitializeComponent();
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                EdlDRO.rfStockExp obj = (EdlDRO.rfStockExp)_oEntContext;
                BrlDRO.brStockExps oBiz = new BrlDRO.brStockExps();
                switch (obj.Report)
                {
                    case 0:
                        List<EdlDRO.rpStockExpPro> oCol0 = oBiz.RepStockÈxpsPro(obj.DateIni, obj.DateEnd,
                            obj.StockID, obj.WarehID, obj.LaboratoryID, obj.DrugID, obj.PTypeID,
                            obj.CTempID, obj.GroupID, obj.ProductID, Wpf256.bcApplication._UserLog);
                        var SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                            ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                break;
                        }
                        Reports.Stock.dsRepStocks.dtStockExpsProDataTable dt0 = new Reports.Stock.dsRepStocks.dtStockExpsProDataTable();
                        foreach (EdlDRO.rpStockExpPro oEnt in SortedList0)
                        {
                            string Grupo = "";
                            switch (obj.Orders)
                            {
                                case 0:
                                    Grupo = oEnt.LaboratoryName;
                                    break;
                                case 1:
                                    Grupo = oEnt.DrugName;
                                    break;
                                case 2:
                                    Grupo = oEnt.PTypeName;
                                    break;
                                case 3:
                                    Grupo = oEnt.CTempName;
                                    break;
                            }
                            dt0.AdddtStockExpsProRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                oEnt.ProductName, oEnt.Detail, oEnt.Batch, oEnt.ExpDate, oEnt.StockName,
                                oEnt.WarehName, oEnt.Units, Grupo);
                        }
                        FormRep.BuildReport(new Reports.Stock.rpStockExpsPro(), dt0, oCF);
                        break;
                    case 1:
                        List<EdlDRO.rpStockExpSer> oCol1 = oBiz.RepStockExpsSer(obj.DateIni, obj.DateEnd,
                            obj.StockID, obj.WarehID, obj.LaboratoryID, obj.DrugID, obj.PTypeID,
                            obj.CTempID, obj.GroupID, obj.ProductID, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                            ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                            ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                        switch (obj.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                                    ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                                    ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                                    ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                                break;
                        }
                        Reports.Stock.dsRepStocks.dtStockExpsSerDataTable dt1 = new Reports.Stock.dsRepStocks.dtStockExpsSerDataTable();
                        foreach (EdlDRO.rpStockExpSer oEnt in SortedList1)
                        {
                            string Grupo = "";
                            switch (obj.Orders)
                            {
                                case 0:
                                    Grupo = oEnt.LaboratoryName;
                                    break;
                                case 1:
                                    Grupo = oEnt.DrugName;
                                    break;
                                case 2:
                                    Grupo = oEnt.PTypeName;
                                    break;
                                case 3:
                                    Grupo = oEnt.CTempName;
                                    break;
                            }
                            dt1.AdddtStockExpsSerRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5) + " " +
                                oEnt.ProductName.Trim() + " " + oEnt.Detail.Trim() + " " + oEnt.CTempLet,
                                oEnt.Batch, oEnt.ExpDate, oEnt.TraceCode,
                                oEnt.StockName, oEnt.WarehName, oEnt.Units, Grupo);
                        }
                        FormRep.BuildReport(new Reports.Stock.rpStockExpsSer(), dt1, oCF);
                        break;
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