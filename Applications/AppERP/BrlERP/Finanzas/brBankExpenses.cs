using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brBankExpenses
    {
        #region GetList
        public List<EdlERP.enBankExpense> GetList(string UserLog)
        {
            List<EdlERP.enBankExpense> oEntities = new List<EdlERP.enBankExpense>();
            try
            {
                DalERP.daBankExpenses oDal = new DalERP.daBankExpenses();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enBankExpense oEntity = new EdlERP.enBankExpense();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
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

    public class brCrudBankExpenses : Brl256.brINPC
    {
        public brCrudBankExpenses()
        {
            _oDal = new DalERP.daBankExpenses();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmBankExpense oEntity = new EdlERP.cmBankExpense();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntity.Iva = Bdl256.fnHelper.ConvertToBoolean(dr["Iva"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBoolean(dr["Idc"]);
                    oEntity.Cal = Bdl256.fnHelper.ConvertToBoolean(dr["Cal"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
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
