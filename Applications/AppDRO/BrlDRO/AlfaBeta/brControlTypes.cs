using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brControlTypes
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enControlType> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enControlType> oEntities = new List<EdlDRO.AlfaBeta.enControlType>();
            try
            {
                DalDRO.AlfaBeta.daControlTypes oDal = new DalDRO.AlfaBeta.daControlTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enControlType oEntity = new EdlDRO.AlfaBeta.enControlType();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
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

    public class brCrudControlTypes : Brl256.brINPC
    {
        public brCrudControlTypes()
        {
            _oDal = new DalDRO.AlfaBeta.daControlTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmControlType oEntity = new EdlDRO.AlfaBeta.cmControlType();
                    oEntity.CTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CTypeID"]);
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
