using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brConservationTemps
    {
        #region GetList
        public List<EdlDRO.enConservationTemp> GetList(string UserLog)
        {
            List<EdlDRO.enConservationTemp> oEntities = new List<EdlDRO.enConservationTemp>();
            try
            {
                DalDRO.daConservationTemps oDal = new DalDRO.daConservationTemps();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enConservationTemp oEntity = new EdlDRO.enConservationTemp();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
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

    public class brCrudConservationTemps : Brl256.brINPC
    {
        public brCrudConservationTemps()
        {
            _oDal = new DalDRO.daConservationTemps();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmConservationTemp oEntity = new EdlDRO.cmConservationTemp();
                    oEntity.CTempID = Bdl256.fnHelper.ConvertToInt32(dr["CTempID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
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
