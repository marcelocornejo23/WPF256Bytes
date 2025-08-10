using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brCrudHolidays : Brl256.brINPC
    {
        public brCrudHolidays()
        {
            _oDal = new DalERP.daHolidays();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmHoliday oEntity = new EdlERP.cmHoliday();
                    oEntity.HolidayID = Convert.ToDateTime(dr["HolidayID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Bank = Bdl256.fnHelper.ConvertToBoolean(dr["Bank"]);
                    oEntity.Logistic = Bdl256.fnHelper.ConvertToBoolean(dr["Logistic"]);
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
