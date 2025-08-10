using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brMultiDrugs
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enMultiDrug> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enMultiDrug> oEntities = new List<EdlDRO.AlfaBeta.enMultiDrug>();
            try
            {
                DalDRO.AlfaBeta.daMultiDrugs oDal = new DalDRO.AlfaBeta.daMultiDrugs();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enMultiDrug oEntity = new EdlDRO.AlfaBeta.enMultiDrug();
                    oEntity.MDrugID = Bdl256.fnHelper.ConvertToInt32(dr["MDrugID"]);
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

    public class brCrudMultiDrugs : Brl256.brINPC
    {
        public brCrudMultiDrugs()
        {
            _oDal = new DalDRO.AlfaBeta.daMultiDrugs();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmMultiDrug oEntity = new EdlDRO.AlfaBeta.cmMultiDrug();
                    oEntity.MDrugID = Bdl256.fnHelper.ConvertToInt32(dr["MDrugID"]);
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
