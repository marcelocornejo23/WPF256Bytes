using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Ventas
{
    public class brPanelGroups
    {
        #region GetList
        public List<EdlDRO.Ventas.enPanelGroup> GetList(string UserLog)
        {
            List<EdlDRO.Ventas.enPanelGroup> oEntities = new List<EdlDRO.Ventas.enPanelGroup>();
            try
            {
                DalDRO.Ventas.daPanelGroups oDal = new DalDRO.Ventas.daPanelGroups();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.enPanelGroup oEntity = new EdlDRO.Ventas.enPanelGroup();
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
            _oDal = new DalDRO.Ventas.daPanelGroups();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Ventas.cmPanelGroup oEntity = new EdlDRO.Ventas.cmPanelGroup();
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

