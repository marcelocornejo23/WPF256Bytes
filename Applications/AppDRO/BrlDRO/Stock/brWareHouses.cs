using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brWarehouses
    {
        #region GetList
        public List<EdlDRO.enWarehouses> GetList(string UserLog)
        {
            List<EdlDRO.enWarehouses> oEntities = new List<EdlDRO.enWarehouses>();
            try
            {
                DalDRO.daWarehouses oDal = new DalDRO.daWarehouses();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enWarehouses oEntity = new EdlDRO.enWarehouses();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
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

        #region GetList
        public List<EdlDRO.enWarehouses> GetList(string SearchText, bool SearchByID,
            int StockID, int ProductID, int BatchID, string UserLog)
        {
            List<EdlDRO.enWarehouses> oEntities = new List<EdlDRO.enWarehouses>();
            try
            {
                DalDRO.daWarehouses oDal = new DalDRO.daWarehouses();
                DataTable dt = oDal.GetList(SearchText, SearchByID, StockID, ProductID, BatchID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enWarehouses oEntity = new EdlDRO.enWarehouses();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.OrdNum = Bdl256.fnHelper.ConvertToInt32(dr["OrdNum"]);
                    oEntity.QtyDisp = Bdl256.fnHelper.ConvertToInt32(dr["QtyDisp"]);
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

    public class brCrudWarehouses : Brl256.brINPC
    {
        public brCrudWarehouses()
        {
            _oDal = new DalDRO.daWarehouses();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmWarehouses oEntity = new EdlDRO.cmWarehouses();
                    oEntity.WarehID = Bdl256.fnHelper.ConvertToInt32(dr["WarehID"]);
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
