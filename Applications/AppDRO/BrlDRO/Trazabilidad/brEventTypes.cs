using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brEventTypes
    {
        #region GetList
        public List<EdlDRO.enEventType> GetList(string UserLog)
        {
            List<EdlDRO.enEventType> oEntities = new List<EdlDRO.enEventType>();
            try
            {
                DalDRO.daEventTypes oDal = new DalDRO.daEventTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enEventType oEntity = new EdlDRO.enEventType();
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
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

    public class brCrudEventTypes : Brl256.brINPC
    {
        public brCrudEventTypes()
        {
            _oDal = new DalDRO.daEventTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmEventType oEntity = new EdlDRO.cmEventType();
                    oEntity.EventTypeID = Bdl256.fnHelper.ConvertToInt32(dr["EventTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.DocType = dr["DocType"].ToString().Trim();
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
