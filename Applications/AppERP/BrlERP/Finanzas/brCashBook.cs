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
    public class brCashBook
    {
        #region RepDataBal
        public async Task<List<EdlERP.rpCashBookBal>> RepDataBal(int CashID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpCashBookBal> oCollection = new List<EdlERP.rpCashBookBal>();
            try
            {
                DalERP.daCashBook oDal = new DalERP.daCashBook();
                DataTable dt = await oDal.RepDataBal(CashID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCashBookBal oEntity = new EdlERP.rpCashBookBal();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Descrip = dr["Descrip"].ToString().Trim();
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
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
        public async Task<List<EdlERP.rpCashBookSum>> RepDataSum(int CashID,
            DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpCashBookSum> oCollection = new List<EdlERP.rpCashBookSum>();
            try
            {
                DalERP.daCashBook oDal = new DalERP.daCashBook();
                DataTable dt = await oDal.RepDataSum(CashID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCashBookSum oEntity = new EdlERP.rpCashBookSum();
                    oEntity.CashID = Bdl256.fnHelper.ConvertToInt32(dr["CashID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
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
