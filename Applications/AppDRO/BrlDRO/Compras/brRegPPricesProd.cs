using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegPricesProd
    {
        #region GetProducts
        public void GetProducts(EdlDRO.Compras.cmRegPricesProd objReg, string UserLog)
        {
            DalDRO.Compras.daRegPricesProd oDal = new DalDRO.Compras.daRegPricesProd();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesProdProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesProdProduct>();
                DataTable dt = oDal.GetProducts(objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID, objReg.CTempID, objReg.HTypeID, objReg.GroupID,
                    objReg.LabListRel, objReg.ClipperRel, objReg.UpdUPrice, objReg.InPriceList, objReg.UpdReplCost, objReg.Active, objReg.Enabled,
                    objReg.InfNote, objReg.StockCri,objReg.Discontinued, objReg.TempLack, objReg.AllowChg, 
                    objReg.AllowDev, objReg.Marketed, objReg.QuoteReq, objReg.AlfaBeta, objReg.ClipperCost, UserLog);  ;
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgPricesProdProduct oEntity = new EdlDRO.Compras.dgPricesProdProduct();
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
                    oEntity.LPrice = Bdl256.fnHelper.ConvertToDecimal(dr["LPrice"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oEntity.ReplCostUser = dr["ReplCostUser"].ToString().Trim();
                    oEntity.ReplCostUpdID = Bdl256.fnHelper.ConvertToInt32(dr["ReplCostUpdID"]);
                    oEntity.PAdjCost = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PUtiCost = Bdl256.fnHelper.ConvertToDecimal(dr["PUtiCost"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oEntity.UPriceUser = dr["UPriceUser"].ToString().Trim();
                    oEntity.UPriceUpdID = Bdl256.fnHelper.ConvertToInt32(dr["UPriceUpdID"]);
                    oEntity.StockMin = Bdl256.fnHelper.ConvertToInt32(dr["StockMin"]);
                    oEntity.StockCri = Bdl256.fnHelper.ConvertToInt32(dr["StockCri"]);
                    oEntity.StockDis = Bdl256.fnHelper.ConvertToInt32(dr["StockDis"]);
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
                    oEntity.AllowChg = Bdl256.fnHelper.ConvertToBool(dr["AllowChg"]);
                    oEntity.AllowDev = Bdl256.fnHelper.ConvertToBool(dr["AllowDev"]);
                    oEntity.Marketed = Bdl256.fnHelper.ConvertToBool(dr["Marketed"]);
                    oEntity.QuoteReq = Bdl256.fnHelper.ConvertToBool(dr["QuoteReq"]);
                    oEntity.InfNote = dr["InfNote"].ToString().Trim();
                    oEntity.InfUser = dr["InfUser"].ToString().Trim();
                    oEntity.InfDate = Bdl256.fnHelper.ConvertToDateTime(dr["InfDate"]);
                    oEntity.LabListRel = Bdl256.fnHelper.ConvertToBool(dr["LabListRel"]);
                    oEntity.ClipperRel = Bdl256.fnHelper.ConvertToBool(dr["ClipperRel"]);
                    oEntity.UCostCli = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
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
            DalDRO.Compras.daRegPricesProd oDal = new DalDRO.Compras.daRegPricesProd();
            int RetVal = 0;
            try
            {
                EdlDRO.Compras.cmRegPricesProd obj = (EdlDRO.Compras.cmRegPricesProd)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgPricesProdProduct";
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
