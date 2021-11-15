using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brRegPricesCust
    {
        #region GetProducts
        public void GetProducts(EdlDRO.Ventas.cmRegPricesCust objReg, string UserLog)
        {
            DalDRO.Ventas.daRegPricesCust oDal = new DalDRO.Ventas.daRegPricesCust();
            try
            {
                DataTable dt = oDal.GetProducts(objReg.InvTypeID, objReg.CustomerID, objReg.ProductID,
                    objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID,
                    objReg.HTypeID, objReg.GroupID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.dgProductPricesCust oItem = new EdlDRO.Ventas.dgProductPricesCust();
                    oItem.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oItem.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oItem.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oItem.CustomerName = dr["CustomerName"].ToString().Trim();
                    oItem.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oItem.ProductName = dr["ProductName"].ToString().Trim();
                    oItem.Detail = dr["Detail"].ToString().Trim();
                    oItem.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oItem.DrugName = dr["DrugName"].ToString().Trim();
                    oItem.PTypeName = dr["PTypeName"].ToString().Trim();
                    oItem.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oItem.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oItem.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oItem.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oItem.Power = dr["Power"].ToString().Trim();
                    oItem.PriceUnq = Bdl256.fnHelper.ConvertToBool(dr["PriceUnq"]);
                    oItem.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    if (oItem.Units < 1) oItem.Units = 1;
                    oItem.UnitPCost = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPCost"]);
                    oItem.UnitPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UnitPrice"]);
                    oItem.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oItem.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oItem.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oItem.PTope = Bdl256.fnHelper.ConvertToDecimal(dr["PTope"]);
                    oItem.PriceFin = oItem.UnitPrice - Math.Round(oItem.UnitPrice * oItem.Disc1 / 100, oItem.Decimals) -
                        Math.Round((oItem.UnitPrice - Math.Round(oItem.UnitPrice * oItem.Disc1 / 100, 2)) * oItem.Disc2 / 100, oItem.Decimals);
                    oItem.PriceUni = Math.Round(oItem.PriceFin / oItem.Units, oItem.Decimals);
                    oItem.UtiPriceFin = oItem.UnitPCost > 0 ? 100 + (oItem.Price * 100 / oItem.UnitPCost) : 0;
                    objReg.Products.Add(oItem);
                }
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
            DalDRO.Ventas.daRegPricesCust oDal = new DalDRO.Ventas.daRegPricesCust();
            int RetVal = 0;
            try
            {
                EdlDRO.Ventas.cmRegPricesCust obj = (EdlDRO.Ventas.cmRegPricesCust)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgProductPricesCust";
                string XmlPathProdDels = XmlPath + "/ProdDels/dgProductPricesCust";
                RetVal = oDal.UpdProducts(XmlPath, XmlEntity, XmlPathProducts, XmlPathProdDels, UserLog);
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
