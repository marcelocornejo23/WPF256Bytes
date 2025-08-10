using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.ObrasSociales
{
    public class brPhysicians
    {
        #region GetList
        public List<EdlDRO.ObrasSociales.enPhysician> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.ObrasSociales.enPhysician> oEntities = new List<EdlDRO.ObrasSociales.enPhysician>();
            try
            {
                DalDRO.ObrasSociales.daPhysicians oDal = new DalDRO.ObrasSociales.daPhysicians();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.enPhysician oEntity = new EdlDRO.ObrasSociales.enPhysician();
                    oEntity.PhysicianID = Bdl256.fnHelper.ConvertToInt32(dr["PhysicianID"]);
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

    public class brCrudPhysicians : Brl256.brINPC
    {
        public brCrudPhysicians()
        {
            _oDal = new DalDRO.ObrasSociales.daPhysicians();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.ObrasSociales.cmPhysician oEntity = new EdlDRO.ObrasSociales.cmPhysician();
                    oEntity.PhysicianID = Bdl256.fnHelper.ConvertToInt32(dr["PhysicianID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.MatriculaProvincial = dr["MatriculaProvincial"].ToString().Trim();
                    oEntity.MatriculaNacional = dr["MatriculaNacional"].ToString().Trim();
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
