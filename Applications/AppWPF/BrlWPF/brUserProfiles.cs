using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brUserProfiles
    {
        #region GetList
        public List<EdlWPF.enUserProfile> GetList(string UserLog)
        {
            List<EdlWPF.enUserProfile> oEntities = new List<EdlWPF.enUserProfile>();
            try
            {
                DalWPF.daUserProfiles oDal = new DalWPF.daUserProfiles();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enUserProfile oEntity = new EdlWPF.enUserProfile();
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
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

        #region GetUserProfilessPer
        public List<EdlWPF.enUserProfile> GetUserProfilesPer(string UserLog)
        {
            List<EdlWPF.enUserProfile> oEntities = new List<EdlWPF.enUserProfile>();
            try
            {
                DalWPF.daUserProfiles oDal = new DalWPF.daUserProfiles();
                DataTable dt = oDal.GetUserProfilesPer(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enUserProfile oEntity = new EdlWPF.enUserProfile();
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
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

    public class brCrudUserProfiles : Brl256.brINPC
    {
        public brCrudUserProfiles()
        {
            _oDal = new DalWPF.daUserProfiles();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmUserProfile oEntity = new EdlWPF.cmUserProfile();
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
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
