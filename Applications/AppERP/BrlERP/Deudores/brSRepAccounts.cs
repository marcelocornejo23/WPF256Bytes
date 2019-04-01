using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brRepAccounts
    {
        #region RepAccountsPen
        public List<EdlERP.Deudores.rpAccountPen> RepAccountsPen(
            int CustomerID, int CustGroupID, int CustTypeID, 
            string ProvinceID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Deudores.rpAccountPen> oCollection = new List<EdlERP.Deudores.rpAccountPen>();
            try
            {
                DalERP.Deudores.daRepAccounts oDal = new DalERP.Deudores.daRepAccounts();
                DataTable dt = oDal.RepData(1, CustomerID, 
                    CustGroupID, CustTypeID, ProvinceID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpAccountPen oEntity = new EdlERP.Deudores.rpAccountPen();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountDeu = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeu"]);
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

        #region RepAccountsBal
        public List<EdlERP.Deudores.rpAccountBal> RepAccountsBal(
            int CustomerID, int CustGroupID, int CustTypeID,
            string ProvinceID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Deudores.rpAccountBal> oCollection = new List<EdlERP.Deudores.rpAccountBal>();
            try
            {
                DalERP.Deudores.daRepAccounts oDal = new DalERP.Deudores.daRepAccounts();
                DataTable dt = oDal.RepData(1, CustomerID,
                    CustGroupID, CustTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpAccountBal oEntity = new EdlERP.Deudores.rpAccountBal();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.AmountDeb = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeb"]);
                    oEntity.AmountHab = Bdl256.fnHelper.ConvertToDecimal(dr["AmountHab"]);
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

        #region RepAccountsSum
        public List<EdlERP.Deudores.rpAccountSum> RepAccountsSum(
            int CustomerID, int CustGroupID, int CustTypeID, string ProvinceID, 
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Deudores.rpAccountSum> oCollection = new List<EdlERP.Deudores.rpAccountSum>();
            try
            {
                DalERP.Deudores.daRepAccounts oDal = new DalERP.Deudores.daRepAccounts();
                DataTable dt = oDal.RepData(2, CustomerID, 
                    CustGroupID, CustTypeID, ProvinceID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpAccountSum oEntity = new EdlERP.Deudores.rpAccountSum();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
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
