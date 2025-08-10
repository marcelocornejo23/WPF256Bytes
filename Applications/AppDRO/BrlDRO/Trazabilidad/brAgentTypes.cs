using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO
{
    public class brAgentTypes
    {
        #region GetList
        public List<EdlDRO.enAgentType> GetList(string UserLog)
        {
            List<EdlDRO.enAgentType> oEntities = new List<EdlDRO.enAgentType>();
            try
            {
                DalDRO.daAgentTypes oDal = new DalDRO.daAgentTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.enAgentType oEntity = new EdlDRO.enAgentType();
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Compras = Bdl256.fnHelper.ConvertToBool(dr["Compras"]);
                    oEntity.Ventas = Bdl256.fnHelper.ConvertToBool(dr["Ventas"]);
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

    public class brAgentTypesCust
    {
        #region GetList
        public List<Edl256.enCollectionItems> GetList(string Filter, string UserLog)
        {
            List<Edl256.enCollectionItems> oEntities = new List<Edl256.enCollectionItems>();
            try
            {
                DalDRO.daAgentTypesCust oDal = new DalDRO.daAgentTypesCust();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enCollectionItems oEntity = new Edl256.enCollectionItems();
                    oEntity.IdInt = Convert.ToInt32(dr["ATypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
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

    public class brAgentTypesSupp
    {
        #region GetList
        public List<Edl256.enCollectionItems> GetList(string Filter, string UserLog)
        {
            List<Edl256.enCollectionItems> oEntities = new List<Edl256.enCollectionItems>();
            try
            {
                DalDRO.daAgentTypesSupp oDal = new DalDRO.daAgentTypesSupp();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enCollectionItems oEntity = new Edl256.enCollectionItems();
                    oEntity.IdInt = Convert.ToInt32(dr["ATypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Items = Convert.ToInt32(dr["Items"].ToString());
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
    public class brCrudAgentTypes : Brl256.brINPC
    {
        public brCrudAgentTypes()
        {
            _oDal = new DalDRO.daAgentTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.cmAgentType oEntity = new EdlDRO.cmAgentType();
                    oEntity.ATypeID = Bdl256.fnHelper.ConvertToInt32(dr["ATypeID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Compras = Bdl256.fnHelper.ConvertToBoolean(dr["Compras"]);
                    oEntity.Ventas = Bdl256.fnHelper.ConvertToBoolean(dr["Ventas"]);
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
