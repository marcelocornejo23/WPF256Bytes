using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brBanks
    {
        #region GetList
        public List<EdlERP.enBank> GetList(string UserLog)
        {
            List<EdlERP.enBank> oEntities = new List<EdlERP.enBank>();
            try
            {
                DalERP.daBanks oDal = new DalERP.daBanks();
                DataTable dt = oDal.GetList(UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enBank oEntity = new EdlERP.enBank();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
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

        #region GetList
        public List<EdlERP.enBank> GetList(string SearchText, bool SearchByID, string UserLog)
        {
            List<EdlERP.enBank> oEntities = new List<EdlERP.enBank>();
            try
            {
                DalERP.daBanks oDal = new DalERP.daBanks();
                DataTable dt = oDal.GetList(SearchText, SearchByID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enBank oEntity = new EdlERP.enBank();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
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

    public class brCrudBanks : Brl256.brINPC
    {
        public brCrudBanks()
        {
            _oDal = new DalERP.daBanks();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmBank oEntity = new EdlERP.cmBank();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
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

    public class brBankCheckT
    {
        #region GetList
        public List<EdlERP.cmBankCheck> GetList(string SearchText, string UserLog)
        {
            List<EdlERP.cmBankCheck> oEntities = new List<EdlERP.cmBankCheck>();
            try
            {
                int BankID = 0;
                string PostalCode = "xxxx";
                if(SearchText.Length==7)
                {
                    BankID = Convert.ToInt32(SearchText.Substring(0, 3));
                    PostalCode = SearchText.Substring(3, 4);
                }
                DalERP.daBankCheckT oDal = new DalERP.daBankCheckT();
                DataTable dt = oDal.GetList(BankID, PostalCode, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmBankCheck oEntity = new EdlERP.cmBankCheck();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.PostalCode = dr["PostalCode"].ToString().Trim();
                    oEntity.BankCityID = dr["BankID"].ToString().Trim() + dr["CityID"].ToString().Trim();
                    oEntity.CurrencyID = Convert.ToInt32(dr["CurrencyID"].ToString());
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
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
