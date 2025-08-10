using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brEventGroups
    {
        #region GetList
        public List<EdlDRO.enEventGroup> GetList(string UserLog)
        {
            List<EdlDRO.enEventGroup> oEntities = new List<EdlDRO.enEventGroup>();
            try
            {
                DalDRO.daEventGroups oDal = new DalDRO.daEventGroups();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enEventGroup oEntity = new EdlDRO.enEventGroup();
                    oEntity.EventGroupID = Bdl256.fnHelper.ConvertToInt32(dr["EventGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.TransTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TransTypeID"]);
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

    public class brCrudEventGroups : Brl256.brINPC
    {
        public brCrudEventGroups()
        {
            _oDal = new DalDRO.daEventGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmEventGroup oEntity = new EdlDRO.cmEventGroup();
                    oEntity.EventGroupID = Bdl256.fnHelper.ConvertToInt32(dr["EventGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.TransTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TransTypeID"]);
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
