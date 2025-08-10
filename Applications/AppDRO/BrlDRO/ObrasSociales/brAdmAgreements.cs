using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.ObrasSociales
{
    public class brAdmAgreements
    {
        #region GetList
        public List<EdlDRO.ObrasSociales.enAdmAgreement> GetList(string UserLog)
        {
            List<EdlDRO.ObrasSociales.enAdmAgreement> oEntities = new List<EdlDRO.ObrasSociales.enAdmAgreement>();
            try
            {
                DalDRO.ObrasSociales.daAdmAgreements oDal = new DalDRO.ObrasSociales.daAdmAgreements();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.enAdmAgreement oEntity = new EdlDRO.ObrasSociales.enAdmAgreement();
                    oEntity.AdmID = Bdl256.fnHelper.ConvertToInt32(dr["AdmID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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
    }

    public class brCrudAdmAgreements : Brl256.brINPC
    {
        public brCrudAdmAgreements()
        {
            _oDal = new DalDRO.ObrasSociales.daAdmAgreements();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.cmAdmAgreement oEntity = new EdlDRO.ObrasSociales.cmAdmAgreement();
                    oEntity.AdmID = Bdl256.fnHelper.ConvertToInt32(dr["AdmID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion
    }
}
