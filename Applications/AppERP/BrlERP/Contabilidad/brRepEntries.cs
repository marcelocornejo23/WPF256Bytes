using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brRepEntries
    {
        #region RepSubDiariosR
        public async Task<List<EdlERP.rpSubDiariosR>> RepSubDiariosR(int Report, int SubDiaID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpSubDiariosR> oCollection = new List<EdlERP.rpSubDiariosR>();
            try
            {
                DalERP.daRepEntries oDal = new DalERP.daRepEntries();
                DataTable dt = await oDal.RepSubDiariosR(Report, SubDiaID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpSubDiariosR oEntity = new EdlERP.rpSubDiariosR();
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.SubDiaName = dr["SubDiaName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AmountDeb = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeb"]);
                    oEntity.AmountHab = Bdl256.fnHelper.ConvertToDecimal(dr["AmountHab"]);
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

        #region RepSubDiariosL
        public async Task<List<EdlERP.rpSubDiariosL>> RepSubDiariosL(int Report, int SubDiaID,
            int EntryIni, int EntryEnd, string EntDesc, string AccountID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpSubDiariosL> oCollection = new List<EdlERP.rpSubDiariosL>();
            try
            {
                DalERP.daRepEntries oDal = new DalERP.daRepEntries();
                DataTable dt = await oDal.RepSubDiariosL(Report, SubDiaID,
                    EntryIni, EntryEnd,
                    String.IsNullOrEmpty(EntDesc) ? "" : EntDesc,
                    String.IsNullOrEmpty(AccountID) ? "" : AccountID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpSubDiariosL oEntity = new EdlERP.rpSubDiariosL();
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.SubDiaName = dr["SubDiaName"].ToString().Trim();
                    oEntity.EntDate = Bdl256.fnHelper.ConvertToDateTime(dr["EntDate"]);
                    oEntity.EntryID = Bdl256.fnHelper.ConvertToInt32(dr["EntryID"]);
                    oEntity.Description = dr["EntDesc"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.IsDebit = Bdl256.fnHelper.ConvertToBool(dr["IsDebit"]);
                    oEntity.AmountDeb = oEntity.IsDebit ? Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]) : 0;
                    oEntity.AmountHab = oEntity.IsDebit ? 0 : Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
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

        #region RepCtasMayor
        public async Task<List<EdlERP.rpCtasMayor>> RepCtasMayor(string AccountIni, string AccountEnd,
            DateTime DateIni, DateTime DateEnd, bool SaldoAnt, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpCtasMayor> oCollection = new List<EdlERP.rpCtasMayor>();
            try
            {
                DalERP.daRepEntries oDal = new DalERP.daRepEntries();
                DataTable dt = await oDal.RepCtasMayor(AccountIni, AccountEnd,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), SaldoAnt, UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCtasMayor oEntity = new EdlERP.rpCtasMayor();
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.SubDiaName = dr["SubDiaName"].ToString().Trim();
                    oEntity.EntDate = Bdl256.fnHelper.ConvertToDateTime(dr["EntDate"]);
                    oEntity.EntryID = Bdl256.fnHelper.ConvertToInt32(dr["EntryID"]);
                    oEntity.Description = dr["EntDesc"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    decimal Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDeb = Amount > 0 ? Amount : 0;
                    oEntity.AmountHab = Amount < 0 ? Amount * -1 : 0;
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

        #region RepCtasSaldos
        public async Task<List<EdlERP.rpCtasSaldos>> RepCtasSaldos(string AccountIni, string AccountEnd,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpCtasSaldos> oCollection = new List<EdlERP.rpCtasSaldos>();
            try
            {
                DalERP.daRepEntries oDal = new DalERP.daRepEntries();
                DataTable dt = await oDal.RepCtasSaldos(AccountIni, AccountEnd,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCtasSaldos oEntity = new EdlERP.rpCtasSaldos();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AmountDeb = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeb"]);
                    oEntity.AmountHab = Bdl256.fnHelper.ConvertToDecimal(dr["AmountHab"]);
                    decimal saldo = oEntity.AmountDeb - oEntity.AmountHab;
                    oEntity.AmountSalDeu = saldo > 0 ? saldo : 0;
                    oEntity.AmountSalAcr = saldo < 0 ? saldo * -1 : 0;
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

        #region RepCtasBalance
        public async Task<List<EdlERP.rpCtasBalance>> RepCtasBalance(DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlERP.rpCtasBalance> oCollection = new List<EdlERP.rpCtasBalance>();
            try
            {
                DalERP.daRepEntries oDal = new DalERP.daRepEntries();
                DataTable dt = await oDal.RepCtasBalance(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCtasBalance oEntity = new EdlERP.rpCtasBalance();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AmountDeb = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeb"]);
                    oEntity.AmountHab = Bdl256.fnHelper.ConvertToDecimal(dr["AmountHab"]);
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
