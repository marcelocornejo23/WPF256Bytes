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
    public class brInvTypeSupp
    {
        #region GetList
        public List<EdlERP.Acreedores.enInvTypeSupp> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.Acreedores.enInvTypeSupp> oEntities = new List<EdlERP.Acreedores.enInvTypeSupp>();
            try
            {
                DalERP.Acreedores.daInvTypeSupp oDal = new DalERP.Acreedores.daInvTypeSupp();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.enInvTypeSupp oEntity = new EdlERP.Acreedores.enInvTypeSupp();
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
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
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
