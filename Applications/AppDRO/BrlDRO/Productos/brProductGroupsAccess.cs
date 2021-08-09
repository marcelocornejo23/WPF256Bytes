using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO
{
    public class brRegsProductGroupsUserAcc
    {
        #region GetData
        public void GetData(EdlERP.rgEntityGroupUserAcc Entity, string UserLog)
        {
            try
            {
                Entity.ResetList();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc> oGroups = new Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc>();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc> oProfile = new Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc>();
                DalDRO.daRegsProductGroupsUserAcc oDal = new DalDRO.daRegsProductGroupsUserAcc();
                DataTable dt = oDal.GetData(Entity.UserID, Entity.SUserID, Entity.GroupTypeID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    if (String.IsNullOrEmpty(dr["UserName"].ToString()))
                    {
                        EdlERP.dgEntityGroupUserAcc oEntity = new EdlERP.dgEntityGroupUserAcc();
                        oEntity.UserName = dr["UserName"].ToString().Trim();
                        oEntity.GroupID = Bdl256.fnHelper.ConvertToInt32(dr["GroupID"]);
                        oEntity.GroupTypeName = dr["GroupTypeName"].ToString().Trim();
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.Locked = Bdl256.fnHelper.ConvertToBoolean(dr["Locked"]);
                        oEntity.UnLocked = Bdl256.fnHelper.ConvertToBoolean(dr["UnLocked"]);
                        oProfile.Add(oEntity);
                    }
                }
                Entity.Profile.AddRange(oProfile.OrderBy(x => x.GroupName));
                foreach (DataRow dr in dt.Rows)
                {
                    if (!String.IsNullOrEmpty(dr["UserName"].ToString()))
                    {
                        EdlERP.dgEntityGroupUserAcc oEntity = new EdlERP.dgEntityGroupUserAcc();
                        oEntity.UserName = dr["UserName"].ToString().Trim();
                        oEntity.GroupID = Bdl256.fnHelper.ConvertToInt32(dr["GroupID"]);
                        oEntity.GroupTypeName = dr["GroupTypeName"].ToString().Trim();
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.Locked = Bdl256.fnHelper.ConvertToBoolean(dr["Locked"]);
                        oEntity.UnLocked = Bdl256.fnHelper.ConvertToBoolean(dr["UnLocked"]);
                        oGroups.Add(oEntity);
                    }
                }
                Entity.Groups.AddRange(oGroups.OrderBy(x => x.GroupTypeName).ThenBy(x=>x.GroupName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(EdlERP.rgEntityGroupUserAcc oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                oEntity.SetDetail();
                DalDRO.daRegsProductGroupsUserAcc oDal = new DalDRO.daRegsProductGroupsUserAcc();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oEntity.Detail);
                string XmlPath = "ArrayOfDgEntityGroupUserAcc/dgEntityGroupUserAcc";
                Flag = oDal.UpdData(oEntity.UserID, XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }

    public class brRegsProductGroupsProfAcc
    {
        #region GetData
        public void GetData(EdlERP.rgEntityGroupProfAcc Entity, string UserLog)
        {
            try
            {
                Entity.ResetList();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroupProfAcc> oGroups = new Edl256.FullObservableCollection<EdlERP.dgEntityGroupProfAcc>();
                DalDRO.daRegsProductGroupsProfAcc oDal = new DalDRO.daRegsProductGroupsProfAcc();
                DataTable dt = oDal.GetData(Entity.UserGroupID, Entity.UserProfileID, Entity.SUserGroupID, Entity.SUserProfileID, Entity.GroupTypeID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgEntityGroupProfAcc oEntity = new EdlERP.dgEntityGroupProfAcc();
                    oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                    oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                    oEntity.GroupID = Bdl256.fnHelper.ConvertToInt32(dr["GroupID"]);
                    oEntity.GroupTypeName = dr["GroupTypeName"].ToString().Trim();
                    oEntity.GroupName = dr["GroupName"].ToString().Trim();
                    oEntity.Locked = Bdl256.fnHelper.ConvertToBoolean(dr["Locked"]);
                    oEntity.UnLocked = Bdl256.fnHelper.ConvertToBoolean(dr["UnLocked"]);
                    oGroups.Add(oEntity);
                }
                Entity.Groups.AddRange(oGroups.OrderBy(x => x.GroupTypeName).ThenBy(x => x.GroupName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(EdlERP.rgEntityGroupProfAcc oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                oEntity.SetDetail();
                DalDRO.daRegsProductGroupsProfAcc oDal = new DalDRO.daRegsProductGroupsProfAcc();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oEntity.Detail);
                string XmlPath = "ArrayOfDgEntityGroupProfAcc/dgEntityGroupProfAcc";
                Flag = oDal.UpdData(oEntity.UserGroupID, oEntity.UserProfileID, XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
