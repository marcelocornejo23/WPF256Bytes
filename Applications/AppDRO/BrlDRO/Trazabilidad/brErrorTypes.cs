using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brErrorTypes
    {
        #region GetList
        public List<EdlDRO.enErrorType> GetList(string UserLog)
        {
            List<EdlDRO.enErrorType> oEntities = new List<EdlDRO.enErrorType>();
            try
            {
                DalDRO.daErrorTypes oDal = new DalDRO.daErrorTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enErrorType oEntity = new EdlDRO.enErrorType();
                    oEntity.ErrorID = Bdl256.fnHelper.ConvertToInt32(dr["ErrorID"]);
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

    public class brCrudErrorTypes : Brl256.brINPC
    {
        public brCrudErrorTypes()
        {
            _oDal = new DalDRO.daErrorTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmErrorType oEntity = new EdlDRO.cmErrorType();
                    oEntity.ErrorID = Bdl256.fnHelper.ConvertToInt32(dr["ErrorID"]);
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
