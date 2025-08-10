using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlWPF
{
    public class brPrintServers
    {
        #region GetList
        public List<EdlWPF.enPrintServer> GetList(string UserLog)
        {
            List<EdlWPF.enPrintServer> oEntities = new List<EdlWPF.enPrintServer>();
            try
            {
                DalWPF.daPrintServers oDal = new DalWPF.daPrintServers();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.enPrintServer oEntity = new EdlWPF.enPrintServer();
                    oEntity.PrintServerID = Bdl256.fnHelper.ConvertToInt32(dr["PrintServerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Location = dr["Location"].ToString().Trim();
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

    public class brCrudPrintServers : Brl256.brINPC
    {
        public brCrudPrintServers()
        {
            _oDal = new DalWPF.daPrintServers();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlWPF.cmPrintServer oEntity = new EdlWPF.cmPrintServer();
                    oEntity.PrintServerID = Bdl256.fnHelper.ConvertToInt32(dr["PrintServerID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBoolean(dr["Active"]);
                    oEntity.Enabled = Bdl256.fnHelper.ConvertToBoolean(dr["Enabled"]);
                    oEntity.Location = dr["Location"].ToString().Trim();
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