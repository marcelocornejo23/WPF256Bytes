using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Acreedores
{
    public class brAdmDocTypes
    {
        #region GetData
        public int GetData(List<EdlERP.Acreedores.dgAdmDocType> oCollection, string UserLog)
        {
            try
            {
                List<EdlERP.Acreedores.dgAdmDocType> oEntities = new List<EdlERP.Acreedores.dgAdmDocType>();
                DalERP.Acreedores.daAdmDocTypes oDal = new DalERP.Acreedores.daAdmDocTypes();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.dgAdmDocType oEntity = new EdlERP.Acreedores.dgAdmDocType();
                    oEntity.AdmDocID = Bdl256.fnHelper.ConvertToInt32(dr["AdmDocID"]);
                    oEntity.AdmDocName = dr["AdmDocName"].ToString().Trim();
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.IsRequired = Bdl256.fnHelper.ConvertToBool(dr["IsRequired"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AdmDocID).ThenBy(x => x.SuppTypeID));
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
        public int UpdData(List<EdlERP.Acreedores.dgAdmDocType> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.Acreedores.daAdmDocTypes oDal = new DalERP.Acreedores.daAdmDocTypes();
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
