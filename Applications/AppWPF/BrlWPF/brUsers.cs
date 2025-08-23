using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brUsers
    {
        #region GetList
        public List<EdlWPF.enUser> GetList(string UserLog)
        {
            List<EdlWPF.enUser> oEntities = new List<EdlWPF.enUser>();
            try
            {
                DalWPF.daUsers oDal = new DalWPF.daUsers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enUser oEntity = new EdlWPF.enUser();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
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

        #region RepData
        public async Task<List<EdlWPF.cmUser>> RepData(int Filter, int UserGroupID, int UserProfileID, 
            string UserLog, CancellationToken token)
        {
            List<EdlWPF.cmUser> oEntities = new List<EdlWPF.cmUser>();
            try
            {
                DalWPF.daUsers oDal = new DalWPF.daUsers();
                DataTable dt = await oDal.RepData(Filter, UserGroupID, UserProfileID, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmUser oEntity = new EdlWPF.cmUser();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserGroupName = dr["UserGroupName"].ToString().Trim();
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.UserProfileName = dr["UserProfileName"].ToString().Trim();
                    oEntity.FormZoom = Bdl256.fnHelper.ConvertToInt32(dr["FormZoom"]);
                    oEntity.Resolution = dr["Resolution"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.OpenMenu = Bdl256.fnHelper.ConvertToBoolean(dr["OpenMenu"]);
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

        #region GetUsersPer
        public List<EdlWPF.enUser> GetUsersPer(string UserLog)
        {
            List<EdlWPF.enUser> oEntities = new List<EdlWPF.enUser>();
            try
            {
                DalWPF.daUsers oDal = new DalWPF.daUsers();
                DataTable dt = oDal.GetUsersPer(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enUser oEntity = new EdlWPF.enUser();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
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

    public class brCrudUsers : Brl256.brINPC
    {
        public brCrudUsers()
        {
            _oDal = new DalWPF.daUsers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmUser oEntity = new EdlWPF.cmUser();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserName = dr["UserName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.OpenMenu = Bdl256.fnHelper.ConvertToBoolean(dr["OpenMenu"]);
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.ThemeID = Bdl256.fnHelper.ConvertToInt32(dr["ThemeID"]);
                    oEntity.Email = dr["Email"].ToString().Trim();
                    oEntity.Resolution = dr["Resolution"].ToString().Trim();
                    oEntity.FormZoom = Bdl256.fnHelper.ConvertToInt32(dr["FormZoom"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntity.UserProfileName = dr["UserProfileName"].ToString().Trim();
                    oEntity.UserGroupName = dr["UserGroupName"].ToString().Trim();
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
