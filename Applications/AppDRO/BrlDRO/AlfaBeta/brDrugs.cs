using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brDrugs
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enDrug> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.enDrug> oEntities = new List<EdlDRO.AlfaBeta.enDrug>();
            try
            {
                DalDRO.AlfaBeta.daDrugs oDal = new DalDRO.AlfaBeta.daDrugs();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enDrug oEntity = new EdlDRO.AlfaBeta.enDrug();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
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

    public class brCrudDrugs : Brl256.brINPC
    {
        public brCrudDrugs()
        {
            _oDal = new DalDRO.AlfaBeta.daDrugs();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmDrug oEntity = new EdlDRO.AlfaBeta.cmDrug();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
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

    public class brDrugClips
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enDrug> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlDRO.AlfaBeta.enDrug> oEntities = new List<EdlDRO.AlfaBeta.enDrug>();
            try
            {
                DalDRO.AlfaBeta.daDrugClips oDal = new DalDRO.AlfaBeta.daDrugClips();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enDrug oEntity = new EdlDRO.AlfaBeta.enDrug();
                    oEntity.DrugID = Bdl256.fnHelper.ConvertToInt32(dr["DrugID"]);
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
}
