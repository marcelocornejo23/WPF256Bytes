using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brAgentTypes
    {
        #region GetList
        public List<EdlDRO.enAgentType> GetList(string UserLog)
        {
            List<EdlDRO.enAgentType> oEntities = new List<EdlDRO.enAgentType>();
            try
            {
                DalDRO.daAgentTypes oDal = new DalDRO.daAgentTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAgentType oEntity = new EdlDRO.enAgentType();
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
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

    public class brCrudAgentTypes : Brl256.brINPC
    {
        public brCrudAgentTypes()
        {
            _oDal = new DalDRO.daAgentTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmAgentType oEntity = new EdlDRO.cmAgentType();
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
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
