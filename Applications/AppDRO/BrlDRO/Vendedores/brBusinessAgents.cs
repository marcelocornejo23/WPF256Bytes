using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brBusinessAgents
    {
        #region GetList
        public List<EdlDRO.enBusinessAgent> GetList(string UserLog)
        {
            List<EdlDRO.enBusinessAgent> oEntities = new List<EdlDRO.enBusinessAgent>();
            try
            {
                DalDRO.daBusinessAgents oDal = new DalDRO.daBusinessAgents();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enBusinessAgent oEntity = new EdlDRO.enBusinessAgent();
                    oEntity.BAgentID = Bdl256.fnHelper.ConvertToInt32(dr["BAgentID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.BAgentTypeID = Bdl256.fnHelper.ConvertToInt32(dr["BAgentTypeID"]);
                    oEntity.BAgentTypeName = dr["BAgentTypeName"].ToString().Trim();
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

    public class brCrudBusinessAgents : Brl256.brINPC
    {
        public brCrudBusinessAgents()
        {
            _oDal = new DalDRO.daBusinessAgents();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmBusinessAgent oEntity = new EdlDRO.cmBusinessAgent();
                    oEntity.BAgentID = Bdl256.fnHelper.ConvertToInt32(dr["BAgentID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.BAgentTypeID = Bdl256.fnHelper.ConvertToInt32(dr["BAgentTypeID"]);
                    oEntity.BAgentTypeName = dr["BAgentTypeName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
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
