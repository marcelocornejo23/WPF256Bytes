using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Brl256
{
    public class brLocations
    {
        #region GetList
        public List<Edl256.edLocation> GetList(string UserLog)
        {
            List<Edl256.edLocation> oEntities = new List<Edl256.edLocation>();
            try
            {
                Dal256.daLocations oDal = new Dal256.daLocations();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.edLocation oEntity = new Edl256.edLocation();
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
}
