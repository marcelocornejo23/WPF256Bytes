using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsDeposits : BrlERP.Finanzas.brFincBase
    {
        public brDocsDeposits()
        {
            _oDal = new DalERP.Finanzas.daDeposits();
        }

        #region GetCheckTPen
        public void GetCheckTPen(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook> oCollection,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            DalERP.Finanzas.daDeposits oDal = new DalERP.Finanzas.daDeposits();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTBook>();
                DataTable dt = oDal.GetCheckTPen(Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecTBook oEntity = new EdlERP.Finanzas.dgChecTBook();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankName).ThenBy(x => x.CheckNum));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}