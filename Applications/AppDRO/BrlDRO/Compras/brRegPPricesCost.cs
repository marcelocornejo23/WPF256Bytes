using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegPricesCost
    {
        #region GetProducts
        public void GetProducts(EdlDRO.Compras.cmRegPricesCost objReg, string UserLog)
        {
            DalDRO.Compras.daRegPricesCost oDal = new DalDRO.Compras.daRegPricesCost();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesCostProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesCostProduct>();
                DataTable dt = oDal.GetProducts(objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID, objReg.HTypeID, objReg.GroupID, UserLog);  ;
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgPricesCostProduct oEntity = new EdlDRO.Compras.dgPricesCostProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBool(dr["Enabled"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.PriceUnq = Bdl256.fnHelper.ConvertToBool(dr["PriceUnq"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    if (oEntity.Units < 1) oEntity.Units = 1;
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.LPrice = Bdl256.fnHelper.ConvertToDecimal(dr["LPrice"]);
                    oEntity.UpdUPrice = Bdl256.fnHelper.ConvertToBool(dr["UpdUPrice"]);
                    oEntity.UpdLPrice = Bdl256.fnHelper.ConvertToBool(dr["UpdLPrice"]);
                    oEntity.UpdReplCost = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCost"]);
                    oEntity.UpdBaseCost = Bdl256.fnHelper.ConvertToBool(dr["UpdBaseCost"]);
                    oEntity.LPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["LPriceDate"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oEntity.ReplCostUser = dr["ReplCostUser"].ToString().Trim();
                    oEntity.ReplCostUpdID = Bdl256.fnHelper.ConvertToInt32(dr["ReplCostUpdID"]);
                    oEntity.PAdjCost = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PUtiCost = Bdl256.fnHelper.ConvertToDecimal(dr["PUtiCost"]);
                    oEntity.StockMin = Bdl256.fnHelper.ConvertToInt32(dr["StockMin"]);
                    oEntity.StockCri = Bdl256.fnHelper.ConvertToInt32(dr["StockCri"]);
                    oEntity.StockDis = Bdl256.fnHelper.ConvertToInt32(dr["StockDis"]);
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.AllowChg = Bdl256.fnHelper.ConvertToBool(dr["AllowChg"]);
                    oEntity.AllowDev = Bdl256.fnHelper.ConvertToBool(dr["AllowDev"]);
                    oEntity.QuoteReq = Bdl256.fnHelper.ConvertToBool(dr["QuoteReq"]);
                    oEntity.InfDays = Bdl256.fnHelper.ConvertToInt32(dr["InfDays"]);
                    oEntity.InfNote = dr["InfNote"].ToString().Trim();
                    oEntity.InfUser = dr["InfUser"].ToString().Trim();
                    oEntity.InfDate = Bdl256.fnHelper.ConvertToDateTime(dr["InfDate"]);
                    oEntity.ProdClipID = Bdl256.fnHelper.ConvertToInt32(dr["ProdClipID"]);
                    oEntity.ProdClipName = dr["ProdClipName"].ToString().Trim();
                    oEntity.ClipUnits = Bdl256.fnHelper.ConvertToInt32(dr["ClipUnits"]);
                    oEntity.ClipCost = Bdl256.fnHelper.ConvertToDecimal(dr["ClipCost"]);
                    oEntity.ClipStock = Bdl256.fnHelper.ConvertToInt32(dr["ClipStock"]);
                    oEntity.ClipperCost = Bdl256.fnHelper.ConvertToBool(dr["ClipperCost"]);
                    oEntities.Add(oEntity);
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x=>x.Detail));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdProducts
        public string UpdProducts(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.daRegPricesCost oDal = new DalDRO.Compras.daRegPricesCost();
            int RetVal = 0;
            try
            {
                EdlDRO.Compras.cmRegPricesCost obj = (EdlDRO.Compras.cmRegPricesCost)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgPricesCostProduct";
                RetVal = oDal.UpdProducts(XmlPath, XmlEntity, XmlPathProducts, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return RetVal.ToString();
        }
        #endregion
    }
}
