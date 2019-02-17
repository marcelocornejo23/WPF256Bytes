using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Deudores
{
    public class brAdmDocTypes
    {
        #region GetData
        public int GetData(List<EdlERP.Deudores.dgAdmDocType> oCollection, string UserLog)
        {
            try
            {
                List<EdlERP.Deudores.dgAdmDocType> oEntities = new List<EdlERP.Deudores.dgAdmDocType>();
                DalERP.Deudores.daAdmDocTypes oDal = new DalERP.Deudores.daAdmDocTypes();
                DataTable dt = oDal.GetData("", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.dgAdmDocType oEntity = new EdlERP.Deudores.dgAdmDocType();
                    oEntity.AdmDocID = Bdl256.fnHelper.ConvertToInt32(dr["AdmDocID"]);
                    oEntity.AdmDocName = dr["AdmDocName"].ToString().Trim();
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.IsRequired = Bdl256.fnHelper.ConvertToBool(dr["IsRequired"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.AdmDocID).ThenBy(x => x.CustTypeID));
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
        public int UpdData(List<EdlERP.Deudores.dgAdmDocType> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.Deudores.daAdmDocTypes oDal = new DalERP.Deudores.daAdmDocTypes();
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
