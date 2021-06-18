using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brRepChecks
    {
        #region RepCheckPBook
        public List<EdlERP.rpCheckBook> RepCheckPBook(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckPBook(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.DocI = dr["Doc"].ToString().Trim();
                    oEntity.DocO = dr["DocB"].ToString().Trim();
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

        #region RepCheckPFReg
        public List<EdlERP.rpCheckBook> RepCheckPFReg(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckPFReg(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.DocI = dr["Doc"].ToString().Trim();
                    oEntity.DocO = dr["DocB"].ToString().Trim();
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

        #region RepCheckPSupp
        public List<EdlERP.rpCheckBook> RepCheckPSupp(int SupplierID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckPSupp(SupplierID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvCode = dr["EntityProvCode"].ToString().Trim();
                    oEntity.DocI = dr["Doc"].ToString().Trim();
                    oEntity.DocO = dr["DocB"].ToString().Trim();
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

        #region RepCheckPSReg
        public List<EdlERP.rpCheckBook> RepCheckPSReg(int SupplierID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckPSReg(SupplierID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvCode = dr["EntityProvCode"].ToString().Trim();
                    oEntity.DocI = dr["Doc"].ToString().Trim();
                    oEntity.DocO = dr["DocB"].ToString().Trim();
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

        #region RepCheckPVarE
        public List<EdlERP.rpCheckBook> RepCheckPVarE(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckPVarE(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityName = dr["Description"].ToString().Trim();
                    oEntity.DocI = dr["Doc"].ToString().Trim();
                    oEntity.DocO = dr["DocB"].ToString().Trim();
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


        #region RepCheckTCust
        public List<EdlERP.rpCheckBook> RepChecKTCust(int CustomerID, int CityID, int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckTCust(CustomerID, CityID, BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvCode = dr["EntityProvCode"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.DocO = dr["DocO"].ToString().Trim();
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

        #region RepCheckTVarI
        public List<EdlERP.rpCheckBook> RepCheckTVarI(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckTVarI(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityName = dr["Description"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.DocO = dr["DocO"].ToString().Trim();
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

        #region RepCheckTDepo
        public List<EdlERP.rpCheckBook> RepCheckTDepo(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckTDepo(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.BTypeName = dr["BTypeName"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.DocO = dr["DocO"].ToString().Trim();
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

        #region RepCheckTPend
        public List<EdlERP.rpCheckBook> RepCheckTPend(int CustomerID, int CityID, int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckTPend(CustomerID, CityID, BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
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

        #region RepCheckTRech
        public List<EdlERP.rpCheckBook> RepCheckTRech(int CustomerID, int CityID, int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckTRech(CustomerID, CityID, BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvCode = dr["EntityProvCode"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.DocO = dr["DocO"].ToString().Trim();
                    oEntity.DocD = dr["DocD"].ToString().Trim();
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

        #region RepCheckTRPen
        public List<EdlERP.rpCheckBook> RepCheckTRPen(int CustomerID, int CityID, int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daRepChecks oDal = new DalERP.daRepChecks();
                DataTable dt = oDal.RepCheckTRPen(CustomerID, CityID, BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvCode = dr["EntityProvCode"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.DocO = dr["DocO"].ToString().Trim();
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
