using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Deudores
{
    public class brRegsUserAccess
    {
        #region GetData
        public void GetData(EdlERP.Deudores.rgUserAccess Entity, string UserLog)
        {
            try
            {
                Entity.ResetList();
                Edl256.FullObservableCollection<EdlERP.Deudores.dgUserAcces> oGroups = new Edl256.FullObservableCollection<EdlERP.Deudores.dgUserAcces>();
                Edl256.FullObservableCollection<EdlERP.Deudores.dgUserAcces> oEntities = new Edl256.FullObservableCollection<EdlERP.Deudores.dgUserAcces>();
                DalERP.Deudores.daRegsUserAccess oDal = new DalERP.Deudores.daRegsUserAccess();
                DataTable dt = oDal.GetData(Entity.UserID.ToString(), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.dgUserAcces oEntity = new EdlERP.Deudores.dgUserAcces();
                    if(dr["GroupName"].ToString().Trim() != "CLIENTES")
                    {
                        oEntity.UserName = dr["UserName"].ToString().Trim();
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
                    EdlERP.Deudores.dgUserAcces oEntity = new EdlERP.Deudores.dgUserAcces();
                    if (dr["GroupName"].ToString().Trim() == "CLIENTES")
                    {
                        oEntity.UserName = dr["UserName"].ToString().Trim();
                        oEntity.GroupName = dr["GroupName"].ToString().Trim();
                        oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                        oEntity.EntityName = dr["EntityName"].ToString().Trim();
                        oEntity.Locked = Bdl256.fnHelper.ConvertToBoolean(dr["Locked"]);
                        oEntity.UnLocked = Bdl256.fnHelper.ConvertToBoolean(dr["UnLocked"]);
                        oEntities.Add(oEntity);
                    }
                }
                Entity.Groups.AddRange(oGroups.OrderBy(x => x.EntityName));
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
        public int UpdData(EdlERP.Deudores.rgUserAccess oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                oEntity.SetDetail();
                DalERP.Deudores.daRegsUserAccess oDal = new DalERP.Deudores.daRegsUserAccess();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oEntity.Detail);
                string XmlPath = "ArrayOfDgUserAcces/dgUserAcces";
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
}
