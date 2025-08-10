using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.AlfaBeta
{
    public class brSaleTypes
    {
        #region GetList
        public List<EdlDRO.AlfaBeta.enSaleType> GetList(string UserLog)
        {
            List<EdlDRO.AlfaBeta.enSaleType> oEntities = new List<EdlDRO.AlfaBeta.enSaleType>();
            try
            {
                DalDRO.AlfaBeta.daSaleTypes oDal = new DalDRO.AlfaBeta.daSaleTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.enSaleType oEntity = new EdlDRO.AlfaBeta.enSaleType();
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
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

    public class brCrudSaleTypes : Brl256.brINPC
    {
        public brCrudSaleTypes()
        {
            _oDal = new DalDRO.AlfaBeta.daSaleTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.AlfaBeta.cmSaleType oEntity = new EdlDRO.AlfaBeta.cmSaleType();
                    oEntity.STypeID = Bdl256.fnHelper.ConvertToInt32(dr["STypeID"]);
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
