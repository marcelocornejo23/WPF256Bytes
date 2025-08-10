using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brShipTypes
    {
        #region GetList
        public List<EdlDRO.enShipType> GetList(string UserLog)
        {
            List<EdlDRO.enShipType> oEntities = new List<EdlDRO.enShipType>();
            try
            {
                DalDRO.daShipTypes oDal = new DalDRO.daShipTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enShipType oEntity = new EdlDRO.enShipType();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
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

    public class brCrudShipTypes : Brl256.brINPC
    {
        public brCrudShipTypes()
        {
            _oDal = new DalDRO.daShipTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmShipType oEntity = new EdlDRO.cmShipType();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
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
