using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Logistica
{
    public class brPanelGroups
    {
        #region GetList
        public List<EdlDRO.Logistica.enPanelGroup> GetList(string UserLog)
        {
            List<EdlDRO.Logistica.enPanelGroup> oEntities = new List<EdlDRO.Logistica.enPanelGroup>();
            try
            {
                DalDRO.Logistica.daPanelGroups oDal = new DalDRO.Logistica.daPanelGroups();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Logistica.enPanelGroup oEntity = new EdlDRO.Logistica.enPanelGroup();
                    oEntity.PanelGroupID = Bdl256.fnHelper.ConvertToInt32(dr["PanelGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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

    public class brCrudPanelGroup : Brl256.brINPC
    {
        public brCrudPanelGroup()
        {
            _oDal = new DalDRO.Logistica.daPanelGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Logistica.cmPanelGroup oEntity = new EdlDRO.Logistica.cmPanelGroup();
                    oEntity.PanelGroupID = Bdl256.fnHelper.ConvertToInt32(dr["PanelGroupID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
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
