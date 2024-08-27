using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegPricesCtrl
    {
        #region GetProducts
        public void GetProducts(EdlDRO.Compras.cmRegPricesCtrl objReg, string UserLog)
        {
            DalDRO.Compras.daRegPricesCtrl oDal = new DalDRO.Compras.daRegPricesCtrl();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesCtrlProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesCtrlProduct>();
                DataTable dt = oDal.GetProducts(objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID, objReg.HTypeID, objReg.GroupID,
                    objReg.CostDesc, objReg.Active, objReg.Enabled, objReg.UCostCli, objReg.RelErpCli,
                    objReg.UpdUPrice, objReg.UpdLPrice, objReg.UpdBaseCost, 
                    objReg.UpdReplCost, objReg.UpdReplCosN, objReg.ClipStock, objReg.InPriceList, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgPricesCtrlProduct oEntity = new EdlDRO.Compras.dgPricesCtrlProduct();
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
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.LPrice = Bdl256.fnHelper.ConvertToDecimal(dr["LPrice"]);
                    oEntity.UpdUPrice = Bdl256.fnHelper.ConvertToBool(dr["UpdUPrice"]);
                    oEntity.UpdLPrice = Bdl256.fnHelper.ConvertToBool(dr["UpdLPrice"]);
                    oEntity.UpdReplCost = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCost"]);
                    oEntity.UpdReplCosN = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCosN"]);
                    oEntity.UpdBaseCost = Bdl256.fnHelper.ConvertToBool(dr["UpdBaseCost"]);
                    oEntity.LPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["LPriceDate"]);
                    oEntity.AverageCost = Bdl256.fnHelper.ConvertToDecimal(dr["AverageCost"]);
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.BaseCostPrev = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PAdjPrecPrev = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PUtiCost = Bdl256.fnHelper.ConvertToDecimal(dr["PUtiCost"]);
                    oEntity.PUtiCostPrev = Bdl256.fnHelper.ConvertToDecimal(dr["PUtiCost"]);
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oEntity.ReplCostUser = dr["ReplCostUser"].ToString().Trim();
                    oEntity.ReplCostUpdID = Bdl256.fnHelper.ConvertToInt32(dr["ReplCostUpdID"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.CostCtrlDays = Bdl256.fnHelper.ConvertToInt32(dr["CostCtrlDays"]);
                    oEntity.CostCtrlNote = dr["CostCtrlNote"].ToString().Trim();
                    oEntity.CostCtrlUser = dr["CostCtrlUser"].ToString().Trim();
                    oEntity.CostCtrlUserPrev = dr["CostCtrlUser"].ToString().Trim();
                    oEntity.CostCtrlDate = Bdl256.fnHelper.ConvertToDateTime(dr["CostCtrlDate"]);
                    oEntity.CostCtrlDatePrev = Bdl256.fnHelper.ConvertToDateTime(dr["CostCtrlDate"]);
                    oEntity.ProdClipID = Bdl256.fnHelper.ConvertToInt32(dr["ProdClipID"]);
                    oEntity.ProdClipName = dr["ProdClipName"].ToString().Trim();
                    oEntity.ClipUnits = Bdl256.fnHelper.ConvertToInt32(dr["ClipUnits"]);
                    if(oEntity.ClipUnits==0)
                    {
                        oEntity.ClipUnits = oEntity.Units;
                    }
                    oEntity.ClipCost = Bdl256.fnHelper.ConvertToDecimal(dr["ClipCost"]);
                    oEntity.ClipStock = Bdl256.fnHelper.ConvertToInt32(dr["ClipStock"]);
                    oEntity.UCostCli = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oEntity.UCostCliPrev = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oEntity.Controlled = Bdl256.fnHelper.ConvertToBool(dr["UCostCli"]);
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.DiscDrog = objReg.DiscDrog;
                    oEntity.ReplCostEdit = oEntity.ReplCost;
                    oEntity.CtrlNote = dr["CtrlNote"].ToString().Trim();
                    oEntity.CtrlUpdE = Bdl256.fnHelper.ConvertToBool(dr["CtrlUpdE"]);
                    oEntities.Add(oEntity);
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.CtrlNote).ThenBy(x => x.ProductName).ThenBy(x => x.Detail));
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
            DalDRO.Compras.daRegPricesCtrl oDal = new DalDRO.Compras.daRegPricesCtrl();
            int RetVal = 0;
            try
            {
                EdlDRO.Compras.cmRegPricesCtrl obj = (EdlDRO.Compras.cmRegPricesCtrl)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgPricesCtrlProduct";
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
