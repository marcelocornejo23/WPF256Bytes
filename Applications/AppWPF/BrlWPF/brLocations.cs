using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brLocations
    {
        #region GetList
        public List<EdlWPF.enLocation> GetList(string UserLog)
        {
            List<EdlWPF.enLocation> oEntities = new List<EdlWPF.enLocation>();
            try
            {
                DalWPF.daLocations oDal = new DalWPF.daLocations();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enLocation oEntity = new EdlWPF.enLocation();
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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

    public class brCrudLocations : Brl256.brINPC
    {
        public brCrudLocations()
        {
            _oDal = new DalWPF.daLocations();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmLocation oEntity = new EdlWPF.cmLocation();
                    oEntity.LocationID = Bdl256.fnHelper.ConvertToInt32(dr["LocationID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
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