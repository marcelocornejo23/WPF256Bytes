using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Acreedores
{
    public class brRegsSupplierGroupsUserAcc
    {
        #region GetData
        public void GetData(EdlERP.rgEntityGroupUserAcc Entity, string UserLog)
        {
            try
            {
                Entity.ResetList();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc> oGroups = new Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc>();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc> oProfile = new Edl256.FullObservableCollection<EdlERP.dgEntityGroupUserAcc>();
                DalERP.Acreedores.daRegsSupplierGroupsUserAcc oDal = new DalERP.Acreedores.daRegsSupplierGroupsUserAcc();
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
                Entity.Groups.AddRange(oGroups.OrderBy(x => x.GroupTypeName).ThenBy(x => x.GroupName));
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
                DalERP.Acreedores.daRegsSupplierGroupsUserAcc oDal = new DalERP.Acreedores.daRegsSupplierGroupsUserAcc();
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

    public class brRegsSupplierGroupsProfAcc
    {
        #region GetData
        public void GetData(EdlERP.rgEntityGroupProfAcc Entity, string UserLog)
        {
            try
            {
                Entity.ResetList();
                Edl256.FullObservableCollection<EdlERP.dgEntityGroupProfAcc> oGroups = new Edl256.FullObservableCollection<EdlERP.dgEntityGroupProfAcc>();
                DalERP.Acreedores.daRegsSupplierGroupsProfAcc oDal = new DalERP.Acreedores.daRegsSupplierGroupsProfAcc();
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
                DalERP.Acreedores.daRegsSupplierGroupsProfAcc oDal = new DalERP.Acreedores.daRegsSupplierGroupsProfAcc();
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
