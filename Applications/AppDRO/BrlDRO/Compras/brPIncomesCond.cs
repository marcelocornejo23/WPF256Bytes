using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Compras
{
    public class brIncomesCond
    {
        #region GetList
        public List<EdlDRO.Compras.enIncomeCond> GetList(string UserLog)
        {
            List<EdlDRO.Compras.enIncomeCond> oEntities = new List<EdlDRO.Compras.enIncomeCond>();
            try
            {
                DalDRO.Compras.daIncomesCond oDal = new DalDRO.Compras.daIncomesCond();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enIncomeCond oEntity = new EdlDRO.Compras.enIncomeCond();
                    oEntity.ConditionID = Bdl256.fnHelper.ConvertToInt32(dr["ConditionID"]);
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

    public class brCrudIncomesCond : Brl256.brINPC
    {
        public brCrudIncomesCond()
        {
            _oDal = new DalDRO.Compras.daIncomesCond();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmIncomeCond oEntity = new EdlDRO.Compras.cmIncomeCond();
                    oEntity.ConditionID = Bdl256.fnHelper.ConvertToInt32(dr["ConditionID"]);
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
