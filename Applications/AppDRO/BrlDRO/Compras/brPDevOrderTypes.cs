using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Compras
{
    public class brDevOrderTypes
    {
        #region GetList
        public List<EdlDRO.Compras.enDevOrderType> GetList(string UserLog)
        {
            List<EdlDRO.Compras.enDevOrderType> oEntities = new List<EdlDRO.Compras.enDevOrderType>();
            try
            {
                DalDRO.Compras.daDevOrderTypes oDal = new DalDRO.Compras.daDevOrderTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.enDevOrderType oEntity = new EdlDRO.Compras.enDevOrderType();
                    oEntity.DOrdTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DOrdTypeID"]);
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

    public class brCrudDevOrderTypes : Brl256.brINPC
    {
        public brCrudDevOrderTypes()
        {
            _oDal = new DalDRO.Compras.daDevOrderTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Compras.cmDevOrderType oEntity = new EdlDRO.Compras.cmDevOrderType();
                    oEntity.DOrdTypeID = Bdl256.fnHelper.ConvertToInt32(dr["DOrdTypeID"]);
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
