using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brCashBook
    {
        #region RepDataBal
        public List<EdlERP.rpCashBookBal> RepDataBal(int CashID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCashBookBal> oCollection = new List<EdlERP.rpCashBookBal>();
            try
            {
                DalERP.daCashBook oDal = new DalERP.daCashBook();
                DataTable dt = oDal.RepDataBal(CashID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
        public List<EdlERP.rpCashBookSum> RepDataSum(int CashID,
            DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCashBookSum> oCollection = new List<EdlERP.rpCashBookSum>();
            try
            {
                DalERP.daCashBook oDal = new DalERP.daCashBook();
                DataTable dt = oDal.RepDataSum(CashID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
