using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Compras
{
    public class brRegDrugsCost
    {
        #region GetProducts
        public void GetProducts(EdlDRO.Compras.cmRegDrugsCost objReg, string UserLog)
        {
            DalDRO.Compras.daRegDrugsCost oDal = new DalDRO.Compras.daRegDrugsCost();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.Compras.dgDrugsCostProduct> oEntities = new Edl256.FullObservableCollection<EdlDRO.Compras.dgDrugsCostProduct>();
                DataTable dt = oDal.GetProducts(objReg.DrugID, objReg.Power, objReg.MUnitID, objReg.DosageID, 
                    objReg.LaboratoryID, objReg.GroupID, objReg.HTypeID, objReg.Active, objReg.Enabled, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.dgDrugsCostProduct oEntity = new EdlDRO.Compras.dgDrugsCostProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBool(dr["Enabled"]);
                    oEntity.ProductName = dr["ProductName"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageComp = dr["DosageComp"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    if (oEntity.Units < 1) oEntity.Units = 1;
                    oEntity.BaseCost = Bdl256.fnHelper.ConvertToDecimal(dr["BaseCost"]);
                    oEntity.Marketed = Bdl256.fnHelper.ConvertToBool(dr["Marketed"]);
                    oEntity.QuoteReq = Bdl256.fnHelper.ConvertToBool(dr["QuoteReq"]);
                    oEntity.ProdClipID = Bdl256.fnHelper.ConvertToInt32(dr["ProdClipID"]);
                    oEntity.ProdClipName = dr["ProdClipName"].ToString().Trim();
                    oEntity.ClipUnits = Bdl256.fnHelper.ConvertToInt32(dr["ClipUnits"]);
                    if (oEntity.ClipUnits == 0)
                    {
                        oEntity.ClipUnits = oEntity.Units;
                    }
                    oEntity.ClipCost = Bdl256.fnHelper.ConvertToDecimal(dr["ClipCost"]);
                    oEntity.ClipStock = Bdl256.fnHelper.ConvertToInt32(dr["ClipStock"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.DaysDue = Bdl256.fnHelper.ConvertToInt32(dr["DaysDue"]);
                    oEntities.Add(oEntity);
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x => x.Detail));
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
            DalDRO.Compras.daRegDrugsCost oDal = new DalDRO.Compras.daRegDrugsCost();
            int RetVal = 0;
            try
            {
                EdlDRO.Compras.cmRegDrugsCost obj = (EdlDRO.Compras.cmRegDrugsCost)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathProducts = XmlPath + "/Products/dgDrugsCostProduct";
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
