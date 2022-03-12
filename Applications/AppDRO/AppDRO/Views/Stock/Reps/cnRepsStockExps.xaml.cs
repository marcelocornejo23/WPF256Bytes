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
        EdlDRO.rfStockExp objRep;
        public cnRepsStockExps()
        {
            EdlDRO.rfStockExp def = new EdlDRO.rfStockExp();
            Edl256.InpcHelper.ResetProperties(def);
            def.StockID = 1;
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfStockExp();
            ReportTypes.Add(new Edl256.edReportType { Name = "VENCIMIENTO POR PRODUCTOS" });
            ReportTypes.Add(new Edl256.edReportType { Name = "VENCIMIENTO POR SERIES" });
            ReportDetail = "STOCK,DEPOSITOS,PRODUCTOS";
            ReportOrders = "LABORATORIO,DROGA,TIPO DE PRODUCTO,TEMPERATURA";
            InitializeComponent();
            objRep = (EdlDRO.rfStockExp)_oEntContext;
            objRep.StockID = 1;
        }

        #region SetReport
        public override void SetReport(Wpf256.ucReps FormRep)
        {
            try
            {
                BrlDRO.brStockExps oBiz = new BrlDRO.brStockExps();
                switch (objRep.Report)
                {
                    case 0:
                        #region StockExpPro
                        List<EdlDRO.rpStockExpPro> oCol0 = oBiz.RepStockÈxpsPro(objRep.DateIni, objRep.DateEnd,
                            objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID, objRep.PTypeID,
                            objRep.CTempID, objRep.GroupID, objRep.ProductID, Wpf256.bcApplication._UserLog);
                        switch(objRep.Detail)
                        {
                            case 0:
                                oCol0 = oCol0.GroupBy(x => new
                                {
                                    x.StockID,
                                    x.StockName,
                                    x.ProductID,
                                    x.ProductName,
                                    x.Detail,
                                    x.LaboratoryName,
                                    x.DrugName,
                                    x.PTypeName,
                                    x.Batch,
                                    x.ExpDate
                                }).Select(y => new EdlDRO.rpStockExpPro
                                {
                                    StockID = y.First().StockID,
                                    StockName = y.First().StockName,
                                    ProductID = y.First().ProductID,
                                    ProductName = y.First().ProductName,
                                    Detail = y.First().Detail,
                                    LaboratoryName = y.First().LaboratoryName,
                                    DrugName = y.First().DrugName,
                                    PTypeName = y.First().PTypeName,
                                    Batch = y.First().Batch,
                                    ExpDate = y.First().ExpDate,
                                    Units = y.Sum(z => z.Units)
                                }).ToList();
                                break;
                            case 2:
                                oCol0 = oCol0.Update(x => x.WarehOrd = 0).ToList();
                                break;
                        }
                        var SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                            ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                        switch (objRep.Orders)
                        {
                            case 1:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                                    ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                break;
                            case 2:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                                    ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                break;
                            case 3:
                                SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                                    ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                break;
                        }
                        Reports.Stock.dsRepStocks.dtStockExpsProDataTable dt0 = new Reports.Stock.dsRepStocks.dtStockExpsProDataTable();
                        foreach (EdlDRO.rpStockExpPro oEnt in SortedList0)
                        {
                            string Grupo = "";
                            switch (objRep.Orders)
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
                            string Detalle = oEnt.StockName.Trim();
                            if (objRep.Detail == 1)
                            {
                                Detalle += " " + oEnt.WarehName;
                            }
                            dt0.AdddtStockExpsProRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                oEnt.ProductName, oEnt.Detail, oEnt.Batch, oEnt.ExpDate, oEnt.StockName,
                                oEnt.WarehName, oEnt.Units, Grupo, Detalle);
                        }
                        if (objRep.Detail == 2)
                            FormRep.BuildReport(new Reports.Stock.rpStockExpWhPro(), dt0, oCF);
                        else
                            FormRep.BuildReport(new Reports.Stock.rpStockExpWgPro(), dt0, oCF);
                        break;
                    #endregion
                    case 1:
                        #region StockExpSer
                        List<EdlDRO.rpStockExpSer> oCol1 = oBiz.RepStockExpsSer(objRep.DateIni, objRep.DateEnd,
                            objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID, objRep.PTypeID,
                            objRep.CTempID, objRep.GroupID, objRep.ProductID, Wpf256.bcApplication._UserLog);
                        var SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                            ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                            ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                        switch (objRep.Orders)
                        {
                            case 1:
                                SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                                    ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                                    ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                                break;
                            case 2:
                                SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                                    ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                                    ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                                break;
                            case 3:
                                SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehOrd).
                                    ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).
                                    ThenBy(x => x.ExpDate).ThenBy(x => x.TraceCode);
                                break;
                        }
                        Reports.Stock.dsRepStocks.dtStockExpsSerDataTable dt1 = new Reports.Stock.dsRepStocks.dtStockExpsSerDataTable();
                        foreach (EdlDRO.rpStockExpSer oEnt in SortedList1)
                        {
                            string Grupo = "";
                            switch (objRep.Orders)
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
                            string Detalle = oEnt.StockName.Trim();
                            if (objRep.Detail == 1)
                            {
                                Detalle += " " + oEnt.WarehName;
                            }
                            dt1.AdddtStockExpsSerRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5) + " " +
                                oEnt.ProductName.Trim() + " " + oEnt.Detail.Trim() + " " + oEnt.CTempLet,
                                oEnt.Batch, oEnt.ExpDate, oEnt.TraceCode, oEnt.TraceGS1, oEnt.LabelCode,
                                oEnt.StockName, oEnt.WarehName, oEnt.Units, Grupo, Detalle);
                        }
                        if (objRep.Detail == 2)
                            FormRep.BuildReport(new Reports.Stock.rpStockExpWhSer(), dt1, oCF);
                        else
                            FormRep.BuildReport(new Reports.Stock.rpStockExpWgSer(), dt1, oCF);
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