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
        public List<EdlDRO.enCarrierZones> GetList(string UserLog)
        {
            List<EdlDRO.enCarrierZones> oEntities = new List<EdlDRO.enCarrierZones>();
            try
            {
                DalDRO.daCarrierZones oDal = new DalDRO.daCarrierZones();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enCarrierZones oEntity = new EdlDRO.enCarrierZones();
                    oEntity.CarrierID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierID"]);
                    oEntity.CarrierName = dr["CarrierName"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.CarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["CarrierZoneID"]);
                    oEntity.CarrierZoneName = dr["CarrierZoneName"].ToString().Trim();
                    oEntity.DCarrierZoneID = Bdl256.fnHelper.ConvertToInt32(dr["DCarrierZoneID"]);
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
