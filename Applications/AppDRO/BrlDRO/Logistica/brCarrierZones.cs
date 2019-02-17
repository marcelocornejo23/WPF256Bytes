using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brCarrierZones
    {
        #region GetList
        public List<EdlDRO.enCarrierZone> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.enCarrierZone> oEntities = new List<EdlDRO.enCarrierZone>();
            try
            {
                DalDRO.daCarrierZonesCarr oDal = new DalDRO.daCarrierZonesCarr();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrierZone oEntity = new EdlDRO.enCarrierZone();
                    oEntity.CarrierZoneID = Convert.ToInt32(dr["CarrierZoneID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ZonDefault = Bdl256.fnHelper.ConvertToBool(dr["ZonDefault"]);
                    oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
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

    public class brCrudCarrierZones : Brl256.brINPC
    {
        public brCrudCarrierZones()
        {
            _oDal = new DalDRO.daCarrierZones();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmCarrierZone oEntity = new EdlDRO.cmCarrierZone();
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.ZonDefault = Bdl256.fnHelper.ConvertToBool(dr["ZonDefault"]);
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.PickupTime = dr["PickupTime"].ToString().Trim();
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
