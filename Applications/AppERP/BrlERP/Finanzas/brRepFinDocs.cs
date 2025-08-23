using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlERP.Finanzas
{
    public class brRepFinDocs
    {
        #region RepData
        public async Task<List<EdlERP.rpFinDocs>> RepData(int Report, int BankID, int CashID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                switch (Report)
                {
                    case 0:
                        oCollection = await RepDeposits(BankID, DateIni, DateEnd, UserLog, token);
                        break;
                    case 1:
                        oCollection = await RepBankTransfers(BankID, DateIni, DateEnd, UserLog, token);
                        break;
                    case 2:
                        oCollection = await RepCashTransfers(CashID, DateIni, DateEnd, UserLog, token);
                        break;
                    case 3:
                        oCollection = await RepPaymentsVarE(DateIni, DateEnd, UserLog, token);
                        break;
                    case 4:
                        oCollection = await RepPaymentsVarI(DateIni, DateEnd, UserLog, token);
                        break;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepDeposits
        public async Task<List<EdlERP.rpFinDocs>> RepDeposits(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = await oDal.RepDeposits(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpFinDocs oEntity = new EdlERP.rpFinDocs();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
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

        #region RepBankTransfers
        public async Task<List<EdlERP.rpFinDocs>> RepBankTransfers(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = await oDal.RepBankTransfers(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpFinDocs oEntity = new EdlERP.rpFinDocs();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.Funds = dr["Funds"].ToString().Trim();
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

        #region RepCashTransfers
        public async Task<List<EdlERP.rpFinDocs>> RepCashTransfers(int CashID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = await oDal.RepCashTransfers(CashID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpFinDocs oEntity = new EdlERP.rpFinDocs();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.Funds = dr["Funds"].ToString().Trim();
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

        #region RepPaymentsVarE
        public async Task<List<EdlERP.rpFinDocs>> RepPaymentsVarE(
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = await oDal.RepPaymentsVarE(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpFinDocs oEntity = new EdlERP.rpFinDocs();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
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

        #region RepPaymentsVarI
        public async Task<List<EdlERP.rpFinDocs>> RepPaymentsVarI(
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = await oDal.RepPaymentsVarI(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpFinDocs oEntity = new EdlERP.rpFinDocs();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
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
