using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlDRO.Acreedores
{
    public class brFacTypes
    {
        #region GetList
        public List<EdlDRO.Acreedores.enFacType> GetList(string UserLog)
        {
            List<EdlDRO.Acreedores.enFacType> oEntities = new List<EdlDRO.Acreedores.enFacType>();
            try
            {
                DalDRO.Acreedores.daFacTypes oDal = new DalDRO.Acreedores.daFacTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Acreedores.enFacType oEntity = new EdlDRO.Acreedores.enFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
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

    public class brFacTypeSupp
    {
        #region GetList
        public List<EdlDRO.Acreedores.enFacTypeSupp> GetList(int EntityID, string UserLog)
        {
            List<EdlDRO.Acreedores.enFacTypeSupp> oEntities = new List<EdlDRO.Acreedores.enFacTypeSupp>();
            try
            {
                DalDRO.Acreedores.daFacTypeSupp oDal = new DalDRO.Acreedores.daFacTypeSupp();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Acreedores.enFacTypeSupp oEntity = new EdlDRO.Acreedores.enFacTypeSupp();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.DecPrice = Convert.ToInt32(dr["DecPrice"].ToString());
                    oEntity.DruPrice = Bdl256.fnHelper.ConvertToBool(dr["DruPrice"]);
                    oEntity.UniPrice = Bdl256.fnHelper.ConvertToBool(dr["UniPrice"]);
                    oEntity.EnabledPBase = Bdl256.fnHelper.ConvertToBool(dr["EnabledPBase"]);
                    oEntity.EnabledDisc1 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc1"]);
                    oEntity.EnabledDisc2 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc2"]);
                    oEntity.EnabledPrice = Bdl256.fnHelper.ConvertToBool(dr["EnabledPrice"]);
                    oEntity.OrdNum = Convert.ToInt32(dr["OrdNum"].ToString());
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
    public class brCrudFacTypes : Brl256.brINPC
    {
        public brCrudFacTypes()
        {
            _oDal = new DalDRO.Acreedores.daFacTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Acreedores.cdFacType oEntity = new EdlDRO.Acreedores.cdFacType();
                    oEntity.FacTypeID = Convert.ToInt32(dr["FacTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Active = Bdl256.fnHelper.ConvertToBool(dr["Active"]);
                    oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.DecPrice = Convert.ToInt32(dr["DecPrice"].ToString());
                    oEntity.DruPrice = Bdl256.fnHelper.ConvertToBool(dr["DruPrice"]);
                    oEntity.UniPrice = Bdl256.fnHelper.ConvertToBool(dr["UniPrice"]);
                    oEntity.EnabledPBase = Bdl256.fnHelper.ConvertToBool(dr["EnabledPBase"]);
                    oEntity.EnabledDisc1 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc1"]);
                    oEntity.EnabledDisc2 = Bdl256.fnHelper.ConvertToBool(dr["EnabledDisc2"]);
                    oEntity.EnabledPrice = Bdl256.fnHelper.ConvertToBool(dr["EnabledPrice"]);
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
