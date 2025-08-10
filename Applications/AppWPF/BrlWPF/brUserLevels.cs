using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brUserLevels
    {
        #region GetList
        public List<EdlWPF.enUserLevel> GetList(string UserLog)
        {
            List<EdlWPF.enUserLevel> oEntities = new List<EdlWPF.enUserLevel>();
            try
            {
                DalWPF.daUserLevels oDal = new DalWPF.daUserLevels();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enUserLevel oEntity = new EdlWPF.enUserLevel();
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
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

    public class brCrudUserLevels : Brl256.brINPC
    {
        public brCrudUserLevels()
        {
            _oDal = new DalWPF.daUserLevels();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmUserLevel oEntity = new EdlWPF.cmUserLevel();
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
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
