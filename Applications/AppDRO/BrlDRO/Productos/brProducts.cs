using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlDRO
{
    public class brProducts
    {
        #region GetList
        public List<EdlDRO.enProduct> GetList(int LaboratoryID, string SearchText, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.daProducts oDal = new DalDRO.daProducts();
                DataTable dt = oDal.GetList(LaboratoryID, SearchText, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProduct oEntity = new EdlDRO.enProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.UnitName = dr["UnitName"].ToString().Trim();
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region RepData
        public async Task<List<EdlDRO.rpProduct>> RepData(int Filter, int LaboratoryID, int DrugID,
            int PTypeID, int CTempID, int GroupID, string UserLog, CancellationToken token)
        {
            List<EdlDRO.rpProduct> oEntities = new List<EdlDRO.rpProduct>();
            try
            {
                DalDRO.daProducts oDal = new DalDRO.daProducts();
                DataTable dt = await oDal.RepData(Filter, LaboratoryID, DrugID,
                    PTypeID, CTempID, GroupID, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.rpProduct oEntity = new EdlDRO.rpProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfabetaID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }

    public class brCrudProducts : Brl256.brINPC
    {
        public brCrudProducts()
        {
            _oDal = new DalDRO.daProducts();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                //DataTable dt = _oDal.GetData(Condition, UserLog, true, MaxRecordsUI);
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmProduct oEntity = new EdlDRO.cmProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.UnitName = dr["UnitName"].ToString().Trim();
                    oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.DisposicionID = Bdl256.fnHelper.ConvertToInt32(dr["DisposicionID"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBoolean(dr["SNTInf"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.PriceList = Bdl256.fnHelper.ConvertToBool(dr["PriceList"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Imported = Bdl256.fnHelper.ConvertToBool(dr["Imported"]);
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfabetaID"]);
                    oEntity.UpdUPrice = Bdl256.fnHelper.ConvertToBoolean(dr["UpdUPrice"]);
                    oEntity.UpdLPrice = Bdl256.fnHelper.ConvertToBoolean(dr["UpdLPrice"]);
                    oEntity.UpdBaseCost = Bdl256.fnHelper.ConvertToBoolean(dr["UpdBaseCost"]);
                    oEntity.UpdReplCost = Bdl256.fnHelper.ConvertToBoolean(dr["UpdReplCost"]);
                    oEntity.UpdReplCosN = Bdl256.fnHelper.ConvertToBoolean(dr["UpdReplCosN"]);
                    oEntity.AMethID = Bdl256.fnHelper.ConvertToInt32(dr["AMethID"]);
                    oEntity.AMethName = dr["AMethName"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
                    oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
                    oEntity.TClassName = dr["TClassName"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.UTypeName = dr["UTypeName"].ToString().Trim();
                    oEntity.ZTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ZTypeID"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.PriceUnq = Bdl256.fnHelper.ConvertToBool(dr["PriceUnq"]);
                    oEntity.UnitPack = Bdl256.fnHelper.ConvertToInt32(dr["UnitPack"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntity.PPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["PPriceDate"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oEntity.LPrice = Bdl256.fnHelper.ConvertToDecimal(dr["LPrice"]);
                    oEntity.LPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["LPriceDate"]);
                    oEntity.UPriceUser = dr["UPriceUser"].ToString().Trim();
                    oEntity.UPriceUpdID = Bdl256.fnHelper.ConvertToInt32(dr["UPriceUpdID"]);
                    oEntity.LastCost = Bdl256.fnHelper.ConvertToDecimal(dr["LastCost"]);
                    oEntity.LastCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["LastCostDate"]);
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.BaseCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["BaseCostDate"]);
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oEntity.ReplCostUser = dr["ReplCostUser"].ToString().Trim();
                    oEntity.ReplCostUpdID = Bdl256.fnHelper.ConvertToInt32(dr["ReplCostUpdID"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.PAdjCost = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PUtiCost = Bdl256.fnHelper.ConvertToDecimal(dr["PUtiCost"]);
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.PDiscDate = Bdl256.fnHelper.ConvertToDateTime(dr["PDiscDate"]);
                    oEntity.SizeHeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeHeight"]);
                    oEntity.SizeLength = Bdl256.fnHelper.ConvertToInt32(dr["SizeLength"]);
                    oEntity.SizeWeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeWeight"]);
                    oEntity.SizeWidth = Bdl256.fnHelper.ConvertToInt32(dr["SizeWidth"]);
                    oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);
                    oEntity.StockCri = Bdl256.fnHelper.ConvertToInt32(dr["StockCri"]);
                    oEntity.StockMin = Bdl256.fnHelper.ConvertToInt32(dr["StockMin"]);
                    oEntity.AllowChg = Bdl256.fnHelper.ConvertToBool(dr["AllowChg"]);
                    oEntity.AllowDev = Bdl256.fnHelper.ConvertToBool(dr["AllowDev"]);
                    oEntity.Marketed = Bdl256.fnHelper.ConvertToBool(dr["Marketed"]);
                    oEntity.QuoteReq = Bdl256.fnHelper.ConvertToBool(dr["QuoteReq"]);
                    oEntity.CostCtrlDays = Bdl256.fnHelper.ConvertToInt32(dr["CostCtrlDays"]);
                    oEntity.InfNote = dr["InfNote"].ToString().Trim();
                    oEntity.InfUser = dr["InfUser"].ToString().Trim();
                    oEntity.InfDate = Bdl256.fnHelper.ConvertToDateTime(dr["InfDate"]);
                    oEntity.ProdCliID = Bdl256.fnHelper.ConvertToInt32(dr["ProdCliID"]);
                    oEntity.UnitsCli = Bdl256.fnHelper.ConvertToInt32(dr["UnitsCli"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.AlfUser = dr["AlfUser"].ToString().Trim();
                    oEntity.AlfDate = Bdl256.fnHelper.ConvertToDateTime(dr["AlfDate"]);
                    oEntity.ProdFraID = Bdl256.fnHelper.ConvertToInt32(dr["ProdFraID"]);
                    oEntity.ProdFraName = dr["ProdFraName"].ToString().Trim();
                    oEntity.UCostCli = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oEntity.UNameCli = dr["UNameCli"].ToString().Trim();
                    oEntity.ProdClnID = Bdl256.fnHelper.ConvertToInt32(dr["ProdClnID"]);
                    oEntity.CostCtrlNote = dr["CostCtrlNote"].ToString().Trim();
                    oEntity.CostCtrlUser = dr["CostCtrlUser"].ToString().Trim();
                    oEntity.CostCtrlDate = Bdl256.fnHelper.ConvertToDateTime(dr["CostCtrlDate"]);
                    if ((bool)oEntity.UpdUPrice)
                    {
                        oEntity.PAdjPrec = oEntity.BaseCost > 0 ? (100 * oEntity.UPrice / oEntity.BaseCost) - 100 : 0;
                    }
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion

        #region GetDataAsync SIN USO
        public override async Task<int> GetDataAsync(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt;
                var cts = new CancellationTokenSource();

                // Por ejemplo, cancela la operación si demora más de 10 segundos
                cts.CancelAfter(TimeSpan.FromMinutes(5));
                dt = await _oDal.GetDataAsync(Condition, UserLog, true, cts.Token);

                // Aquí trabajás con el resultado...
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmProduct oEntity = new EdlDRO.cmProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.UnitName = dr["UnitName"].ToString().Trim();
                    oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.DisposicionID = Bdl256.fnHelper.ConvertToInt32(dr["DisposicionID"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBoolean(dr["SNTInf"]);
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.PriceList = Bdl256.fnHelper.ConvertToBool(dr["PriceList"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Imported = Bdl256.fnHelper.ConvertToBool(dr["Imported"]);
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfabetaID"]);
                    oEntity.UpdUPrice = Bdl256.fnHelper.ConvertToBoolean(dr["UpdUPrice"]);
                    oEntity.UpdLPrice = Bdl256.fnHelper.ConvertToBoolean(dr["UpdLPrice"]);
                    oEntity.UpdBaseCost = Bdl256.fnHelper.ConvertToBoolean(dr["UpdBaseCost"]);
                    oEntity.UpdReplCost = Bdl256.fnHelper.ConvertToBoolean(dr["UpdReplCost"]);
                    oEntity.UpdReplCosN = Bdl256.fnHelper.ConvertToBoolean(dr["UpdReplCosN"]);
                    oEntity.AMethID = Bdl256.fnHelper.ConvertToInt32(dr["AMethID"]);
                    oEntity.AMethName = dr["AMethName"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
                    oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
                    oEntity.TClassName = dr["TClassName"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.UTypeName = dr["UTypeName"].ToString().Trim();
                    oEntity.ZTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ZTypeID"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.PriceUnq = Bdl256.fnHelper.ConvertToBool(dr["PriceUnq"]);
                    oEntity.UnitPack = Bdl256.fnHelper.ConvertToInt32(dr["UnitPack"]);
                    oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntity.PPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["PPriceDate"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oEntity.LPrice = Bdl256.fnHelper.ConvertToDecimal(dr["LPrice"]);
                    oEntity.LPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["LPriceDate"]);
                    oEntity.UPriceUser = dr["UPriceUser"].ToString().Trim();
                    oEntity.UPriceUpdID = Bdl256.fnHelper.ConvertToInt32(dr["UPriceUpdID"]);
                    oEntity.LastCost = Bdl256.fnHelper.ConvertToDecimal(dr["LastCost"]);
                    oEntity.LastCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["LastCostDate"]);
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.BaseCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["BaseCostDate"]);
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oEntity.ReplCostUser = dr["ReplCostUser"].ToString().Trim();
                    oEntity.ReplCostUpdID = Bdl256.fnHelper.ConvertToInt32(dr["ReplCostUpdID"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.PAdjCost = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PUtiCost = Bdl256.fnHelper.ConvertToDecimal(dr["PUtiCost"]);
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.PDiscDate = Bdl256.fnHelper.ConvertToDateTime(dr["PDiscDate"]);
                    oEntity.SizeHeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeHeight"]);
                    oEntity.SizeLength = Bdl256.fnHelper.ConvertToInt32(dr["SizeLength"]);
                    oEntity.SizeWeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeWeight"]);
                    oEntity.SizeWidth = Bdl256.fnHelper.ConvertToInt32(dr["SizeWidth"]);
                    oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);
                    oEntity.StockCri = Bdl256.fnHelper.ConvertToInt32(dr["StockCri"]);
                    oEntity.StockMin = Bdl256.fnHelper.ConvertToInt32(dr["StockMin"]);
                    oEntity.AllowChg = Bdl256.fnHelper.ConvertToBool(dr["AllowChg"]);
                    oEntity.AllowDev = Bdl256.fnHelper.ConvertToBool(dr["AllowDev"]);
                    oEntity.Marketed = Bdl256.fnHelper.ConvertToBool(dr["Marketed"]);
                    oEntity.QuoteReq = Bdl256.fnHelper.ConvertToBool(dr["QuoteReq"]);
                    oEntity.CostCtrlDays = Bdl256.fnHelper.ConvertToInt32(dr["CostCtrlDays"]);
                    oEntity.InfNote = dr["InfNote"].ToString().Trim();
                    oEntity.InfUser = dr["InfUser"].ToString().Trim();
                    oEntity.InfDate = Bdl256.fnHelper.ConvertToDateTime(dr["InfDate"]);
                    oEntity.ProdCliID = Bdl256.fnHelper.ConvertToInt32(dr["ProdCliID"]);
                    oEntity.UnitsCli = Bdl256.fnHelper.ConvertToInt32(dr["UnitsCli"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.AlfUser = dr["AlfUser"].ToString().Trim();
                    oEntity.AlfDate = Bdl256.fnHelper.ConvertToDateTime(dr["AlfDate"]);
                    oEntity.ProdFraID = Bdl256.fnHelper.ConvertToInt32(dr["ProdFraID"]);
                    oEntity.ProdFraName = dr["ProdFraName"].ToString().Trim();
                    oEntity.UCostCli = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oEntity.UNameCli = dr["UNameCli"].ToString().Trim();
                    oEntity.ProdClnID = Bdl256.fnHelper.ConvertToInt32(dr["ProdClnID"]);
                    oEntity.CostCtrlNote = dr["CostCtrlNote"].ToString().Trim();
                    oEntity.CostCtrlUser = dr["CostCtrlUser"].ToString().Trim();
                    oEntity.CostCtrlDate = Bdl256.fnHelper.ConvertToDateTime(dr["CostCtrlDate"]);
                    if ((bool)oEntity.UpdUPrice)
                    {
                        oEntity.PAdjPrec = oEntity.BaseCost > 0 ? (100 * oEntity.UPrice / oEntity.BaseCost) - 100 : 0;
                    }
                    oEntities.Add(oEntity);
                }
            }
            catch (OperationCanceledException)
            {
                // La operación fue cancelada (por ejemplo, timeout o cancel manual)
                //Console.WriteLine("La consulta fue cancelada.");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion

        #region GetProductStockDetail
        public void GetProductStockDetail(Edl256.FullObservableCollection<EdlDRO.dgProductStockDetail> oCollection, string UserLog)
        {
            oCollection.Clear();
            DalDRO.daProducts oDal = new DalDRO.daProducts();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductStockDetail> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductStockDetail>();
                DataTable dt = oDal.GetProductStockDetail(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductStockDetail oEntity = new EdlDRO.dgProductStockDetail();
                    oEntity.GroupID = Bdl256.fnHelper.ConvertToInt32(dr["GroupID"]);
                    oEntity.TypeID = Bdl256.fnHelper.ConvertToInt32(dr["TypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ColName = dr["ColName"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.AlternationIndex = oEntity.TypeID == 1 ? 6 : oEntity.TypeID == 2 ? 0 : 3;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductStock
        public void GetProductStock(Edl256.FullObservableCollection<EdlDRO.dgProductSto> oCollection, int ProductID, string UserLog)
        {
            oCollection.Clear();
            DalDRO.daProducts oDal = new DalDRO.daProducts();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductSto> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductSto>();
                DataTable dt = oDal.GetProductStock(ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductSto oEntity = new EdlDRO.dgProductSto();
                    oEntity.StockID = Bdl256.fnHelper.ConvertToInt32(dr["StockID"]);
                    oEntity.StockName = dr["StockName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.WStoCon = Bdl256.fnHelper.ConvertToInt32(dr["WStoCon"]);
                    oEntity.WStoSnt = Bdl256.fnHelper.ConvertToInt32(dr["WStoSnt"]);
                    oEntity.WStoRep = Bdl256.fnHelper.ConvertToInt32(dr["WStoRep"]);
                    oEntity.WStoRev = Bdl256.fnHelper.ConvertToInt32(dr["WStoRev"]);
                    oEntity.WStoAut = Bdl256.fnHelper.ConvertToInt32(dr["WStoAut"]);
                    oEntity.WStoMan = Bdl256.fnHelper.ConvertToInt32(dr["WStoMan"]);
                    oEntity.WRetDev = Bdl256.fnHelper.ConvertToInt32(dr["WRetDev"]);
                    oEntity.WRetSnv = Bdl256.fnHelper.ConvertToInt32(dr["WRetSnv"]);
                    oEntity.WRetDec = Bdl256.fnHelper.ConvertToInt32(dr["WRetDec"]);
                    oEntity.WRetDes = Bdl256.fnHelper.ConvertToInt32(dr["WRetDes"]);
                    oEntity.WRetFal = Bdl256.fnHelper.ConvertToInt32(dr["WRetFal"]);
                    oEntity.WRetIng = Bdl256.fnHelper.ConvertToInt32(dr["WRetIng"]);
                    oEntity.WRetRdv = Bdl256.fnHelper.ConvertToInt32(dr["WRetRdv"]);
                    oEntity.WRetSnt = Bdl256.fnHelper.ConvertToInt32(dr["WRetSnt"]);
                    oEntity.QtySRes = Bdl256.fnHelper.ConvertToInt32(dr["QtySRes"]);
                    oEntity.QtySSeg = Bdl256.fnHelper.ConvertToInt32(dr["QtySSeg"]);
                    oEntity.QtySAdj = Bdl256.fnHelper.ConvertToInt32(dr["QtySAdj"]);
                    oEntity.QtyPMan = Bdl256.fnHelper.ConvertToInt32(dr["QtyPMan"]);
                    oEntity.QtyPAut = Bdl256.fnHelper.ConvertToInt32(dr["QtyPAut"]);
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
                    oEntity.QtyPOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtyPOrd"]);
                    oEntity.QtySOrd = Bdl256.fnHelper.ConvertToInt32(dr["QtySOrd"]);
                    oEntity.QtySMin = Bdl256.fnHelper.ConvertToInt32(dr["QtySMin"]);
                    oEntity.QtySFal = Bdl256.fnHelper.ConvertToInt32(dr["QtySFal"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.StockID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductCosts
        public void GetProductCosts(Edl256.FullObservableCollection<EdlDRO.dgProductCos> oCollection, int ProductID, string UserLog)
        {
            oCollection.Clear();
            DalDRO.daProducts oDal = new DalDRO.daProducts();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductCos> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductCos>();
                DataTable dt = oDal.GetProductCosts(ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductCos oEntity = new EdlDRO.dgProductCos();
                    oEntity.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oEntity.PListName = dr["PListName"].ToString().Trim();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.PriceLis = Bdl256.fnHelper.ConvertToDecimal(dr["PriceLis"]);
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.Disc3 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc3"]);
                    oEntity.Disc4 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc4"]);
                    oEntity.QtyIng = Bdl256.fnHelper.ConvertToInt32(dr["QtyIng"]);
                    oEntity.QtyPay = Bdl256.fnHelper.ConvertToInt32(dr["QtyPay"]);
                    oEntity.PriceFix = Bdl256.fnHelper.ConvertToDecimal(dr["PriceFix"]);
                    oEntity.PricePur = Bdl256.fnHelper.ConvertToDecimal(dr["PricePur"]);
                    oEntity.PriceUni = Bdl256.fnHelper.ConvertToDecimal(dr["PriceUni"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.PListID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductPrice
        public void GetProductPrice(Edl256.FullObservableCollection<EdlDRO.dgProductPre> oCollection, int AlfaBetaID, string UserLog)
        {
            oCollection.Clear();
            DalDRO.daProducts oDal = new DalDRO.daProducts();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductPre> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductPre>();
                DataTable dt = oDal.GetProductPrice(AlfaBetaID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductPre oEntity = new EdlDRO.dgProductPre();
                    oEntity.PPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["PPriceDate"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntities.Add(oEntity);
                }
                int index = 0;
                decimal ppriceini = 0;
                decimal ppriceold = 0;
                foreach (EdlDRO.dgProductPre item in oEntities.OrderByDescending(x => x.PPriceDate))
                {
                    index++;
                    if (index == 1)
                    {
                        item.PerGra = 0;
                        item.PerVar = 0;
                        ppriceini = item.PPrice;
                    }
                    else
                    {
                        item.PerGra = Math.Round((100 * ppriceini / item.PPrice) - 100, 2);
                        item.PerVar = Math.Round((100 * ppriceold / item.PPrice) - 100, 2);
                    }
                    ppriceold = item.PPrice;
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.PPriceDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetProductPClip
        public void GetProductPClip(Edl256.FullObservableCollection<EdlDRO.dgProductCli> oCollection, int ProductID, string UserLog)
        {
            oCollection.Clear();
            DalDRO.daProducts oDal = new DalDRO.daProducts();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgProductCli> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgProductCli>();
                DataTable dt = oDal.GetProductPClip(ProductID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductCli oEntity = new EdlDRO.dgProductCli();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProdCliID = Bdl256.fnHelper.ConvertToInt32(dr["ProdCliID"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oEntity.LastCost = Bdl256.fnHelper.ConvertToDecimal(dr["LastCost"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.UCostCli = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oEntity.ItemNum = Bdl256.fnHelper.ConvertToInt32(dr["ItemNum"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ItemNum).ThenByDescending(x => x.BaseCost));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }

    public class brDocProducts : Brl256.brDocEnt
    {
        public brDocProducts()
        {
            _oDal = new DalDRO.daDocProducts();
        }

        #region GetData
        public override Edl256.cmBaseINPC GetData(string Id, string UserLog)
        {
            EdlDRO.cmProduct oEntity = new EdlDRO.cmProduct();
            try
            {
                string Condition = "ProductID=" + Id;
                DataTable dt = _oDal.GetData(Condition, UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    if (dr != null)
                    {
                        oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                        oEntity.Name = dr["Name"].ToString().Trim();
                        oEntity.Detail = dr["Detail"].ToString().Trim();
                        oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                        oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                        oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                        oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                        oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                        oEntity.DrugName = dr["DrugName"].ToString().Trim();
                        oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                        oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                        oEntity.DisposicionID = Bdl256.fnHelper.ConvertToInt32(dr["DisposicionID"]);
                        oEntity.SNTInf = Bdl256.fnHelper.ConvertToBoolean(dr["SNTInf"]);
                        oEntity.Troquel = dr["Troquel"].ToString().Trim();
                        oEntity.Certificate = dr["Certificate"].ToString().Trim();
                        oEntity.BarCode = dr["BarCode"].ToString().Trim();
                        oEntity.Gtin = dr["Gtin"].ToString().Trim();
                        oEntity.PriceList = Bdl256.fnHelper.ConvertToBool(dr["PriceList"]);
                        oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                        oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                        oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                        oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                        oEntity.Imported = Bdl256.fnHelper.ConvertToBool(dr["Imported"]);
                        oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfabetaID"]);
                        oEntity.AMethID = Bdl256.fnHelper.ConvertToInt32(dr["AMethID"]);
                        oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                        oEntity.DosageName = dr["DosageName"].ToString().Trim();
                        oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
                        oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                        oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
                        oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                        oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                        oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                        oEntity.ZTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ZTypeID"]);
                        oEntity.Power = dr["Power"].ToString().Trim();
                        oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                        oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                        oEntity.UnitPack = Bdl256.fnHelper.ConvertToInt32(dr["UnitPack"]);
                        oEntity.UnitItem = Bdl256.fnHelper.ConvertToInt32(dr["UnitItem"]);
                        oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                        oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                        oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                        oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                        oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                        oEntity.PPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["PPriceDate"]);
                        oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                        oEntity.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                        oEntity.LastCost = Bdl256.fnHelper.ConvertToDecimal(dr["LastCost"]);
                        oEntity.LastCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["LastCostDate"]);
                        oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                        oEntity.SizeHeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeHeight"]);
                        oEntity.SizeLength = Bdl256.fnHelper.ConvertToInt32(dr["SizeLength"]);
                        oEntity.SizeWeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeWeight"]);
                        oEntity.SizeWidth = Bdl256.fnHelper.ConvertToInt32(dr["SizeWidth"]);
                        oEntity.CreUser = dr["CreUser"].ToString().Trim();
                        oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                        oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                        oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                        oEntity.AlfUser = dr["AlfUser"].ToString().Trim();
                        oEntity.AlfDate = Bdl256.fnHelper.ConvertToDateTime(dr["AlfDate"]);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
