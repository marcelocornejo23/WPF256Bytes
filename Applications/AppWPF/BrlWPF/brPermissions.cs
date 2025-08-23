using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlWPF
{
    public class brRegsPermissionGroups
    {
        #region GetData
        public void GetData(EdlWPF.rgPermissionGroup oPermission, string UserLog)
        {
            try
            {
                List<EdlWPF.dgPermissionGroup> oEntities = new List<EdlWPF.dgPermissionGroup>();
                DalWPF.daPermissionGroups oDal = new DalWPF.daPermissionGroups();
                DataTable dt = oDal.GetData(oPermission.UserGroupID, oPermission.UserProfileID,
                    oPermission.SUserGroupID, oPermission.SUserProfileID, oPermission.PadID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPermissionGroup oEntity = new EdlWPF.dgPermissionGroup();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.MenuName = dr["MenuName"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.IsShortCut = Bdl256.fnHelper.ConvertToBoolean(dr["IsShortCut"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.UserLevelName = dr["UserLevelName"].ToString().Trim();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.TemplateName = dr["TemplateName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.ParentControl = dr["ParentControl"].ToString().Trim();
                    oEntity.IsVisible = Bdl256.fnHelper.ConvertToBoolean(dr["IsVisible"]);
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabled"]);
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledR"]);
                    oEntity.IsEnabledI = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledI"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledS"]);
                    oEntities.Add(oEntity);
                }
                oPermission.Permissions.AddRange(oEntities.OrderBy(x => x.PadOrdNum).ThenBy(x => x.SubMenu).ThenBy(x => x.OrdNum));
                int padid = 0;
                int alternationindex = 1;
                for (int i = 0; i < oPermission.Permissions.Count; i++)
                {
                    if (oPermission.Permissions[i].PadID != padid)
                    {
                        padid = oPermission.Permissions[i].PadID;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    oPermission.Permissions[i].AlternationIndex = alternationindex;
                }
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetAdmp
        public void GetAdmp(List<EdlWPF.enPermission> oPermisAdmin, string UserLog)
        {
            try
            {
                oPermisAdmin.Clear();
                DalWPF.daPermissions oDal = new DalWPF.daPermissions();
                DataTable dt = oDal.GetAdmp(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPermission oEntity = new EdlWPF.enPermission();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.IsVisible = Bdl256.fnHelper.ConvertToBool(dr["IsVisible"]);
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBool(dr["IsEnabled"]);
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledR"]);
                    oEntity.IsEnabledI = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledI"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledS"]);
                    oPermisAdmin.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(List<EdlWPF.dgPermissionGroup> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daPermissionGroups oDal = new DalWPF.daPermissionGroups();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgPermissionGroup/dgPermissionGroup";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region RepData
        public async Task<List<EdlWPF.cmPermission>> RepData(int UserGroupID, int UserLevelID, int PadID, 
            string UserLog, CancellationToken token)
        {
            List<EdlWPF.cmPermission> oEntities = new List<EdlWPF.cmPermission>();
            try
            {
                DalWPF.daPermissionGroups oDal = new DalWPF.daPermissionGroups();
                DataTable dt = await oDal.RepData(UserGroupID, UserLevelID, PadID, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmPermission oEntity = new EdlWPF.cmPermission();
                    oEntity.UserGroupName = dr["UserGroupName"].ToString().Trim();
                    oEntity.UserLevelName = dr["UserLevelName"].ToString().Trim();
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.UserProfileName = dr["UserProfileName"].ToString().Trim();
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.MenuName = dr["MenuName"].ToString().Trim();
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.TemplateName = dr["TemplateName"].ToString().Trim();
                    oEntity.IsShortCut = Bdl256.fnHelper.ConvertToBool(dr["IsShortCut"]);
                    oEntity.IsVisible = Bdl256.fnHelper.ConvertToBool(dr["IsVisible"]);
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBool(dr["IsEnabled"]);
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledR"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledS"]);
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
    public class brRegsPermissions
    {
        
        #region GetData
        public void GetData(EdlWPF.rgPermission oPermission, string UserLog)
        {
            try
            {
                List<EdlWPF.dgPermission> oEntities = new List<EdlWPF.dgPermission>();
                DalWPF.daPermissions oDal = new DalWPF.daPermissions();
                DataTable dt = oDal.GetData(oPermission.UserID, 
                    oPermission.SUserID, oPermission.PadID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.dgPermission oEntity = new EdlWPF.dgPermission();
                    oEntity.UserID = Bdl256.fnHelper.ConvertToInt32(dr["UserID"]);
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.PadID = Bdl256.fnHelper.ConvertToInt32(dr["PadID"]);
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.MenuName = dr["MenuName"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.IsShortCut = Bdl256.fnHelper.ConvertToBoolean(dr["IsShortCut"]);
                    oEntity.UserLevelID = Bdl256.fnHelper.ConvertToInt32(dr["UserLevelID"]);
                    oEntity.UserLevelName = dr["UserLevelName"].ToString().Trim();
                    oEntity.TemplateID = Bdl256.fnHelper.ConvertToInt32(dr["TemplateID"]);
                    oEntity.TemplateName = dr["TemplateName"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.ParentControl = dr["ParentControl"].ToString().Trim();
                    oEntity.IsVisible = Bdl256.fnHelper.ConvertToBoolean(dr["IsVisible"]);
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabled"]);
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledR"]);
                    oEntity.IsEnabledI = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledI"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBoolean(dr["IsEnabledS"]);
                    oEntity.IsFilter = Bdl256.fnHelper.ConvertToInt32(dr["IsFilter"]);
                    oEntity.MenuIsFilter = Bdl256.fnHelper.ConvertToInt32(dr["MenuIsFilter"]);
                    oEntity.IsCustom = Bdl256.fnHelper.ConvertToBool(dr["IsCustom"]);
                    oEntity.ToolTip = oEntity.Note;
                    if (oEntity.UserID == 0)
                    {
                        oPermission.PermissionGroups.Add(oEntity);
                        oPermission.UserGroupID = oEntity.UserGroupID;
                        oPermission.UserProfileID = oEntity.UserProfileID;
                    }
                    else
                    {
                        oEntities.Add(oEntity);
                    }
                }
                oPermission.Permissions.AddRange(oEntities.OrderBy(x => x.PadOrdNum).ThenBy(x => x.SubMenu).ThenBy(x => x.OrdNum));
                int padid = 0;
                int alternationindex = 1;
                for (int i = 0; i < oPermission.Permissions.Count; i++)
                {
                    if (oPermission.Permissions[i].PadID != padid)
                    {
                        padid = oPermission.Permissions[i].PadID;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    oPermission.Permissions[i].AlternationIndex = alternationindex;
                }
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetAdmp
        public void GetAdmp(List<EdlWPF.enPermission> oPermisAdmin,string UserLog)
        {
            try
            {
                oPermisAdmin.Clear();
                DalWPF.daPermissions oDal = new DalWPF.daPermissions();
                DataTable dt = oDal.GetAdmp(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPermission oEntity = new EdlWPF.enPermission();
                    oEntity.MenuID = Bdl256.fnHelper.ConvertToInt32(dr["MenuID"]);
                    oEntity.IsVisible = Bdl256.fnHelper.ConvertToBool(dr["IsVisible"]);
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBool(dr["IsEnabled"]);
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledR"]);
                    oEntity.IsEnabledI = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledI"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledS"]);
                    oPermisAdmin.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(List<EdlWPF.dgPermission> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalWPF.daPermissions oDal = new DalWPF.daPermissions();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgPermission/dgPermission";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion

        #region RepData
        public async Task<List<EdlWPF.cmPermission>> RepData(int UserID, 
            int UserGroupID, int UserLevelID, int PadID, 
            bool IsCustom, string UserLog, CancellationToken token)
        {
            List<EdlWPF.cmPermission> oEntities = new List<EdlWPF.cmPermission>();
            try
            {
                DalWPF.daPermissions oDal = new DalWPF.daPermissions();
                DataTable dt = await oDal.RepData(UserID, UserGroupID, UserLevelID, PadID, IsCustom, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmPermission oEntity = new EdlWPF.cmPermission();
                    oEntity.UserName = dr["UserName"].ToString().Trim();
                    oEntity.UserGroupName = dr["UserGroupName"].ToString().Trim();
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.UserProfileName = dr["UserProfileName"].ToString().Trim();
                    oEntity.UserLevelName = dr["UserLevelName"].ToString().Trim();
                    oEntity.PadName = dr["PadName"].ToString().Trim();
                    oEntity.PadOrdNum = Bdl256.fnHelper.ConvertToInt32(dr["PadOrdNum"]);
                    oEntity.SubMenu = dr["SubMenu"].ToString().Trim();
                    oEntity.MenuName = dr["MenuName"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.TemplateName = dr["TemplateName"].ToString().Trim();
                    oEntity.IsCustom = Bdl256.fnHelper.ConvertToBool(dr["IsCustom"]);
                    oEntity.IsFilter = Bdl256.fnHelper.ConvertToInt32(dr["IsFilter"]);
                    oEntity.IsShortCut = Bdl256.fnHelper.ConvertToBool(dr["IsShortCut"]);
                    oEntity.IsVisible = Bdl256.fnHelper.ConvertToBool(dr["IsVisible"]);
                    oEntity.IsEnabled = Bdl256.fnHelper.ConvertToBool(dr["IsEnabled"]);
                    oEntity.IsEnabledQ = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledQ"]);
                    oEntity.IsEnabledR = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledR"]);
                    oEntity.IsEnabledU = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledU"]);
                    oEntity.IsEnabledD = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledD"]);
                    oEntity.IsEnabledS = Bdl256.fnHelper.ConvertToBool(dr["IsEnabledS"]);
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
}
