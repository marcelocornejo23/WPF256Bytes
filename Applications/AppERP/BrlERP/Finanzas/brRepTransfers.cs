using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brRepTransfers
    {
        #region RepTransTPend
        public async Task<List<EdlERP.rpTransTPend>> RepTransTPend(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpTransTPend> oCollection = new List<EdlERP.rpTransTPend>();
            try
            {
                DalERP.daRepTransfers oDal = new DalERP.daRepTransfers();
                DataTable dt = await oDal.RepTransTPend(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransTPend oEntity = new EdlERP.rpTransTPend();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankDate = (DateTime)dr["BankDate"];
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Received = dr["Received"].ToString().Trim();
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

        #region RepTransTBook
        public async Task<List<EdlERP.rpTransTBook>> RepTransTBook(int BankID, int CustomerID, int SPersonID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpTransTBook> oCollection = new List<EdlERP.rpTransTBook>();
            try
            {
                DalERP.daRepTransfers oDal = new DalERP.daRepTransfers();
                DataTable dt = await oDal.RepTransTBook(BankID, CustomerID, SPersonID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransTBook oEntity = new EdlERP.rpTransTBook();
                    oEntity.BankDate = (DateTime)dr["BankDate"];
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.DocO = dr["DocO"].ToString().Trim();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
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

        #region RepTransPBook
        public async Task<List<EdlERP.rpTransPBook>> RepTransPBook(int BankID, 
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpTransPBook> oCollection = new List<EdlERP.rpTransPBook>();
            try
            {
                DalERP.daRepTransfers oDal = new DalERP.daRepTransfers();
                DataTable dt = await oDal.RepTransPBook(BankID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransPBook oEntity = new EdlERP.rpTransPBook();
                    oEntity.DocDate = (DateTime)dr["DocDate"];
                    oEntity.RegDate = (DateTime)dr["RegDate"];
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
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

        #region RepTransPFReg
        public async Task<List<EdlERP.rpTransPBook>> RepTransPFReg(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpTransPBook> oCollection = new List<EdlERP.rpTransPBook>();
            try
            {
                DalERP.daRepTransfers oDal = new DalERP.daRepTransfers();
                DataTable dt = await oDal.RepTransPFReg(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransPBook oEntity = new EdlERP.rpTransPBook();
                    oEntity.DocDate = (DateTime)dr["DocDate"];
                    oEntity.RegDate = (DateTime)dr["RegDate"];
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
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

        #region RepTransPSupp
        public async Task<List<EdlERP.rpTransPSupp>> RepTransPSupp(int BankID, int SupplierID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpTransPSupp> oCollection = new List<EdlERP.rpTransPSupp>();
            try
            {
                DalERP.daRepTransfers oDal = new DalERP.daRepTransfers();
                DataTable dt = await oDal.RepTransPSupp(BankID, SupplierID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransPSupp oEntity = new EdlERP.rpTransPSupp();
                    oEntity.DocDate = (DateTime)dr["DocDate"];
                    oEntity.RegDate = (DateTime)dr["RegDate"];
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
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

        #region RepTransPSReg
        public async Task<List<EdlERP.rpTransPSupp>> RepTransPSReg(int BankID, int SupplierID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.rpTransPSupp> oCollection = new List<EdlERP.rpTransPSupp>();
            try
            {
                DalERP.daRepTransfers oDal = new DalERP.daRepTransfers();
                DataTable dt = await oDal.RepTransPSReg(BankID, SupplierID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransPSupp oEntity = new EdlERP.rpTransPSupp();
                    oEntity.DocDate = (DateTime)dr["DocDate"];
                    oEntity.RegDate = (DateTime)dr["RegDate"];
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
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
    }
}
