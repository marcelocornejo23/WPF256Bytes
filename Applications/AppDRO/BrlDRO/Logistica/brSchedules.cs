using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brSchedules
    {
        #region GetList
        public List<EdlDRO.enSchedule> GetList(string UserLog)
        {
            List<EdlDRO.enSchedule> oEntities = new List<EdlDRO.enSchedule>();
            try
            {
                DalDRO.daSchedules oDal = new DalDRO.daSchedules();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enSchedule oEntity = new EdlDRO.enSchedule();
                    oEntity.ScheduleID = Bdl256.fnHelper.ConvertToInt32(dr["ScheduleID"]);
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

    public class brCrudSchedules : Brl256.brINPC
    {
        public brCrudSchedules()
        {
            _oDal = new DalDRO.daSchedules();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmSchedule oEntity = new EdlDRO.cmSchedule();
                    oEntity.ScheduleID = Bdl256.fnHelper.ConvertToInt32(dr["ScheduleID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DMon = Bdl256.fnHelper.ConvertToBool(dr["DMon"]);
                    oEntity.DTue = Bdl256.fnHelper.ConvertToBool(dr["DTue"]);
                    oEntity.DWed = Bdl256.fnHelper.ConvertToBool(dr["DWed"]);
                    oEntity.DThu = Bdl256.fnHelper.ConvertToBool(dr["DThu"]);
                    oEntity.DFri = Bdl256.fnHelper.ConvertToBool(dr["DFri"]);
                    oEntity.DSat = Bdl256.fnHelper.ConvertToBool(dr["DSat"]);
                    oEntity.HourIni = dr["HourIni"].ToString().Trim();
                    oEntity.HourEnd = dr["HourEnd"].ToString().Trim();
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
