using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brRegProductsData
    {
        #region GetProductsDat
        public void GetProductsDat(EdlDRO.cmRegProductsData objReg, string UserLog)
        {
            List<EdlDRO.dgProductData> oEntities = new List<EdlDRO.dgProductData>();
            try
            {
                DalDRO.daRegProductsData oDal = new DalDRO.daRegProductsData();
                DataTable dt = oDal.GetProductsDat(objReg.LaboratoryID, objReg.DrugID, 
                    objReg.PTypeID, objReg.DosageID, objReg.HTypeID, objReg.AMethID, 
                    objReg.CTypeID, objReg.STypeID, objReg.TClassID, objReg.CTempID, 
                    objReg.Facturados, objReg.Revisar, objReg.Revisado, 
                    objReg.Serialized, objReg.Labelled, objReg.Active, 
                    objReg.SNTInf, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgProductData oEntity = new EdlDRO.dgProductData();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.ProductName = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.UnitName = dr["UnitName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBool(dr["Enabled"]);
                    oEntity.InPriceList = Bdl256.fnHelper.ConvertToBool(dr["InPriceList"]);
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.Certificate = dr["Certificate"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.HTypeName = dr["HTypeName"].ToString().Trim();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Discontinued = Bdl256.fnHelper.ConvertToBool(dr["Discontinued"]);
                    oEntity.Revision = Bdl256.fnHelper.ConvertToBool(dr["Revision"]);
                    oEntity.RevUser = dr["RevUser"].ToString().Trim();
                    oEntity.RevDate = Bdl256.fnHelper.ConvertToDateTime(dr["RevDate"]);
                    oEntity.Power = dr["Power"].ToString().Trim();
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntity.UnitUnid = Bdl256.fnHelper.ConvertToInt32(dr["UnitUnid"]);
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.PTypeID = Bdl256.fnHelper.ConvertToInt32(dr["PTypeID"]);
                    oEntity.PTypeName = dr["PTypeName"].ToString().Trim();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntity.DosageUnit = dr["DosageUnit"].ToString().Trim();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
                    oEntity.MUnitName = dr["MUnitName"].ToString().Trim();
                    oEntity.UTypeID = Bdl256.fnHelper.ConvertToInt32(dr["UTypeID"]);
                    oEntity.UTypeName = dr["UTypeName"].ToString().Trim();
                    oEntity.AMethID = Bdl256.fnHelper.ConvertToInt32(dr["AMethID"]);
                    oEntity.AMethName = dr["AMethName"].ToString().Trim();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
                    oEntity.CTypeName = dr["CTypeName"].ToString().Trim();
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
                    oEntity.STypeName = dr["STypeName"].ToString().Trim();
                    oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
                    oEntity.TClassName = dr["TClassName"].ToString().Trim();
                    oEntity.ClipID = Bdl256.fnHelper.ConvertToInt32(dr["ClipID"]);
                    oEntity.ClipName = dr["ClipName"].ToString().Trim();
                    oEntity.ClipUnit = dr["ClipUnit"].ToString().Trim();
                    oEntity.NotExpand = string.IsNullOrEmpty(oEntity.ClipName) ? true : false;
                    oEntities.Add(oEntity);
                }
                objReg.Products.AddRange(oEntities.OrderBy(x => x.ProductName).ThenBy(x => x.Detail));
                objReg.ProdBase.Clear();
                foreach (EdlDRO.dgProductData item in objReg.Products)
                {
                    EdlDRO.dgProductData iten = new EdlDRO.dgProductData();
                    Edl256.InpcHelper.CopyObject(item, iten);
                    objReg.ProdBase.Add(iten);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdProductsDat
        public string UpdProductsDat(List<EdlDRO.dgProductData> oCollection, string UserLog)
        {
            DalDRO.daRegProductsData oDal = new DalDRO.daRegProductsData();
            string RetVal = "";
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgProductData/dgProductData";
                RetVal = oDal.UpdProductsDat(XmlPath, XmlCollection, UserLog);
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
