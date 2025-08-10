using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brUnitsOfMeasurement
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enUnitOfMeasurement> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enUnitOfMeasurement> oEntities = new List<EdlDRO.AlfaBeta.enUnitOfMeasurement>();
            try
            {
                DalDRO.AlfaBeta.daUnitsOfMeasurement oDal = new DalDRO.AlfaBeta.daUnitsOfMeasurement();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enUnitOfMeasurement oEntity = new EdlDRO.AlfaBeta.enUnitOfMeasurement();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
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

    public class brCrudUnitsOfMeasurement : Brl256.brINPC
    {
        public brCrudUnitsOfMeasurement()
        {
            _oDal = new DalDRO.AlfaBeta.daUnitsOfMeasurement();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmUnitOfMeasurement oEntity = new EdlDRO.AlfaBeta.cmUnitOfMeasurement();
                    oEntity.MUnitID = Bdl256.fnHelper.ConvertToInt32(dr["MUnitID"]);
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
