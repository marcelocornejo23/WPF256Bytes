using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brRepInvoices
    {
        #region RepInvoicesDet
        public List<EdlERP.Deudores.rpInvoiceDet> RepInvoicesDet(int CustomerID,
            int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,string Doc,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Deudores.rpInvoiceDet> oCollection = new List<EdlERP.Deudores.rpInvoiceDet>();
            try
            {
                DalERP.Deudores.daRepInvoices oDal = new DalERP.Deudores.daRepInvoices();
                DataTable dt = oDal.RepData(1, CustomerID, InvTypeID, SPersonID,
                    GroupID, CustTypeID, ProvinceID, Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpInvoiceDet oEntity = new EdlERP.Deudores.rpInvoiceDet();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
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

        #region RepInvoicesSum
        public List<EdlERP.Deudores.rpInvoiceSum> RepInvoicesSum(int CustomerID,
            int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,string Doc,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Deudores.rpInvoiceSum> oCollection = new List<EdlERP.Deudores.rpInvoiceSum>();
            try
            {
                DalERP.Deudores.daRepInvoices oDal = new DalERP.Deudores.daRepInvoices();
                DataTable dt = oDal.RepData(2, CustomerID, InvTypeID, SPersonID,
                    GroupID, CustTypeID, ProvinceID, Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpInvoiceSum oEntity = new EdlERP.Deudores.rpInvoiceSum();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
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

        #region RepInvoicesMen
        public List<EdlERP.Deudores.rpInvoiceMen> RepInvoicesMen(int CustomerID,
            int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,string Doc,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Deudores.rpInvoiceMen> oCollection = new List<EdlERP.Deudores.rpInvoiceMen>();
            try
            {
                DalERP.Deudores.daRepInvoices oDal = new DalERP.Deudores.daRepInvoices();
                DataTable dt = oDal.RepData(3, CustomerID, InvTypeID, SPersonID,
                    GroupID, CustTypeID, ProvinceID, Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpInvoiceMen oEntity = new EdlERP.Deudores.rpInvoiceMen();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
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
