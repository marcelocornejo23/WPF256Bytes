using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brAdmDocTypes
    {
        #region GetData
        public int GetData(List<EdlDRO.dgAdmDocType> oCollection, string UserLog)
        {
            try
            {
                List<EdlDRO.dgAdmDocType> oEntities = new List<EdlDRO.dgAdmDocType>();
                DalDRO.daAdmDocTypes oDal = new DalDRO.daAdmDocTypes();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgAdmDocType oEntity = new EdlDRO.dgAdmDocType();
                    oEntity.AdmDocID = Bdl256.fnHelper.ConvertToInt32(dr["AdmDocID"]);
                    oEntity.AdmDocName = dr["AdmDocName"].ToString().Trim();
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.ATypeName = dr["ATypeName"].ToString().Trim();
                    oEntity.IsRequired = Bdl256.fnHelper.ConvertToBool(dr["IsRequired"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AdmDocID).ThenBy(x => x.ATypeID));
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region UpdData
        public int UpdData(List<EdlDRO.dgAdmDocType> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalDRO.daAdmDocTypes oDal = new DalDRO.daAdmDocTypes();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgAdmDocType/dgAdmDocType";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
