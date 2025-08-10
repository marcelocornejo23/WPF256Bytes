using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brTherapeuticClass
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enTherapeuticClass> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enTherapeuticClass> oEntities = new List<EdlDRO.AlfaBeta.enTherapeuticClass>();
            try
            {
                DalDRO.AlfaBeta.daTherapeuticClass oDal = new DalDRO.AlfaBeta.daTherapeuticClass();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enTherapeuticClass oEntity = new EdlDRO.AlfaBeta.enTherapeuticClass();
                    oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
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

    public class brCrudTherapeuticClass : Brl256.brINPC
    {
        public brCrudTherapeuticClass()
        {
            _oDal = new DalDRO.AlfaBeta.daTherapeuticClass();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmTherapeuticClass oEntity = new EdlDRO.AlfaBeta.cmTherapeuticClass();
                    oEntity.TClassID = Bdl256.fnHelper.ConvertToInt32(dr["TClassID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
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
