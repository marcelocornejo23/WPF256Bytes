using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP.Acreedores
{
    public class brSubAccounts
    {
        #region GetList
        public List<EdlERP.Acreedores.cmSubAccount> GetList(int EntityID, string UserLog)
        {
            List<EdlERP.Acreedores.cmSubAccount> oEntities = new List<EdlERP.Acreedores.cmSubAccount>();
            try
            {
                DalERP.Acreedores.daSubAccounts oDal = new DalERP.Acreedores.daSubAccounts();
                DataTable dt = oDal.GetList(EntityID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.cmSubAccount oEntity = new EdlERP.Acreedores.cmSubAccount();
                    oEntity.SupplierID = Convert.ToInt32(dr["SupplierID"].ToString());
                    oEntity.SuppPayID = Convert.ToInt32(dr["SuppPayID"].ToString());
                    oEntity.SuppPayName = dr["SuppPayName"].ToString().Trim();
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
