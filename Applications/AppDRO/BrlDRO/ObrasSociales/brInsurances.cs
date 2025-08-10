using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.ObrasSociales
{
    public class brInsurances
    {
        #region GetList
        public List<EdlDRO.ObrasSociales.enInsurance> GetList(string UserLog)
        {
            List<EdlDRO.ObrasSociales.enInsurance> oEntities = new List<EdlDRO.ObrasSociales.enInsurance>();
            try
            {
                DalDRO.ObrasSociales.daInsurances oDal = new DalDRO.ObrasSociales.daInsurances();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.enInsurance oEntity = new EdlDRO.ObrasSociales.enInsurance();
                    oEntity.MedInsID = Bdl256.fnHelper.ConvertToInt32(dr["MedInsID"]);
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

    public class brCrudInsurances : Brl256.brINPC
    {
        public brCrudInsurances()
        {
            _oDal = new DalDRO.ObrasSociales.daInsurances();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.cmInsurance oEntity = new EdlDRO.ObrasSociales.cmInsurance();
                    oEntity.MedInsID = Bdl256.fnHelper.ConvertToInt32(dr["MedInsID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.AdmID = Bdl256.fnHelper.ConvertToInt32(dr["AdmID"]);
                    oEntity.RNOS = dr["RNOS"].ToString().Trim();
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
