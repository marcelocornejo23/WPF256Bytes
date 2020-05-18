using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brServiceTypes
    {
        #region GetList
        public List<EdlDRO.enServiceType> GetList(string UserLog)
        {
            List<EdlDRO.enServiceType> oEntities = new List<EdlDRO.enServiceType>();
            try
            {
                DalDRO.daServiceTypes oDal = new DalDRO.daServiceTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enServiceType oEntity = new EdlDRO.enServiceType();
                    oEntity.ServiceTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ServiceTypeID"]);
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

        #region GetServiceCode
        public EdlDRO.cmServiceType GetServiceCode(int CarrierID, int ShipTypeID,
           int ColdType, bool Urgent, string UserLog)
        {
            EdlDRO.cmServiceType oEntity = new EdlDRO.cmServiceType();
            try
            {
                DalDRO.daServiceTypes oDal = new DalDRO.daServiceTypes();
                DataTable dt = oDal.GetServiceCode(CarrierID, ShipTypeID,
                    ColdType, Urgent, UserLog);
                if(dt.Rows.Count==1)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.ServiceTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ServiceTypeID"]);
                    oEntity.Name = dr["ServiceTypeName"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }

    public class brCrudServiceTypes : Brl256.brINPC
    {
        public brCrudServiceTypes()
        {
            _oDal = new DalDRO.daServiceTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmServiceType oEntity = new EdlDRO.cmServiceType();
                    oEntity.ServiceTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ServiceTypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.ServiceCode = dr["ServiceCode"].ToString().Trim();
                    oEntity.ShipTypeID = Bdl256.fnHelper.ConvertToInt32(dr["ShipTypeID"]);
                    oEntity.ColdType = Bdl256.fnHelper.ConvertToInt32(dr["ColdType"]);
                    oEntity.Urgent = Bdl256.fnHelper.ConvertToBool(dr["Urgent"]);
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
