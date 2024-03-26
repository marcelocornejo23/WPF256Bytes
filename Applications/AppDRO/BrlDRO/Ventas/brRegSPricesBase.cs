using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Ventas
{
    public class brRegPricesBase
    {
        #region GetProducts
        public void GetProducts(EdlDRO.Ventas.cmRegPricesBase objReg, string UserLog)
        {
            DalDRO.Ventas.daRegSPricesBase oDal = new DalDRO.Ventas.daRegSPricesBase();
            try
            {
                objReg.Details.Clear();
                DataTable dt = oDal.GetProducts(objReg.PListID, objReg.GPListID, 
                    objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID,
                    objReg.HTypeID, objReg.GroupID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.enProductPricesBase oItem = new EdlDRO.Ventas.enProductPricesBase();
                    oItem.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oItem.ProductName = dr["ProductName"].ToString().Trim();
                    oItem.Detail = dr["Detail"].ToString().Trim();
                    oItem.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oItem.DrugName = dr["DrugName"].ToString().Trim();
                    oItem.PTypeName = dr["PTypeName"].ToString().Trim();
                    oItem.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oItem.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oItem.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oItem.DosageComp = dr["DosageComp"].ToString().Trim();
                    oItem.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oItem.Power = dr["Power"].ToString().Trim();
                    oItem.PriceUnq = Bdl256.fnHelper.ConvertToBool(dr["PriceUnq"]);
                    oItem.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oItem.PAdjCost = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjCost"]);
                    oItem.PAdjPrec = Bdl256.fnHelper.ConvertToDecimal(dr["PAdjPrec"]);
                    if (oItem.Units < 1) oItem.Units = 1;
                    oItem.PListID = Bdl256.fnHelper.ConvertToInt32(dr["PListID"]);
                    oItem.BasListID = Bdl256.fnHelper.ConvertToInt32(dr["BasListID"]);
                    oItem.PurListID = Bdl256.fnHelper.ConvertToInt32(dr["PurListID"]);
                    oItem.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oItem.Cost = Bdl256.fnHelper.ConvertToDecimal(dr["Cost"]);
                    oItem.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oItem.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oItem.Disc1 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc1"]);
                    oItem.Disc2 = Bdl256.fnHelper.ConvertToDecimal(dr["Disc2"]);
                    oItem.PTope = Bdl256.fnHelper.ConvertToDecimal(dr["PTope"]);
                    oItem.ApplyPTope = Bdl256.fnHelper.ConvertToBool(dr["ApplyPTope"]);
                    oItem.PerUtiSug = Bdl256.fnHelper.ConvertToDecimal(dr["PerUtiSug"]);
                    oItem.PDisc1 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc1"]);
                    oItem.PDisc2 = Bdl256.fnHelper.ConvertToDecimal(dr["PDisc2"]);
                    oItem.InfDate = Bdl256.fnHelper.ConvertToDateTime(dr["ReplCostDate"]);
                    oItem.UpdUPrice = Bdl256.fnHelper.ConvertToBool(dr["UpdUPrice"]);
                    oItem.UpdReplCost = Bdl256.fnHelper.ConvertToBool(dr["UpdReplCost"]);
                    oItem.InfNote = dr["InfNote"].ToString().Trim();
                    oItem.SaleType = "";
                    switch (oItem.HTypeID)
                    {
                        case 1:
                            oItem.SaleType = "E";
                            break;
                        case 2:
                            oItem.SaleType = "H";
                            break;
                        case 3:
                            oItem.SaleType = "I";
                            break;
                        case 4:
                            oItem.SaleType = "F";
                            break;
                        case 5:
                            oItem.SaleType = "X";
                            break;
                    }
                    objReg.Details.Add(oItem);
                }
                objReg.SetProducts();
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
            DalDRO.Ventas.daRegSPricesBase oDal = new DalDRO.Ventas.daRegSPricesBase();
            int RetVal = 0;
            try
            {
                EdlDRO.Ventas.cmRegPricesBase obj = (EdlDRO.Ventas.cmRegPricesBase)oEntity;
                obj.SetDetails();
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Details/enProductPricesBase";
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
