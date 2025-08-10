using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brCrudCheckTBook : Brl256.brINPC
    {
        public brCrudCheckTBook()
        {
            _oDal = new DalERP.daCheckTBook();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.cmCheckTBook oEntity = new EdlERP.cmCheckTBook();
                    oEntity.TBankID = Convert.ToInt32(dr["TBankID"].ToString());
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.Amount = Convert.ToDecimal(dr["Amount"].ToString());
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.DepoDate = Bdl256.fnHelper.ConvertToDateTime(dr["DepoDate"]);
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.DocIDB = Convert.ToInt32(dr["DocIDB"].ToString());
                    oEntity.DocIDI = Convert.ToInt32(dr["DocIDI"].ToString());
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.DocIDO = Convert.ToInt32(dr["DocIDO"].ToString());
                    oEntity.DocO = dr["DocO"].ToString().Trim();
                    oEntity.Hsa = Convert.ToInt32(dr["Hsa"].ToString());
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.CityID = Convert.ToInt32(dr["CityID"].ToString());
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.CityPostalCode = dr["CityPostalCode"].ToString().Trim();
                    oEntity.City = dr["City"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.CurrencyID = Convert.ToInt32(dr["CurrencyID"].ToString());
                    oEntity.Own = Bdl256.fnHelper.ConvertToBoolean(dr["Own"]);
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
