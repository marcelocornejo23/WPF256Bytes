using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.AlfaBeta
{
    public class brDosageForms
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enDosageForm> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enDosageForm> oEntities = new List<EdlDRO.AlfaBeta.enDosageForm>();
            try
            {
                DalDRO.AlfaBeta.daDosageForms oDal = new DalDRO.AlfaBeta.daDosageForms();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enDosageForm oEntity = new EdlDRO.AlfaBeta.enDosageForm();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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

    public class brCrudDosageForms : Brl256.brINPC
    {
        public brCrudDosageForms()
        {
            _oDal = new DalDRO.AlfaBeta.daDosageForms();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmDosageForm oEntity = new EdlDRO.AlfaBeta.cmDosageForm();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.UnitName = dr["UnitName"].ToString().Trim();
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

        #region GetDosageFormComps
        public void GetDosageFormComps(Edl256.FullObservableCollection<EdlDRO.dgDosageForm> oCollection, int DosageID, string UserLog)
        {
            DalDRO.AlfaBeta.daDosageForms oDal = new DalDRO.AlfaBeta.daDosageForms();
            try
            {
                Edl256.FullObservableCollection<EdlDRO.dgDosageForm> oEntities = new Edl256.FullObservableCollection<EdlDRO.dgDosageForm>();
                DataTable dt = oDal.GetDosageFormComps(DosageID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.dgDosageForm oEntity = new EdlDRO.dgDosageForm();
                    oEntity.DosageID = Bdl256.fnHelper.ConvertToInt32(dr["DosageID"]);
                    oEntity.DosageName = dr["DosageName"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.DosageName));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
