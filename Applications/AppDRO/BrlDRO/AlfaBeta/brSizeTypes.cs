using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brSizeTypes
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enSizeType> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enSizeType> oEntities = new List<EdlDRO.AlfaBeta.enSizeType>();
            try
            {
                DalDRO.AlfaBeta.daSizeTypes oDal = new DalDRO.AlfaBeta.daSizeTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enSizeType oEntity = new EdlDRO.AlfaBeta.enSizeType();
                    oEntity.ZTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ZTypeID"]);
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

    public class brCrudSizeTypes : Brl256.brINPC
    {
        public brCrudSizeTypes()
        {
            _oDal = new DalDRO.AlfaBeta.daSizeTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmSizeType oEntity = new EdlDRO.AlfaBeta.cmSizeType();
                    oEntity.ZTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ZTypeID"]);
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
