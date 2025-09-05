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
    public partial class cnRepsSttSProducts : Wpf256.cnReps
    {
        public cnRepsSttSProducts()
        {
            EdlDRO.Estadisticas.rfSProducts def = new EdlDRO.Estadisticas.rfSProducts();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Estadisticas.rfSProducts();
            ReportTypes.Add(new Edl256.edReportType { Name = "RESUMEN", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "MENSUAL", VerticalOrientation = false });
            ReportTypes.Add(new Edl256.edReportType { Name = "SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "DIARIO SEMANAL", VerticalOrientation = true });
            ReportTypes.Add(new Edl256.edReportType { Name = "DIARIO MENSUAL", VerticalOrientation = false });
            SubRepTypes.Add(new Edl256.edReportType { Name = "UNIDADES" });
            SubRepTypes.Add(new Edl256.edReportType { Name = "VENTAS", UserLevelID = 1 });
            SubRepTypes.Add(new Edl256.edReportType { Name = "RENTABILIDAD", UserLevelID = 1 });
            SubRepTypes.Add(new Edl256.edReportType { Name = "UTILIDAD", UserLevelID = 1 });
            ReportOrders = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,TIPO DE COMERCIALIZACION,CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            ReportOrdSub = "VALOR,ALFABETICAMENTE";
            ReportGroups = "PRODUCTO,LABORATORIO,DROGA,TIPO DE PRODUCTO,TIPO DE COMERCIALIZACION,CLIENTE,TIPO DE VENTA,VENDEDOR,TIPO DE CLIENTE,PROVINCIA";
            InitializeComponent();
        }

        #region SetReport
        public override async Task SetReport(Wpf256.ucReps FormRep, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            EdlDRO.Estadisticas.rfSProducts obj = (EdlDRO.Estadisticas.rfSProducts)_oEntContext;
            BrlDRO.Estadisticas.brRepSProducts oBiz = new BrlDRO.Estadisticas.brRepSProducts();
            int decimals = obj.STypes == 0 ? 0 : 2;
            switch (obj.Report)
            {
                case 0:
                    #region RepSttSum
                    if (obj.IsParamsChanged)
                    {
                        obj.SttSum = await oBiz.RepSttSum(obj.Report, obj.STypes,
                            obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupCustID, obj.CustTypeID, obj.ProvinceID,
                            obj.ProductID, obj.LaboratoryID, obj.DrugID,
                            obj.PTypeID, obj.HTypeID, obj.GroupProdID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog, token);
                    }
                    List<EdlERP.Estadisticas.rpSttSum> oCol0 = new List<EdlERP.Estadisticas.rpSttSum>();
                    switch (obj.Groups)
                    {
                        case 0:
                            #region PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = "",
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TVTAS = y.Sum(z => z.TVTAS),
                                                TCOST = y.Sum(z => z.TCOST),
                                                TRENT = y.Sum(z => z.TRENT),
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = "",
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TOT)
                                            }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().LaboratoryName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().DrugName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().PTypeName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().HTypeName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustomerName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustomerName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().InvTypeName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().SPersonName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustTypeName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.ProductID, x.ProductName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().ProvinceName,
                                                EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                                EntityName = y.First().ProductName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 1:
                            #region LABORATORIOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = "",
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = "",
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TOT)
                                            }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().DrugName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().PTypeName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().HTypeName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustomerName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().InvTypeName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().SPersonName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustTypeName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.LaboratoryName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().ProvinceName,
                                                EntityName = y.First().LaboratoryName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().LaboratoryName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 2:
                            #region DROGAS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = "",
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().LaboratoryName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().PTypeName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().HTypeName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustomerName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().InvTypeName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().SPersonName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustTypeName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.DrugName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().ProvinceName,
                                                EntityName = y.First().DrugName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().DrugName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 3:
                            #region TIPOS DE PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = "",
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().LaboratoryName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().DrugName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().HTypeName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustomerName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().InvTypeName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().SPersonName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustTypeName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.PTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().ProvinceName,
                                                EntityName = y.First().PTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().PTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 4:
                            #region TIPOS DE COMERCIALIZACION
                            switch (obj.Orders)
                            {
                                case 0:
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = "",
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().LaboratoryName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().DrugName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().PTypeName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustomerName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().InvTypeName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().SPersonName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().CustTypeName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.HTypeName })
                                            .Select(y => new EdlERP.Estadisticas.rpSttSum
                                            {
                                                ParentName = y.First().ProvinceName,
                                                EntityName = y.First().HTypeName,
                                                TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().HTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 5:
                            #region CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProductName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                            }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProductName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 6:
                            #region TIPOS DE VENTAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().InvTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 7:
                            #region VENDEDORES
                            switch (obj.Orders)
                            {
                                case 0:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().ProductName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                        }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().LaboratoryName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().DrugName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().PTypeName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().HTypeName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().CustomerName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustomerName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = "",
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().InvTypeName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().CustTypeName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.SPersonName })
                                         .Select(y => new EdlERP.Estadisticas.rpSttSum
                                         {
                                             ParentName = y.First().ProvinceName,
                                             EntityName = y.First().SPersonName,
                                             TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().SPersonName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 8:
                            #region TIPOS DE CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().ProductName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                         }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().LaboratoryName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().DrugName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().PTypeName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().HTypeName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = "",
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().InvTypeName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().SPersonName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.CustTypeName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().ProvinceName,
                                              EntityName = y.First().CustTypeName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().CustTypeName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 9:
                            #region PROVINCIAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().ProductName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProductName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 1:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().LaboratoryName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.LaboratoryName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 2:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().DrugName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.DrugName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 3:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().PTypeName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.PTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 4:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().HTypeName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.HTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 5:
                                case 9:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = "",
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = "",
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 6:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().InvTypeName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.InvTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 7:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().SPersonName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.SPersonName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                                case 8:
                                    if (obj.STypes == 3)
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.ProvinceName })
                                          .Select(y => new EdlERP.Estadisticas.rpSttSum
                                          {
                                              ParentName = y.First().CustTypeName,
                                              EntityName = y.First().ProvinceName,
                                              TOT = y.Sum(z => z.TCOST) == 0 ? 0 :
                                                    Math.Round(100 * y.Sum(z => z.TRENT) / y.Sum(z => z.TCOST), 2)
                                          }).ToList();
                                    else
                                        oCol0 = obj.SttSum.GroupBy(x => new { x.CustTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttSum
                                        {
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().ProvinceName,
                                            TOT = y.Sum(z => z.TOT)
                                        }).ToList();
                                    break;
                            }
                            break;
                            #endregion
                    }
                    var SortedList0 = new List<EdlERP.Estadisticas.rpSttSum>();
                    if (obj.OrdSub == 0)
                        SortedList0 = oCol0.OrderBy(x => x.ParentName).ThenByDescending(x => x.TOT).ToList();
                    else
                        SortedList0 = oCol0.OrderBy(x => x.ParentName).ThenBy(x => x.EntityName).ToList();
                    AppERP.Reports.Estadisticas.dsRepPeriod.SummaryDataTable dt0 = new AppERP.Reports.Estadisticas.dsRepPeriod.SummaryDataTable();
                    foreach (EdlERP.Estadisticas.rpSttSum item in SortedList0.Where(x => x.TOT != 0))
                    {
                        dt0.AddSummaryRow(item.ParentID, item.ParentName, item.EntityID,
                            item.EntityID != "" ? item.EntityID + " " + item.EntityName : item.EntityName,
                            item.EntityDet, item.TOT, decimals);
                    }
                    oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                    FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttSum(), dt0, oCF);
                    break;
                #endregion
                case 1:
                    #region RepSttMen
                    if (obj.IsParamsChanged)
                    {
                        obj.SttMen = await oBiz.RepSttMen(obj.Report, obj.STypes,
                            obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupCustID, obj.CustTypeID, obj.ProvinceID,
                            obj.ProductID, obj.LaboratoryID, obj.DrugID,
                            obj.PTypeID, obj.HTypeID, obj.GroupProdID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog, token);
                    }
                    List<EdlERP.Estadisticas.rpSttMen> oCol1 = new List<EdlERP.Estadisticas.rpSttMen>();
                    switch (obj.Groups)
                    {
                        case 0:
                            #region PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustomerName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustomerName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 1:
                            #region LABORATORIOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustomerName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().LaboratoryName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 2:
                            #region DROGAS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustomerName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().DrugName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 3:
                            #region TIPOS DE PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustomerName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().PTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 4:
                            #region TIPOS DE COMERCIALIZACION
                            switch (obj.Orders)
                            {
                                case 0:
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustomerName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().HTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 5:
                            #region CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProductName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProductName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 6:
                            #region TIPOS DE VENTAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProductName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().InvTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 7:
                            #region VENDEDORES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProductName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().SPersonName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 8:
                            #region TIPOS DE CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProductName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().CustTypeName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 9:
                            #region PROVINCIAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProductName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.LaboratoryName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.DrugName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.PTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.HTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 5:
                                case 9:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = "",
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.InvTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.SPersonName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol1 = obj.SttMen.GroupBy(x => new { x.YeaNum, x.CustTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttMen
                                        {
                                            YeaNum = y.First().YeaNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().ProvinceName,
                                            ENE = y.Sum(z => z.ENE),
                                            FEB = y.Sum(z => z.FEB),
                                            MAR = y.Sum(z => z.MAR),
                                            ABR = y.Sum(z => z.ABR),
                                            MAY = y.Sum(z => z.MAY),
                                            JUN = y.Sum(z => z.JUN),
                                            JUL = y.Sum(z => z.JUL),
                                            AGO = y.Sum(z => z.AGO),
                                            SEP = y.Sum(z => z.SEP),
                                            OCT = y.Sum(z => z.OCT),
                                            NOV = y.Sum(z => z.NOV),
                                            DIC = y.Sum(z => z.DIC)
                                        }).ToList();
                                    break;
                            }
                            break;
                            #endregion
                    }
                    var SortedList1 = new List<EdlERP.Estadisticas.rpSttMen>();
                    if (obj.OrdSub == 0)
                        SortedList1 = oCol1.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenByDescending(x => x.TOT).ToList();
                    else
                        SortedList1 = oCol1.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenBy(x => x.EntityName).ToList();
                    AppERP.Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable dt1 = new AppERP.Reports.Estadisticas.dsRepPeriod.dtMonthlyDataTable();
                    foreach (EdlERP.Estadisticas.rpSttMen item in SortedList1.Where(x => x.TOT != 0))
                    {
                        dt1.AdddtMonthlyRow(item.PeriodOrd + item.ParentName, item.ParentName,
                            item.EntityID != "" ? item.EntityID + " " + item.EntityName : item.EntityName,
                            item.EntityDet, item.PeriodNom,
                            item.ENE, item.FEB, item.MAR, item.ABR, item.MAY, item.JUN,
                            item.JUL, item.AGO, item.SEP, item.OCT, item.NOV, item.DIC,
                            item.TOT, decimals);
                    }
                    oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                    FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttMen(), dt1, oCF);
                    break;
                #endregion
                case 2:
                    #region RepSttWek
                    if (obj.IsParamsChanged)
                    {
                        obj.SttWek = await oBiz.RepSttWek(obj.Report, obj.STypes,
                            obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupCustID, obj.CustTypeID, obj.ProvinceID,
                            obj.ProductID, obj.LaboratoryID, obj.DrugID,
                            obj.PTypeID, obj.HTypeID, obj.GroupProdID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog, token);
                    }
                    List<EdlERP.Estadisticas.rpSttWek> oCol2 = new List<EdlERP.Estadisticas.rpSttWek>();
                    switch (obj.Groups)
                    {
                        case 0:
                            #region PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 1:
                            #region LABORATORIOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().LaboratoryName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 2:
                            #region DROGAS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().DrugName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 3:
                            #region TIPOS DE PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().PTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 4:
                            #region TIPOS DE COMERCIALIZACION
                            switch (obj.Orders)
                            {
                                case 0:
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().HTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 5:
                            #region CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 6:
                            #region TIPOS DE VENTAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().InvTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 7:
                            #region VENDEDORES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().SPersonName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 8:
                            #region TIPOS DE CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().CustTypeName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 9:
                            #region PROVINCIAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 5:
                                case 9:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol2 = obj.SttWek.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWek
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().ProvinceName,
                                            S01 = y.Sum(z => z.S01),
                                            S02 = y.Sum(z => z.S02),
                                            S03 = y.Sum(z => z.S03),
                                            S04 = y.Sum(z => z.S04),
                                            S05 = y.Sum(z => z.S05)
                                        }).ToList();
                                    break;
                            }
                            break;
                            #endregion
                    }
                    var SortedList2 = new List<EdlERP.Estadisticas.rpSttWek>();
                    if (obj.OrdSub == 0)
                        SortedList2 = oCol2.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenByDescending(x => x.TOT).ToList();
                    else
                        SortedList2 = oCol2.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenBy(x => x.EntityName).ToList();
                    AppERP.Reports.Estadisticas.dsRepPeriod.dtWeekDataTable dt2 = new AppERP.Reports.Estadisticas.dsRepPeriod.dtWeekDataTable();
                    foreach (EdlERP.Estadisticas.rpSttWek item in SortedList2.Where(x => x.TOT != 0))
                    {
                        dt2.AdddtWeekRow(item.PeriodOrd + item.ParentName, item.ParentName,
                            item.EntityID != "" ? item.EntityID + " " + item.EntityName : item.EntityName,
                            item.EntityDet, item.PeriodNom,
                            item.S01, item.S02, item.S03, item.S04, item.S05, item.TOT, decimals);
                    }
                    oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                    FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttWek(), dt2, oCF);
                    break;
                #endregion
                case 3:
                    #region RepSttWed
                    if (obj.IsParamsChanged)
                    {
                        obj.SttWed = await oBiz.RepSttWed(obj.Report, obj.STypes,
                            obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupCustID, obj.CustTypeID, obj.ProvinceID,
                            obj.ProductID, obj.LaboratoryID, obj.DrugID,
                            obj.PTypeID, obj.HTypeID, obj.GroupProdID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog, token);
                    }
                    List<EdlERP.Estadisticas.rpSttWed> oCol3 = new List<EdlERP.Estadisticas.rpSttWed>();
                    switch (obj.Groups)
                    {
                        case 0:
                            #region PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustomerName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustomerName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 1:
                            #region LABORATORIOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustomerName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().LaboratoryName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 2:
                            #region DROGAS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustomerName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().DrugName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 3:
                            #region TIPOS DE PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustomerName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().PTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 4:
                            #region TIPOS DE COMERCIALIZACION
                            switch (obj.Orders)
                            {
                                case 0:
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustomerName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().HTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 5:
                            #region CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProductName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProductName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 6:
                            #region TIPOS DE VENTAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProductName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().InvTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 7:
                            #region VENDEDORES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProductName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().SPersonName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 8:
                            #region TIPOS DE CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProductName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().CustTypeName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 9:
                            #region PROVINCIAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProductName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.LaboratoryName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.DrugName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.PTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.HTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 5:
                                case 9:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = "",
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.InvTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.SPersonName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol3 = obj.SttWed.GroupBy(x => new { x.YeaNum, x.MesNum, x.SemNum, x.CustTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttWed
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            SemNum = y.First().SemNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().ProvinceName,
                                            LUN = y.Sum(z => z.LUN),
                                            MAR = y.Sum(z => z.MAR),
                                            MIE = y.Sum(z => z.MIE),
                                            JUE = y.Sum(z => z.JUE),
                                            VIE = y.Sum(z => z.VIE),
                                            SAB = y.Sum(z => z.SAB)
                                        }).ToList();
                                    break;
                            }
                            break;
                            #endregion
                    }
                    var SortedList3 = new List<EdlERP.Estadisticas.rpSttWed>();
                    if (obj.OrdSub == 0)
                        SortedList3 = oCol3.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenByDescending(x => x.TOT).ToList();
                    else
                        SortedList3 = oCol3.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenBy(x => x.EntityName).ToList();
                    AppERP.Reports.Estadisticas.dsRepPeriod.dtWeedDataTable dt3 = new AppERP.Reports.Estadisticas.dsRepPeriod.dtWeedDataTable();
                    foreach (EdlERP.Estadisticas.rpSttWed item in SortedList3.Where(x => x.TOT != 0))
                    {
                        dt3.AdddtWeedRow(item.PeriodOrd + item.ParentName, item.ParentName,
                            item.EntityID != "" ? item.EntityID + " " + item.EntityName : item.EntityName,
                            item.EntityDet, item.PeriodNom,
                            item.LUN, item.MAR, item.MIE, item.JUE, item.VIE, item.SAB, item.TOT, decimals);
                    }
                    oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                    FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttWed(), dt3, oCF);
                    break;
                #endregion
                case 4:
                    #region RepSttDay
                    if (obj.IsParamsChanged)
                    {
                        obj.SttDay = await oBiz.RepSttDay(obj.Report, obj.STypes,
                            obj.CustomerID, obj.InvTypeID, obj.SPersonID,
                            obj.GroupCustID, obj.CustTypeID, obj.ProvinceID,
                            obj.ProductID, obj.LaboratoryID, obj.DrugID,
                            obj.PTypeID, obj.HTypeID, obj.GroupProdID,
                            obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog, token);
                    }
                    List<EdlERP.Estadisticas.rpSttDay> oCol4 = new List<EdlERP.Estadisticas.rpSttDay>();
                    switch (obj.Groups)
                    {
                        case 0:
                            #region PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.ProductID, x.ProductName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().ProductID, 5),
                                            EntityName = y.First().ProductName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 1:
                            #region LABORATORIOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.LaboratoryName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().LaboratoryName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 2:
                            #region DROGAS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.DrugName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().DrugName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 3:
                            #region TIPOS DE PRODUCTOS
                            switch (obj.Orders)
                            {
                                case 0:
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.PTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().PTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 4:
                            #region TIPOS DE COMERCIALIZACION
                            switch (obj.Orders)
                            {
                                case 0:
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustomerName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.HTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().HTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 5:
                            #region CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.CustomerID, x.CustomerName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityID = Edl256.Helper.StrZero(y.First().CustomerID, 5),
                                            EntityName = y.First().CustomerName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 6:
                            #region TIPOS DE VENTAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.InvTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().InvTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 7:
                            #region VENDEDORES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.SPersonName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().SPersonName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 8:
                            #region TIPOS DE CLIENTES
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName, x.CustTypeName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProvinceName,
                                            EntityName = y.First().CustTypeName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                        #endregion
                        case 9:
                            #region PROVINCIAS
                            switch (obj.Orders)
                            {
                                case 0:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProductName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().ProductName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 1:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.LaboratoryName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().LaboratoryName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 2:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.DrugName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().DrugName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 3:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.PTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().PTypeName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 4:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.HTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().HTypeName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 5:
                                case 9:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = "",
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 6:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.InvTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().InvTypeName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 7:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.SPersonName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().SPersonName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                                case 8:
                                    oCol4 = obj.SttDay.GroupBy(x => new { x.YeaNum, x.MesNum, x.CustTypeName, x.ProvinceName })
                                        .Select(y => new EdlERP.Estadisticas.rpSttDay
                                        {
                                            YeaNum = y.First().YeaNum,
                                            MesNum = y.First().MesNum,
                                            ParentName = y.First().CustTypeName,
                                            EntityName = y.First().ProvinceName,
                                            D01 = y.Sum(z => z.D01),
                                            D02 = y.Sum(z => z.D02),
                                            D03 = y.Sum(z => z.D03),
                                            D04 = y.Sum(z => z.D04),
                                            D05 = y.Sum(z => z.D05),
                                            D06 = y.Sum(z => z.D06),
                                            D07 = y.Sum(z => z.D07),
                                            D08 = y.Sum(z => z.D08),
                                            D09 = y.Sum(z => z.D09),
                                            D10 = y.Sum(z => z.D10),
                                            D11 = y.Sum(z => z.D11),
                                            D12 = y.Sum(z => z.D12),
                                            D13 = y.Sum(z => z.D13),
                                            D14 = y.Sum(z => z.D14),
                                            D15 = y.Sum(z => z.D15),
                                            D16 = y.Sum(z => z.D16),
                                            D17 = y.Sum(z => z.D17),
                                            D18 = y.Sum(z => z.D18),
                                            D19 = y.Sum(z => z.D19),
                                            D20 = y.Sum(z => z.D20),
                                            D21 = y.Sum(z => z.D21),
                                            D22 = y.Sum(z => z.D22),
                                            D23 = y.Sum(z => z.D23),
                                            D24 = y.Sum(z => z.D24),
                                            D25 = y.Sum(z => z.D25),
                                            D26 = y.Sum(z => z.D26),
                                            D27 = y.Sum(z => z.D27),
                                            D28 = y.Sum(z => z.D28),
                                            D29 = y.Sum(z => z.D29),
                                            D30 = y.Sum(z => z.D30),
                                            D31 = y.Sum(z => z.D31)
                                        }).ToList();
                                    break;
                            }
                            break;
                            #endregion
                    }
                    var SortedList4 = new List<EdlERP.Estadisticas.rpSttDay>();
                    if (obj.OrdSub == 0)
                        SortedList4 = oCol4.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenByDescending(x => x.TOT).ToList();
                    else
                        SortedList4 = oCol4.OrderBy(x => x.PeriodOrd).ThenBy(x => x.ParentName).ThenBy(x => x.EntityName).ToList();
                    AppERP.Reports.Estadisticas.dsRepPeriod.dtDaysDataTable dt4 = new AppERP.Reports.Estadisticas.dsRepPeriod.dtDaysDataTable();
                    foreach (EdlERP.Estadisticas.rpSttDay item in SortedList4.Where(x => x.TOT != 0))
                    {
                        dt4.AdddtDaysRow(item.PeriodOrd + item.ParentName, item.ParentName,
                            item.EntityID != "" ? item.EntityID + " " + item.EntityName : item.EntityName,
                            item.EntityDet, item.PeriodNom,
                            item.D01, item.D02, item.D03, item.D04, item.D05, item.D06, item.D07, item.D08, item.D09, item.D10,
                            item.D11, item.D12, item.D13, item.D14, item.D15, item.D16, item.D17, item.D18, item.D19, item.D20,
                            item.D21, item.D22, item.D23, item.D24, item.D25, item.D26, item.D27, item.D28, item.D29, item.D30,
                            item.D31, item.TOT, decimals);
                    }
                    oCF.Add(new Edl256.dtColumnFormat { Caption = "Decimals", MaxLength = 0, Format = "X" });
                    FormRep.BuildReport(new AppERP.Reports.Estadisticas.rpSttDay(), dt4, oCF);
                    break;
                    #endregion
            }
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.Estadisticas.rfSProducts obj = (EdlDRO.Estadisticas.rfSProducts)_oEntContext;
        }
    }
}