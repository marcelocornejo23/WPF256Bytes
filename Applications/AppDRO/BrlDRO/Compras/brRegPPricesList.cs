using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegPricesList
    {
        #region GetPricesList
        public int GetPricesList(EdlDRO.Compras.cmRegPricesList objReg, 
            List<EdlDRO.Compras.cmRLabPricesList> oCollection, string UserLog)
        {
            try
            {
                oCollection.Clear();
                List<EdlDRO.Compras.cmRLabPricesList> oEntities = new List<EdlDRO.Compras.cmRLabPricesList>();
                DalDRO.Compras.daRegPricesList oDal = new DalDRO.Compras.daRegPricesList();
                DataTable dt = oDal.GetPricesList(objReg.DocID, objReg.LaboratoryID, objReg.StdID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmRLabPricesList oEntity = new EdlDRO.Compras.cmRLabPricesList();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.ListNum = dr["ListNum"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.LListID = Bdl256.fnHelper.ConvertToInt32(dr["LListID"]);
                    oEntity.LListName = dr["LListName"].ToString().Trim();
                    oEntity.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oEntity.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oEntity.Disc3 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc3"]);
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.Note = dr["LListNote"].ToString().Trim();
                    oEntity.Note = dr["Formula"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.PricePubSI = Bdl256.fnHelper.ConvertToBool(dr["PricePubSI"]);
                    oEntity.PricePubCI = Bdl256.fnHelper.ConvertToBool(dr["PricePubCI"]);
                    oEntity.PriceDroSI = Bdl256.fnHelper.ConvertToBool(dr["PriceDroSI"]);
                    oEntity.PriceDroCI = Bdl256.fnHelper.ConvertToBool(dr["PriceDroCI"]);
                    oEntity.PricePurSI = Bdl256.fnHelper.ConvertToBool(dr["PricePurSI"]);
                    oEntity.PricePurCI = Bdl256.fnHelper.ConvertToBool(dr["PricePurCI"]);
                    oEntity.PriceUniSI = Bdl256.fnHelper.ConvertToBool(dr["PriceUniSI"]);
                    oEntity.PriceUniCI = Bdl256.fnHelper.ConvertToBool(dr["PriceUniCI"]);
                    oEntity.PriceUnlSI = Bdl256.fnHelper.ConvertToBool(dr["PriceUnlSI"]);
                    oEntity.PriceUnlCI = Bdl256.fnHelper.ConvertToBool(dr["PriceUnlCI"]);
                    oEntity.LDisc1 = Bdl256.fnHelper.ConvertToBool(dr["LDisc1"]);
                    oEntity.LDisc2 = Bdl256.fnHelper.ConvertToBool(dr["LDisc2"]);
                    oEntity.LDisc3 = Bdl256.fnHelper.ConvertToBool(dr["LDisc3"]);
                    oEntity.PerVarPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PerVarPrice"]);
                    oEntity.DayVarPrice = Bdl256.fnHelper.ConvertToInt32(dr["DayVarPrice"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.LaboratoryName).ThenByDescending(x => x.DocDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region GetPricesProd
        public void GetPricesProd(EdlDRO.Compras.cmRegPricesList objReg, string UserLog)
        {
            DalDRO.Compras.daRegPricesList oDal = new DalDRO.Compras.daRegPricesList();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesListProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesListProduct>();
                DataTable dt = oDal.GetPricesProd(objReg.DocID, UserLog);  ;
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgPricesListProduct oEntity = new EdlDRO.Compras.dgPricesListProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LabProduct = dr["LabProduct"].ToString().Trim();
                    oEntity.LabProduct = dr["LabDetail"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    if (oEntity.Units < 1) oEntity.Units = 1;
                    oEntity.AlfaBetaID = Bdl256.fnHelper.ConvertToInt32(dr["AlfaBetaID"]);
                    oEntity.LPrice = Bdl256.fnHelper.ConvertToDecimal(dr["LPrice"]);
                    oEntity.LPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["LPriceDate"]);
                    oEntity.PPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PPrice"]);
                    oEntity.PPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["PPriceDate"]);
                    oEntity.UpdUPrice = Bdl256.fnHelper.ConvertToBool(dr["UpdUPrice"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oEntity.UPriceUser = dr["UPriceUser"].ToString().Trim();
                    oEntity.UPriceUpdID = Bdl256.fnHelper.ConvertToInt32(dr["UPriceUpdID"]);
                    oEntity.UPriceType = dr["UPriceType"].ToString().Trim();
                    oEntity.ReplCostDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oEntity.ReplCostUser = dr["ReplCostUser"].ToString().Trim();
                    oEntity.ReplCostUpdID = Bdl256.fnHelper.ConvertToInt32(dr["ReplCostUpdID"]);
                    oEntity.ReplCostUpdType = dr["ReplCostUpdType"].ToString().Trim();
                    oEntity.PAdjCost = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjCost"]);
                    oEntity.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    oEntity.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oEntity.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oEntity.PDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc3"]);
                    oEntity.LPriceBase = Bdl256.fnHelper.ConvertToDecimal(dr["LPriceBase"]);
                    oEntity.LDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["LDisc1"]);
                    oEntity.LDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["LDisc2"]);
                    oEntity.LDisc3 = Bdl256.fnHelper.ConvertToDecimal(dr["LDisc3"]);
                    oEntity.PrecioPub = Bdl256.fnHelper.ConvertToBool(dr["PrecioPub"]);
                    oEntity.IvaExento = Bdl256.fnHelper.ConvertToBool(dr["IvaExento"]);
                    oEntity.PerVarPrice = Bdl256.fnHelper.ConvertToDecimal(dr["PerVarPrice"]);
                    oEntity.DayVarPrice = Bdl256.fnHelper.ConvertToInt32(dr["DayVarPrice"]);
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

        #region UpdPricesList
        public string UpdPricesList(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalDRO.Compras.daRegPricesList oDal = new DalDRO.Compras.daRegPricesList();
            int RetVal = 0;
            try
            {
                EdlDRO.Compras.cmRegPricesList obj = (EdlDRO.Compras.cmRegPricesList)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgPricesListProduct";
                RetVal = oDal.UpdPricesList(XmlPath, XmlEntity, XmlPathProducts, UserLog);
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
