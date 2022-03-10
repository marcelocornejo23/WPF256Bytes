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
    public partial class cnRepsStockProducts : Wpf256.cnReps
    {
        EdlDRO.rfStockProduct objRep;
        public cnRepsStockProducts()
        {
            EdlDRO.rfStockProduct def = new EdlDRO.rfStockProduct();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.rfStockProduct();
            ReportTypes.Add(new Edl256.edReportType { Name = "UNIDADES EN STOCK" });
            ReportTypes.Add(new Edl256.edReportType { Name = "TRAZABILIDAD POR PRODUCTO" });
            ReportTypes.Add(new Edl256.edReportType { Name = "STOCK VALORIZADO", VerticalOrientation = false, UserLevelID = 1 });
            ReportTypes.Add(new Edl256.edReportType { Name = "UNIDADES EN STOCK HISTORICO", UserLevelID = 1 });
            ReportTypes.Add(new Edl256.edReportType { Name = "STOCK VALORIZADO HISTORICO", VerticalOrientation = false, UserLevelID = 1 });
            ReportDetail = "STOCK,DEPOSITOS";
            ReportSTypes = "PRODUCTOS,VENCIMIENTOS,LOTES";
            ReportOrders = "LABORATORIO,DROGA,TIPO DE PRODUCTO,TEMPERATURA";
            ReportFilter = "PRODUCTOS CON STOCK,TODOS LOS PRODUCTOS";
            InitializeComponent();
            objRep = (EdlDRO.rfStockProduct)_oEntContext;
        }

        #region SelReport
        public override void SelReport(Wpf256.ucReps FormRep)
        {
            try
            {
                OrdersEnabled = true;
                DetailEnabled = true;
                STypesEnabled = objRep.Report == 0 || objRep.Report == 3 ? true : false;
                FilterEnabled = true;
                switch (objRep.Report)
                {
                    case 0:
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
                        DetailEnabled = false;
                        FilterEnabled = false;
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
                    case 2:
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
                    default:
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
                        LaboratoryID.IsEnabled = true;
                        DrugID.IsEnabled = true;
                        PTypeID.IsEnabled = true;
                        CTempID.IsEnabled = true;
                        GroupID.IsEnabled = true;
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
                BrlDRO.brStockProducts oBiz = new BrlDRO.brStockProducts();
                switch (objRep.Report)
                {
                    case 1:
                        #region StockMovPro
                        List<EdlDRO.rpStockMovPro> oCol10 = oBiz.RepStockMovProdB(objRep.ProductID, 
                            objRep.BatchID, objRep.StockID, objRep.DateIni, objRep.DateEnd,
                            Wpf256.bcApplication._UserLog);
                        var SortedList10 = oCol10.OrderBy(x => x.StockID).ThenBy(x => x.UpdDate);

                        Reports.Stock.dsRepStocks.dtStockProductsMovDataTable dt10 = new Reports.Stock.dsRepStocks.dtStockProductsMovDataTable();
                        foreach (EdlDRO.rpStockMovPro oEnt in SortedList10)
                        {
                            dt10.AdddtStockProductsMovRow(oEnt.UpdDate,oEnt.Doc,
                                Wpf256.BaseHelper.StrZero(oEnt.DocID, 8),
                                Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                oEnt.ProductName, oEnt.Detail, oEnt.BatchName, oEnt.ExpDate,
                                oEnt.StockName, oEnt.WarehName, oEnt.Document,
                                Wpf256.BaseHelper.StrZero(oEnt.EntityID, 5), oEnt.EntityName,
                                Wpf256.BaseHelper.StrZero(oEnt.AgentID, 5), oEnt.AgentName,
                                oEnt.UpdUser);
                        }
                        //FormRep.BuildReport(new Reports.Stock.rpStockMovProB(), dt10, oCF);
                        break;
                        #endregion
                    case 0:
                    case 3:
                        switch(objRep.STypes)
                        {
                            case 0:
                                #region StockUniPro
                                List<EdlDRO.rpStockUniPro> oCol0 = oBiz.RepStocksUniWPro(objRep.Report, objRep.Detail, objRep.Filter,
                                    objRep.ProductID, objRep.BatchID, objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID,
                                    objRep.PTypeID, objRep.CTempID, objRep.GroupID, objRep.DateIni, objRep.DateEnd,
                                    Wpf256.bcApplication._UserLog);
                                var SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                switch (objRep.Orders)
                                {
                                    case 1:
                                        SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                        break;
                                    case 2:
                                        SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                        break;
                                    case 3:
                                        SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                        break;
                                }
                                Reports.Stock.dsRepStocks.dtStockUniProDataTable dt0 = new Reports.Stock.dsRepStocks.dtStockUniProDataTable();
                                foreach (EdlDRO.rpStockUniPro oEnt in SortedList0)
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
                                    dt0.AdddtStockUniProRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                        oEnt.ProductName, oEnt.Detail, oEnt.StockName,
                                        oEnt.WarehName, oEnt.Units, Grupo, Detalle);
                                }
                                if (objRep.Detail == 0)
                                    FormRep.BuildReport(new Reports.Stock.rpStockUniWgPro(), dt0, oCF);
                                else
                                    FormRep.BuildReport(new Reports.Stock.rpStockUniWhPro(), dt0, oCF);
                                break;
                            #endregion
                            case 1:
                                #region StockUniExp
                                List<EdlDRO.rpStockUniExp> oCol1 = oBiz.RepStocksUniWExp(objRep.Report, objRep.Detail, objRep.Filter,
                                    objRep.ProductID, objRep.BatchID, objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID,
                                    objRep.PTypeID, objRep.CTempID, objRep.GroupID, objRep.DateIni, objRep.DateEnd,
                                    Wpf256.bcApplication._UserLog);
                                var SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x=>x.ExpDate);
                                switch (objRep.Orders)
                                {
                                    case 1:
                                        SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 2:
                                        SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 3:
                                        SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                }
                                Reports.Stock.dsRepStocks.dtStockUniExpDataTable dt1 = new Reports.Stock.dsRepStocks.dtStockUniExpDataTable();
                                foreach (EdlDRO.rpStockUniExp oEnt in SortedList1)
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
                                    dt1.AdddtStockUniExpRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                        oEnt.ProductName, oEnt.Detail, oEnt.ExpDate, oEnt.StockName,
                                        oEnt.WarehName, oEnt.Units, Grupo, Detalle);
                                }
                                if (objRep.Detail == 0)
                                    FormRep.BuildReport(new Reports.Stock.rpStockUniWgExp(), dt1, oCF);
                                else
                                    FormRep.BuildReport(new Reports.Stock.rpStockUniWhExp(), dt1, oCF);
                                break;
                            #endregion
                            case 2:
                                #region StockUniBat
                                List<EdlDRO.rpStockUniBat> oCol2 = oBiz.RepStocksUniWBat(objRep.Report, objRep.Detail, objRep.Filter,
                                    objRep.ProductID, objRep.BatchID, objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID,
                                    objRep.PTypeID, objRep.CTempID, objRep.GroupID, objRep.DateIni, objRep.DateEnd,
                                    Wpf256.bcApplication._UserLog);
                                var SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                switch (objRep.Orders)
                                {
                                    case 1:
                                        SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 2:
                                        SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 3:
                                        SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                }
                                Reports.Stock.dsRepStocks.dtStockUniBatDataTable dt2 = new Reports.Stock.dsRepStocks.dtStockUniBatDataTable();
                                foreach (EdlDRO.rpStockUniBat oEnt in SortedList2)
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
                                    dt2.AdddtStockUniBatRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                        oEnt.ProductName, oEnt.Detail, oEnt.BatchName, oEnt.ExpDate, oEnt.StockName,
                                        oEnt.WarehName, oEnt.Units, Grupo, Detalle);
                                }
                                if (objRep.Detail == 0)
                                    FormRep.BuildReport(new Reports.Stock.rpStockUniWgBat(), dt2, oCF);
                                else
                                    FormRep.BuildReport(new Reports.Stock.rpStockUniWhBat(), dt2, oCF);
                                break;
                                #endregion
                        }
                        break;
                    case 2:
                    case 5:
                        switch (objRep.STypes)
                        {
                            case 0:
                                #region StockValPro
                                List<EdlDRO.rpStockValPro> oCol0 = oBiz.RepStocksValWPro(objRep.Report, objRep.Detail, objRep.Filter,
                                    objRep.ProductID, objRep.BatchID, objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID,
                                    objRep.PTypeID, objRep.CTempID, objRep.GroupID, objRep.DateIni, objRep.DateEnd,
                                    Wpf256.bcApplication._UserLog);
                                var SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                switch (objRep.Orders)
                                {
                                    case 1:
                                        SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                        break;
                                    case 2:
                                        SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                        break;
                                    case 3:
                                        SortedList0 = oCol0.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail);
                                        break;
                                }
                                Reports.Stock.dsRepStocks.dtStockValProDataTable dt0 = new Reports.Stock.dsRepStocks.dtStockValProDataTable();
                                foreach (EdlDRO.rpStockValPro oEnt in SortedList0)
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
                                    dt0.AdddtStockValProRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                        oEnt.ProductName, oEnt.Detail, oEnt.StockName, oEnt.WarehName, oEnt.Units, 
                                        oEnt.PPrice, oEnt.UPrice, oEnt.DPrice, oEnt.LastCost, oEnt.AverageCost,
                                        oEnt.TotUPrice, oEnt.TotDPrice, oEnt.TotLastCost, oEnt.TotAverageCost,
                                        Grupo, Detalle);
                                }
                                //if(objRep.Detail==0)
                                    FormRep.BuildReport(new Reports.Stock.rpStockValWgPro(), dt0, oCF);
                                //else
                                //    FormRep.BuildReport(new Reports.Stock.rpStockValWhPro(), dt, oCF);
                                break;
                            #endregion
                            case 1:
                                #region StockValExp
                                List<EdlDRO.rpStockValExp> oCol1 = oBiz.RepStocksValWExp(objRep.Report, objRep.Detail, objRep.Filter,
                                    objRep.ProductID, objRep.BatchID, objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID,
                                    objRep.PTypeID, objRep.CTempID, objRep.GroupID, objRep.DateIni, objRep.DateEnd,
                                    Wpf256.bcApplication._UserLog);
                                var SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                switch (objRep.Orders)
                                {
                                    case 1:
                                        SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 2:
                                        SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 3:
                                        SortedList1 = oCol1.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                }
                                Reports.Stock.dsRepStocks.dtStockValExpDataTable dt1 = new Reports.Stock.dsRepStocks.dtStockValExpDataTable();
                                foreach (EdlDRO.rpStockValExp oEnt in SortedList1)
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
                                    dt1.AdddtStockValExpRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                        oEnt.ProductName, oEnt.Detail, oEnt.ExpDate, oEnt.StockName, 
                                        oEnt.WarehName, oEnt.Units,
                                        oEnt.PPrice, oEnt.UPrice, oEnt.DPrice, oEnt.LastCost, oEnt.AverageCost,
                                        oEnt.TotUPrice, oEnt.TotDPrice, oEnt.TotLastCost, oEnt.TotAverageCost,
                                        Grupo, Detalle);
                                }
                                //if(objRep.Detail==0)
                                //    FormRep.BuildReport(new Reports.Stock.rpStockValWgExp(), dt, oCF);
                                //else
                                //    FormRep.BuildReport(new Reports.Stock.rpStockValWhExp(), dt, oCF);
                                break;
                            #endregion
                            case 2:
                                #region StockValBat
                                List<EdlDRO.rpStockValBat> oCol2 = oBiz.RepStocksValWBat(objRep.Report, objRep.Detail, objRep.Filter,
                                    objRep.ProductID, objRep.BatchID, objRep.StockID, objRep.WarehID, objRep.LaboratoryID, objRep.DrugID,
                                    objRep.PTypeID, objRep.CTempID, objRep.GroupID, objRep.DateIni, objRep.DateEnd,
                                    Wpf256.bcApplication._UserLog);
                                var SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                    ThenBy(x => x.LaboratoryName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                switch (objRep.Orders)
                                {
                                    case 1:
                                        SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.DrugName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 2:
                                        SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.PTypeName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                    case 3:
                                        SortedList2 = oCol2.OrderBy(x => x.StockID).ThenBy(x => x.WarehID).
                                            ThenBy(x => x.CTempName).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ThenBy(x => x.ExpDate);
                                        break;
                                }
                                Reports.Stock.dsRepStocks.dtStockValBatDataTable dt2 = new Reports.Stock.dsRepStocks.dtStockValBatDataTable();
                                foreach (EdlDRO.rpStockValBat oEnt in SortedList2)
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
                                    dt2.AdddtStockValBatRow(Wpf256.BaseHelper.StrZero(oEnt.ProductID, 5),
                                        oEnt.ProductName, oEnt.Detail, oEnt.BatchName, oEnt.ExpDate, oEnt.StockName,
                                        oEnt.WarehName, oEnt.Units,
                                        oEnt.PPrice, oEnt.UPrice, oEnt.DPrice, oEnt.LastCost, oEnt.AverageCost,
                                        oEnt.TotUPrice, oEnt.TotDPrice, oEnt.TotLastCost, oEnt.TotAverageCost,
                                        Grupo, Detalle);
                                }
                                //if(objRep.Detail==0)
                                //    FormRep.BuildReport(new Reports.Stock.rpStockValWgBat(), dt, oCF);
                                //else
                                //    FormRep.BuildReport(new Reports.Stock.rpStockValWhBat(), dt, oCF);
                                break;
                                #endregion
                        }
                        break;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ProductID_ValueChanged
        private void ProductID_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            BatchID.UpdList(objRep.ProductID);
        }
        #endregion

        public override void Debug()
        {

        }
    }
}