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
        public List<EdlDRO.enProduct> GetProductsDat(EdlDRO.cmRegProductsData objReg, string UserLog)
        {
            List<EdlDRO.enProduct> oEntities = new List<EdlDRO.enProduct>();
            try
            {
                DalDRO.daRegProductsData oDal = new DalDRO.daRegProductsData();
                DataTable dt = oDal.GetProductsDat(objReg.LaboratoryID, objReg.DrugID, objReg.PTypeID, objReg.DosageID, objReg.HTypeID,
                    objReg.AMethID, objReg.CTypeID, objReg.STypeID, objReg.TClassID, objReg.CTempID, objReg.Facturados, objReg.Revision,
                    objReg.Serialized, objReg.Labelled, objReg.SNTInf, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enProduct oEntity = new EdlDRO.enProduct();
                    oEntity.ProductID = Bdl256.fnHelper.ConvertToInt32(dr["ProductID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Detail = dr["Detail"].ToString().Trim();
                    oEntity.LaboratoryID = Bdl256.fnHelper.ConvertToInt32(dr["LaboratoryID"]);
                    oEntity.LaboratoryName = dr["LaboratoryName"].ToString().Trim();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
                    oEntity.DrugName = dr["DrugName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.BarCode = dr["BarCode"].ToString().Trim();
                    oEntity.Troquel = dr["Troquel"].ToString().Trim();
                    oEntity.Gtin = dr["Gtin"].ToString().Trim();
                    oEntity.HTypeID = Bdl256.fnHelper.ConvertToInt32(dr["HTypeID"]);
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.CTempName = dr["CTempName"].ToString().Trim();
                    oEntity.CTempNote = dr["CTempNote"].ToString().Trim();
                    oEntity.SNTInf = Bdl256.fnHelper.ConvertToBool(dr["SNTInf"]);
                    oEntity.Serialized = Bdl256.fnHelper.ConvertToBool(dr["Serialized"]);
                    oEntity.Labelled = Bdl256.fnHelper.ConvertToBool(dr["Labelled"]);
                    oEntity.Units = Bdl256.fnHelper.ConvertToInt32(dr["Units"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion

        #region UpdProductsDat
        public string UpdProductsDat(Edl256.FullObservableCollection<EdlDRO.dgProductData> oCollection, string UserLog)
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
