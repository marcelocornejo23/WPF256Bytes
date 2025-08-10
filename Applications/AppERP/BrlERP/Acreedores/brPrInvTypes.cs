using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP.Acreedores
{
    public class brInvTypes
    {
        #region GetList
        public List<EdlERP.Acreedores.enInvType> GetList(string UserLog)
        {
            List<EdlERP.Acreedores.enInvType> oEntities = new List<EdlERP.Acreedores.enInvType>();
            try
            {
                DalERP.Acreedores.daInvTypes oDal = new DalERP.Acreedores.daInvTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.enInvType oEntity = new EdlERP.Acreedores.enInvType();
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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

    public class brInvTypesSupp
    {
        #region GetList
        public List<Edl256.enCollectionItems> GetList(string Filter, string UserLog)
        {
            List<Edl256.enCollectionItems> oEntities = new List<Edl256.enCollectionItems>();
            try
            {
                DalERP.Acreedores.daInvTypesSupp oDal = new DalERP.Acreedores.daInvTypesSupp();
                DataTable dt = oDal.GetList(Convert.ToInt32(Filter), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    Edl256.enCollectionItems oEntity = new Edl256.enCollectionItems();
                    oEntity.IdInt = Convert.ToInt32(dr["InvTypeID"].ToString());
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
    public class brInvTypesEnt
    {
        #region GetList
        public List<EdlERP.Acreedores.enInvTypesEnt> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.Acreedores.enInvTypesEnt> oEntities = new List<EdlERP.Acreedores.enInvTypesEnt>();
            try
            {
                DalERP.Acreedores.daInvTypesEnt oDal = new DalERP.Acreedores.daInvTypesEnt();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.enInvTypesEnt oEntity = new EdlERP.Acreedores.enInvTypesEnt();
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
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

    public class brCrudInvTypes : Brl256.brINPC
    {
        public brCrudInvTypes()
        {
            _oDal = new DalERP.Acreedores.daInvTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.cmInvType oEntity = new EdlERP.Acreedores.cmInvType();
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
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
