using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brChecksRep
    {
        #region RepCheckPBook
        public List<EdlERP.rpCheckBook> RepCheckPBook(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckPBook(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.DocI = dr["Doc"].ToString().Trim();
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
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckPSupp(SupplierID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvinceID = dr["EntityProvinceID"].ToString().Trim();
                    oEntity.DocI = dr["Doc"].ToString().Trim();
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

        #region RepCheckPCust
        public List<EdlERP.rpCheckBook> RepCheckPCust(int CustomerID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckPCust(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvinceID = dr["EntityProvinceID"].ToString().Trim();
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

        #region RepCheckPVarE
        public List<EdlERP.rpCheckBook> RepCheckPVarE(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckPVarE(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityName = dr["Description"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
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

        #region RepCheckPVarI
        public List<EdlERP.rpCheckBook> RepCheckPVarI(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckPVarI(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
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

        #region RepCheckDepos
        public List<EdlERP.rpCheckBook> RepCheckDeposk(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckDepos(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.BankAccount = dr["BankAccount"].ToString().Trim();
                    oEntity.BTypeName = dr["BTypeName"].ToString().Trim();
                    oEntity.EntityProvinceID = dr["EntityProvinceID"].ToString().Trim();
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
        public List<EdlERP.rpCheckBook> RepCheckTPend(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckTPend(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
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
        public List<EdlERP.rpCheckBook> RepCheckPTRech(int CustomerID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckTRech(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvinceID = dr["EntityProvinceID"].ToString().Trim();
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
        public List<EdlERP.rpCheckBook> RepCheckTRPen(int CustomerID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpCheckBook> oCollection = new List<EdlERP.rpCheckBook>();
            try
            {
                DalERP.daChecksRep oDal = new DalERP.daChecksRep();
                DataTable dt = oDal.RepCheckTRPen(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpCheckBook oEntity = new EdlERP.rpCheckBook();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.EntityCityName = dr["EntityCityName"].ToString().Trim();
                    oEntity.EntityProvinceID = dr["EntityProvinceID"].ToString().Trim();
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
