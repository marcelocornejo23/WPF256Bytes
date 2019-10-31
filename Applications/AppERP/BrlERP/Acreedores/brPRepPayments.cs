using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Acreedores
{
    public class brRepPayments
    {
        #region RepPaymentsDet
        public List<EdlERP.Acreedores.rpPaymentDet> RepPaymentsDet(int SupplierID, int InvTypeID,
            int GroupID, int SuppTypeID, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Acreedores.rpPaymentDet> oCollection = new List<EdlERP.Acreedores.rpPaymentDet>();
            try
            {
                DalERP.Acreedores.daRepPayments oDal = new DalERP.Acreedores.daRepPayments();
                DataTable dt = oDal.RepData(1, SupplierID, InvTypeID,
                    GroupID, SuppTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpPaymentDet oEntity = new EdlERP.Acreedores.rpPaymentDet();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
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
        public List<EdlERP.Acreedores.rpPaymentSum> RepPaymentsSum(int SupplierID, int InvTypeID,
            int GroupID, int SuppTypeID, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Acreedores.rpPaymentSum> oCollection = new List<EdlERP.Acreedores.rpPaymentSum>();
            try
            {
                DalERP.Acreedores.daRepPayments oDal = new DalERP.Acreedores.daRepPayments();
                DataTable dt = oDal.RepData(2, SupplierID, InvTypeID,
                    GroupID, SuppTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpPaymentSum oEntity = new EdlERP.Acreedores.rpPaymentSum();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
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
        public List<EdlERP.Acreedores.rpPaymentMen> RepPaymentsMen(int SupplierID, int InvTypeID,
            int GroupID, int SuppTypeID, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Acreedores.rpPaymentMen> oCollection = new List<EdlERP.Acreedores.rpPaymentMen>();
            try
            {
                DalERP.Acreedores.daRepPayments oDal = new DalERP.Acreedores.daRepPayments();
                DataTable dt = oDal.RepData(3, SupplierID, InvTypeID,
                    GroupID, SuppTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpPaymentMen oEntity = new EdlERP.Acreedores.rpPaymentMen();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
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
