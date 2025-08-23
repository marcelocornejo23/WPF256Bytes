using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlERP
{
    public class brBankBook
    {
        #region RepDataBal
        public async Task<List<EdlERP.rpBankBookBal>> RepDataBal(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpBankBookBal> oCollection = new List<EdlERP.rpBankBookBal>();
            try
            {
                DalERP.daBankBook oDal = new DalERP.daBankBook();
                DataTable dt = await oDal.RepDataBal(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpBankBookBal oEntity = new EdlERP.rpBankBookBal();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.Descrip = dr["Descrip"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TypeID = Bdl256.fnHelper.ConvertToInt32(dr["TypeID"]);
                    oEntity.TypeName = dr["TypeName"].ToString().Trim();
                    oEntity.AmountDeb = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeb"]);
                    oEntity.AmountCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountCre"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepDataSum
        public async Task<List<EdlERP.rpBankBookSum>> RepDataSum(int BankID,
            DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpBankBookSum> oCollection = new List<EdlERP.rpBankBookSum>();
            try
            {
                DalERP.daBankBook oDal = new DalERP.daBankBook();
                DataTable dt = await oDal.RepDataSum(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpBankBookSum oEntity = new EdlERP.rpBankBookSum();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.AmountSal = Bdl256.fnHelper.ConvertToDecimal(dr["AmountSal"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }
}
