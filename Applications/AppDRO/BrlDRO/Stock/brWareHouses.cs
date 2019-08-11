using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brWareHouses
    {
        #region GetList
        public List<EdlDRO.enWareHouses> GetList(string UserLog)
        {
            List<EdlDRO.enWareHouses> oEntities = new List<EdlDRO.enWareHouses>();
            try
            {
                DalDRO.daWareHouses oDal = new DalDRO.daWareHouses();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enWareHouses oEntity = new EdlDRO.enWareHouses();
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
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
        public List<EdlDRO.enWareHouses> GetList(string SearchText, bool SearchByID,
            int StockID, int ProductID, int BatchID, string UserLog)
        {
            List<EdlDRO.enWareHouses> oEntities = new List<EdlDRO.enWareHouses>();
            try
            {
                DalDRO.daWareHouses oDal = new DalDRO.daWareHouses();
                DataTable dt = oDal.GetList(SearchText, SearchByID, StockID, ProductID, BatchID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enWareHouses oEntity = new EdlDRO.enWareHouses();
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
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

    public class brCrudWareHouses : Brl256.brINPC
    {
        public brCrudWareHouses()
        {
            _oDal = new DalDRO.daWareHouses();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmWareHouses oEntity = new EdlDRO.cmWareHouses();
                    oEntity.WareHID = Bdl256.fnHelper.ConvertToInt32(dr["WareHID"]);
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
