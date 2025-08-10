using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brBusinessAgentTypes
    {
        #region GetList
        public List<EdlDRO.enBusinessAgentType> GetList(string UserLog)
        {
            List<EdlDRO.enBusinessAgentType> oEntities = new List<EdlDRO.enBusinessAgentType>();
            try
            {
                DalDRO.daBusinessAgentTypes oDal = new DalDRO.daBusinessAgentTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enBusinessAgentType oEntity = new EdlDRO.enBusinessAgentType();
                    oEntity.BAgentTypeID = Bdl256.fnHelper.ConvertToInt32(dr["BAgentTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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

    public class brCrudBusinessAgentTypes : Brl256.brINPC
    {
        public brCrudBusinessAgentTypes()
        {
            _oDal = new DalDRO.daBusinessAgentTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmBusinessAgentType oEntity = new EdlDRO.cmBusinessAgentType();
                    oEntity.BAgentTypeID = Bdl256.fnHelper.ConvertToInt32(dr["BAgentTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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
