using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Deudores
{
    public class brRepPayments
    {
        #region RepPaymentsDet
        public List<EdlDRO.Deudores.rpPaymentDet> RepPaymentsDet(int CustomerID,
            int SPersonID, int CustGroupID, int CustTypeID, string ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlDRO.Deudores.rpPaymentDet> oCollection = new List<EdlDRO.Deudores.rpPaymentDet>();
            try
            {
                DalDRO.Deudores.daRepPayments oDal = new DalDRO.Deudores.daRepPayments();
                DataTable dt = oDal.RepData(1, CustomerID, SPersonID,
                    CustGroupID, CustTypeID, ProvinceID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.rpPaymentDet oEntity = new EdlDRO.Deudores.rpPaymentDet();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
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

        #region RepPaymentsSum
        public List<EdlDRO.Deudores.rpPaymentSum> RepPaymentsSum(int CustomerID,
            int SPersonID, int CustGroupID, int CustTypeID, string ProvinceID, 
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlDRO.Deudores.rpPaymentSum> oCollection = new List<EdlDRO.Deudores.rpPaymentSum>();
            try
            {
                DalDRO.Deudores.daRepPayments oDal = new DalDRO.Deudores.daRepPayments();
                DataTable dt = oDal.RepData(2, CustomerID, SPersonID,
                    CustGroupID, CustTypeID, ProvinceID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.rpPaymentSum oEntity = new EdlDRO.Deudores.rpPaymentSum();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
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

        #region RepPaymentsMen
        public List<EdlDRO.Deudores.rpPaymentMen> RepPaymentsMen(int CustomerID,
            int SPersonID, int CustGroupID, int CustTypeID, string ProvinceID, 
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlDRO.Deudores.rpPaymentMen> oCollection = new List<EdlDRO.Deudores.rpPaymentMen>();
            try
            {
                DalDRO.Deudores.daRepPayments oDal = new DalDRO.Deudores.daRepPayments();
                DataTable dt = oDal.RepData(3, CustomerID, SPersonID,
                    CustGroupID, CustTypeID, ProvinceID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.rpPaymentMen oEntity = new EdlDRO.Deudores.rpPaymentMen();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.ENE = Bdl256.fnHelper.ConvertToDecimal(dr["ENE"]);
                    oEntity.FEB = Bdl256.fnHelper.ConvertToDecimal(dr["FEB"]);
                    oEntity.MAR = Bdl256.fnHelper.ConvertToDecimal(dr["MAR"]);
                    oEntity.ABR = Bdl256.fnHelper.ConvertToDecimal(dr["ABR"]);
                    oEntity.MAY = Bdl256.fnHelper.ConvertToDecimal(dr["MAY"]);
                    oEntity.JUN = Bdl256.fnHelper.ConvertToDecimal(dr["JUN"]);
                    oEntity.JUL = Bdl256.fnHelper.ConvertToDecimal(dr["JUL"]);
                    oEntity.AGO = Bdl256.fnHelper.ConvertToDecimal(dr["AGO"]);
                    oEntity.SEP = Bdl256.fnHelper.ConvertToDecimal(dr["SEP"]);
                    oEntity.OCT = Bdl256.fnHelper.ConvertToDecimal(dr["OCT"]);
                    oEntity.NOV = Bdl256.fnHelper.ConvertToDecimal(dr["NOV"]);
                    oEntity.DIC = Bdl256.fnHelper.ConvertToDecimal(dr["DIC"]);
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
