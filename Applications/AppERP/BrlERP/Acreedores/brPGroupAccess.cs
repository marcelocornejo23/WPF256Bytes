using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Acreedores
{
    public class brRegsGroupAccess
    {
        #region GetData
        public void GetData(EdlERP.rgGroupAccess Entity, string UserLog)
        {
            try
            {
                Entity.ResetList();
                Edl256.FullObservableCollection<EdlERP.dgGroupAcces> oGroups = new Edl256.FullObservableCollection<EdlERP.dgGroupAcces>();
                Edl256.FullObservableCollection<EdlERP.dgGroupAcces> oEntities = new Edl256.FullObservableCollection<EdlERP.dgGroupAcces>();
                DalERP.Acreedores.daRegsGroupAccess oDal = new DalERP.Acreedores.daRegsGroupAccess();
                DataTable dt = oDal.GetData(Entity.UserGroupID, Entity.UserProfileID, Entity.SUserGroupID, Entity.SUserProfileID, UserLog);

                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgGroupAcces oEntity = new EdlERP.dgGroupAcces();
                    if(dr["GroupName"].ToString().Trim() != "PROVEEDORES")
                    {
                        oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                        oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Locked = Bdl256.fnHelper.ConvertToBoolean(dr["Locked"]);
                        oEntity.UnLocked = Bdl256.fnHelper.ConvertToBoolean(dr["UnLocked"]);
                        oGroups.Add(oEntity);
                    }
                }
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgGroupAcces oEntity = new EdlERP.dgGroupAcces();
                    if (dr["GroupName"].ToString().Trim() == "PROVEEDORES")
                    {
                        oEntity.UserGroupID = Bdl256.fnHelper.ConvertToInt32(dr["UserGroupID"]);
                        oEntity.UserProfileID = Bdl256.fnHelper.ConvertToInt32(dr["UserProfileID"]);
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Locked = Bdl256.fnHelper.ConvertToBoolean(dr["Locked"]);
                        oEntity.UnLocked = Bdl256.fnHelper.ConvertToBoolean(dr["UnLocked"]);
                        oEntities.Add(oEntity);
                    }
                }
                Entity.Groups.AddRange(oGroups.OrderBy(x => x.GroupName).ThenBy(x=>x.EntityName));
                string groupname = "";
                int alternationindex = 1;
                for (int i = 0; i < Entity.Groups.Count; i++)
                {
                    if (Entity.Groups[i].GroupName != groupname)
                    {
                        groupname = Entity.Groups[i].GroupName;
                        alternationindex = alternationindex == 0 ? 1 : 0;
                    }
                    Entity.Groups[i].AlternationIndex = alternationindex;
                }
                Entity.Entities.AddRange(oEntities.OrderBy(x => x.EntityName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(EdlERP.rgGroupAccess oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                oEntity.SetDetail();
                DalERP.Acreedores.daRegsGroupAccess oDal = new DalERP.Acreedores.daRegsGroupAccess();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oEntity.Detail);
                string XmlPath = "ArrayOfDgGroupAcces/dgGroupAcces";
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
