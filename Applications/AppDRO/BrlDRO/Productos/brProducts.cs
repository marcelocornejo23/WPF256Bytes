using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brProducts
    {
        #region GetList
        public List<EdlDRO.enProduct> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.daProducts oDal = new DalDRO.daProducts();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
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
        public List<EdlDRO.rpProduct> RepData(int Filter, int LaboratoryID, int DrugID,
            int PTypeID, int CTempID, int GroupID, string UserLog)
        {
            List<EdlDRO.rpProduct> oEntities = new List<EdlDRO.rpProduct>();
            try
            {
                DalDRO.daProducts oDal = new DalDRO.daProducts();
                DataTable dt = oDal.RepData(Filter, LaboratoryID, DrugID, 
                    PTypeID, CTempID, GroupID, UserLog);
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
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmProduct oEntity = new EdlDRO.cmProduct();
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
                    oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.ZTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ZTypeID"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.UnitFrac = Bdl256.fnHelper.ConvertToInt32(dr["UnitFrac"]);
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
                    oEntity.EspecialCost = Bdl256.fnHelper.ConvertToDecimal(dr["EspecialCost"]);
                    oEntity.EspecialCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["EspecialCostDate"]);
                    oEntity.SizeHeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeHeight"]);
                    oEntity.SizeLength = Bdl256.fnHelper.ConvertToInt32(dr["SizeLength"]);
                    oEntity.SizeWeight = Bdl256.fnHelper.ConvertToInt32(dr["SizeWeight"]);
                    oEntity.SizeWidth = Bdl256.fnHelper.ConvertToInt32(dr["SizeWidth"]);
                    oEntity.ExpMinMonth = Bdl256.fnHelper.ConvertToInt32(dr["ExpMinMonth"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.AlfUser = dr["AlfUser"].ToString().Trim();
                    oEntity.AlfDate = Bdl256.fnHelper.ConvertToDateTime(dr["AlfDate"]);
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
                    oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.ZTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ZTypeID"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.UnitFrac = Bdl256.fnHelper.ConvertToInt32(dr["UnitFrac"]);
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
                    oEntity.EspecialCost = Bdl256.fnHelper.ConvertToDecimal(dr["EspecialCost"]);
                    oEntity.EspecialCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["EspecialCostDate"]);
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
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
