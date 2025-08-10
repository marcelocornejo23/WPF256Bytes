using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brCustomerGroupsTypes
    {
        #region GetList
        public List<EdlERP.enEntityGroupType> GetList(string UserLog)
        {
            List<EdlERP.enEntityGroupType> oEntities = new List<EdlERP.enEntityGroupType>();
            try
            {
                DalERP.daCustomerGroupsTypes oDal = new DalERP.daCustomerGroupsTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enEntityGroupType oEntity = new EdlERP.enEntityGroupType();
                    oEntity.GroupTypeID = Convert.ToInt32(dr["GroupTypeID"].ToString());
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
    public class brCrudCustomerGroupsTypes : Brl256.brINPC
    {
        public brCrudCustomerGroupsTypes()
        {
            _oDal = new DalERP.daCustomerGroupsTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmEntityGroupType oEntity = new EdlERP.cmEntityGroupType();
                    oEntity.GroupTypeID = Convert.ToInt32(dr["GroupTypeID"].ToString());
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
