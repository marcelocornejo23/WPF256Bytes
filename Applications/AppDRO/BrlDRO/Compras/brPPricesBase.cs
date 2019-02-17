using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegsPricesBase
    {
        #region GetProducts
        public void GetProducts(Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesBaseProduct> oCollection,
            int LaboratoryID, int PTypeID, string UserLog)
        {
            DalDRO.Compras.daRegsPricesBase oDal = new DalDRO.Compras.daRegsPricesBase();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesBaseProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgPricesBaseProduct>();
                DataTable dt = oDal.GetProducts(LaboratoryID, PTypeID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgPricesBaseProduct oEntity = new EdlDRO.Compras.dgPricesBaseProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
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
                oCollection.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x=>x.Detail));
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
            DalDRO.Compras.daRegsPricesBase oDal = new DalDRO.Compras.daRegsPricesBase();
            string RetVal = "";
            try
            {
                EdlDRO.Compras.cmRegsPricesBase obj = (EdlDRO.Compras.cmRegsPricesBase)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgPricesBaseProduct";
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
