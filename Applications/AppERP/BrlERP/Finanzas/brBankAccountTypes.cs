using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brBankAccountTypes
    {
        #region GetList
        public List<EdlERP.enBankAccountType> GetList(string UserLog)
        {
            List<EdlERP.enBankAccountType> oEntities = new List<EdlERP.enBankAccountType>();
            try
            {
                DalERP.daBankAccountTypes oDal = new DalERP.daBankAccountTypes();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enBankAccountType oEntity = new EdlERP.enBankAccountType();
                    oEntity.BTypeID = Convert.ToInt32(dr["BTypeID"].ToString());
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
    }

    public class brCrudBankAccountTypes : Brl256.brINPC
    {
        public brCrudBankAccountTypes()
        {
            _oDal = new DalERP.daBankAccountTypes();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmBankAccountType oEntity = new EdlERP.cmBankAccountType();
                    oEntity.BTypeID = Convert.ToInt32(dr["BTypeID"].ToString());
                    oEntity.Name = dr["Name"].ToString().Trim();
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
