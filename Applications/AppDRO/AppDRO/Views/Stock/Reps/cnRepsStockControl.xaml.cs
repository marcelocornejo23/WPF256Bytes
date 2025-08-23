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
    public partial class cnRepsStockControl : Wpf256.cnReps
    {
        EdlDRO.rpStockControl objRep;
        public cnRepsStockControl()
        {
            EdlDRO.rpStockControl def = new EdlDRO.rpStockControl();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rpStockControl();
            ReportTypes.Add(new Edl256.edReportType { Name = "TODOS LOS CONTROLES" });
            ReportTypes.Add(new Edl256.edReportType { Name = "CONTROLES CON INCIDENCIAS" });
            InitializeComponent();
            objRep = (EdlDRO.rpStockControl)_oEntContext;
            objRep.WarehID = 5;
            objRep.StockID = 1;
        }

        #region SetReport
        public override async Task SetReport(Wpf256.ucReps FormRep, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            BrlDRO.brDocsStockControl oBiz = new BrlDRO.brDocsStockControl();
            List<EdlDRO.enStockControl> oCol = await oBiz.Report(objRep.Report, objRep.StockID, objRep.WarehID, 
                    objRep.CTempID, objRep.ProductID, objRep.LaboratoryID, objRep.DateIni, objRep.DateEnd,
            Wpf256.bcApplication._UserLog, token);
            var SortedList = oCol.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).ThenBy(x => x.LaboratoryName).
                    ThenBy(x => x.LaboratoryID).ThenBy(x => x.DocDate).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
            Reports.Stock.dsRepStocks.dtStockControlDataTable dt = new Reports.Stock.dsRepStocks.dtStockControlDataTable();
            foreach (EdlDRO.enStockControl oEnt in SortedList)
            {
                dt.AdddtStockControlRow(oEnt.DocDate, Wpf256.BaseHelper.StrZero(oEnt.DocID, 8),
                    oEnt.StockName, oEnt.WarehName,
                    oEnt.LaboratoryID, oEnt.LaboratoryName,
                    Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                    oEnt.ProductName.Trim() + " " + oEnt.Detail, oEnt.CTempName,
                    oEnt.QtySer, oEnt.QtyInc, oEnt.QtyLos, oEnt.QtyCon, oEnt.QtyTot,
                    oEnt.CreUser, Wpf256.BaseHelper.StrZero(oEnt.StockID, 2) + Wpf256.BaseHelper.StrZero(oEnt.WarehID, 2));
            }
            FormRep.BuildReport(new Reports.Stock.rpStockControl(), dt, oCF);
        }
        #endregion

        public override void Debug()
        {

        }
    }
}