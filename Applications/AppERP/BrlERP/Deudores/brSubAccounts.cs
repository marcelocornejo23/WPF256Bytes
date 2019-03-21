using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP.Deudores
{
    public class brSubAccounts
    {
        #region GetList
        public List<EdlERP.Deudores.cmSubAccount> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.Deudores.cmSubAccount> oEntities = new List<EdlERP.Deudores.cmSubAccount>();
            try
            {
                DalERP.Deudores.daSubAccounts oDal = new DalERP.Deudores.daSubAccounts();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.cmSubAccount oEntity = new EdlERP.Deudores.cmSubAccount();
                    oEntity.CustomerID = Convert.ToInt32(dr["CustomerID"].ToString());
                    oEntity.CustPayID = Convert.ToInt32(dr["CustPayID"].ToString());
                    oEntity.CustPayName = dr["CustPayName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.IsDefault = Bdl256.fnHelper.ConvertToBool(dr["IsDefault"]);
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
    }
}
