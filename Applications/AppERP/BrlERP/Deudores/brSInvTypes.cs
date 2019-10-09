using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP.Deudores
{
    public class brInvTypes
    {
        #region GetList
        public List<EdlERP.Deudores.enInvType> GetList(string UserLog)
        {
            List<EdlERP.Deudores.enInvType> oEntities = new List<EdlERP.Deudores.enInvType>();
            try
            {
                DalERP.Deudores.daInvTypes oDal = new DalERP.Deudores.daInvTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enInvType oEntity = new EdlERP.Deudores.enInvType();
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
    public class brInvTypesEnt
    {
        #region GetList
        public List<EdlERP.Deudores.enInvTypesEnt> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.Deudores.enInvTypesEnt> oEntities = new List<EdlERP.Deudores.enInvTypesEnt>();
            try
            {
                DalERP.Deudores.daInvTypesEnt oDal = new DalERP.Deudores.daInvTypesEnt();
                DataTable dt = oDal.GetList(EntityID,UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.enInvTypesEnt oEntity = new EdlERP.Deudores.enInvTypesEnt();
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
            _oDal = new DalERP.Deudores.daInvTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmInvType oEntity = new EdlERP.Deudores.cmInvType();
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
