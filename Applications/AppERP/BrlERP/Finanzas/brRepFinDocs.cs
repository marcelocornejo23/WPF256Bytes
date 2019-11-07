using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brRepFinDocs
    {
        #region RepData
        public List<EdlERP.rpFinDocs> RepData(int Report, int BankID, int CashID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                switch (Report)
                {
                    case 0:
                        oCollection = RepDeposits(BankID, DateIni, DateEnd, UserLog);
                        break;
                    case 1:
                        oCollection = RepBankTransfers(BankID, DateIni, DateEnd, UserLog);
                        break;
                    case 2:
                        oCollection = RepCashTransfers(CashID, DateIni, DateEnd, UserLog);
                        break;
                    case 3:
                        oCollection = RepPaymentsVarE(DateIni, DateEnd, UserLog);
                        break;
                    case 4:
                        oCollection = RepPaymentsVarI(DateIni, DateEnd, UserLog);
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
        public List<EdlERP.rpFinDocs> RepDeposits(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = oDal.RepDeposits(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
        public List<EdlERP.rpFinDocs> RepBankTransfers(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = oDal.RepBankTransfers(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
        public List<EdlERP.rpFinDocs> RepCashTransfers(int CashID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = oDal.RepCashTransfers(CashID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
        public List<EdlERP.rpFinDocs> RepPaymentsVarE(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = oDal.RepPaymentsVarE(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
        public List<EdlERP.rpFinDocs> RepPaymentsVarI(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpFinDocs> oCollection = new List<EdlERP.rpFinDocs>();
            try
            {
                DalERP.Finanzas.daRepFinDocs oDal = new DalERP.Finanzas.daRepFinDocs();
                DataTable dt = oDal.RepPaymentsVarI(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
