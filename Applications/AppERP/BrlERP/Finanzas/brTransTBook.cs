using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brTransTBook
    {
        #region RepDataPend
        public List<EdlERP.rpTransTPend> RepDataPend(
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpTransTPend> oCollection = new List<EdlERP.rpTransTPend>();
            try
            {
                DalERP.daTransTBook oDal = new DalERP.daTransTBook();
                DataTable dt = oDal.RepDataPend(
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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

        #region RepDataBook
        public List<EdlERP.rpTransTBook> RepDataBook(int CustomerID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpTransTBook> oCollection = new List<EdlERP.rpTransTBook>();
            try
            {
                DalERP.daTransTBook oDal = new DalERP.daTransTBook();
                DataTable dt = oDal.RepDataBook(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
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
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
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
