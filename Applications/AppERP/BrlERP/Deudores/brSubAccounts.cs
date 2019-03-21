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
                    oEntity.CustPayID = Convert.ToInt32(dr["CustPayID"].ToString());
                    //oEntity.CustInvID = Convert.ToInt32(dr["CustInvID"].ToString());
                    //oEntity.InvTypeID = Convert.ToInt32(dr["InvTypeID"].ToString());
                    //oEntity.Name = dr["Name"].ToString().Trim();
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
