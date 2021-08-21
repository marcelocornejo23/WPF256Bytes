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
        #region GetProducts
        public void GetProducts(EdlDRO.Compras.cmRegPricesList objReg, string UserLog)
        {
            DalDRO.Compras.daRegPricesList oDal = new DalDRO.Compras.daRegPricesList();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesListProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesListProduct>();
                DataTable dt = oDal.GetProducts(objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID,
                    objReg.HTypeID, objReg.GroupID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgPricesListProduct oEntity = new EdlDRO.Compras.dgPricesListProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.UPriceDate = Bdl256.fnHelper.ConvertToDateTime(dr["UPriceDate"]);
                    oEntity.UPrice = Bdl256.fnHelper.ConvertToDecimal(dr["UPrice"]);
                    oEntity.Discount1 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount1"]);
                    oEntity.Discount2 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount2"]);
                    oEntity.Discount3 = Bdl256.fnHelper.ConvertToDecimal(dr["Discount3"]);
                    oEntity.PricePur = Bdl256.fnHelper.ConvertToDecimal(dr["PricePur"]);
                    oEntity.PerAdjust = Bdl256.fnHelper.ConvertToDecimal(dr["PerAdjust"]);
                    oEntity.CostBas = Bdl256.fnHelper.ConvertToDecimal(dr["CostBas"]);
                    oEntity.CostUni = Bdl256.fnHelper.ConvertToDecimal(dr["CostUni"]);
                    oEntity.LabNote = dr["LabNote"].ToString().Trim();
                    oEntity.Discountinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.TempLack = Bdl256.fnHelper.ConvertToBool(dr["TempLack"]);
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
            DalDRO.Compras.daRegPricesList oDal = new DalDRO.Compras.daRegPricesList();
            string RetVal = "";
            try
            {
                EdlDRO.Compras.cmRegPricesList obj = (EdlDRO.Compras.cmRegPricesList)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgPricesListProduct";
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
            return RetVal;
        }
        #endregion
    }
}
