using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Acreedores
{
    public class brRepInvoices
    {
        #region RepInvoicesDet
        public List<EdlERP.Acreedores.rpInvoiceDet> RepInvoicesDet(
            int SupplierID, int InvTypeID, int PayTypeID,
            int SuppGroupID, int SuppTypeID, string ProvinceID, string Doc,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Acreedores.rpInvoiceDet> oCollection = new List<EdlERP.Acreedores.rpInvoiceDet>();
            try
            {
                DalERP.Acreedores.daRepInvoices oDal = new DalERP.Acreedores.daRepInvoices();
                DataTable dt = oDal.RepData(1, SupplierID, InvTypeID, PayTypeID,
                    SuppGroupID, SuppTypeID, ProvinceID, Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpInvoiceDet oEntity = new EdlERP.Acreedores.rpInvoiceDet();
                    oEntity.DocDate= Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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

        #region RepInvoicesSum
        public List<EdlERP.Acreedores.rpInvoiceSum> RepInvoicesSum(
            int SupplierID, int InvTypeID, int PayTypeID,
            int SuppGroupID, int SuppTypeID, string ProvinceID, string Doc,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Acreedores.rpInvoiceSum> oCollection = new List<EdlERP.Acreedores.rpInvoiceSum>();
            try
            {
                DalERP.Acreedores.daRepInvoices oDal = new DalERP.Acreedores.daRepInvoices();
                DataTable dt = oDal.RepData(2, SupplierID, InvTypeID, PayTypeID,
                    SuppGroupID, SuppTypeID, ProvinceID, Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpInvoiceSum oEntity = new EdlERP.Acreedores.rpInvoiceSum();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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

        #region RepInvoicesMen
        public List<EdlERP.Acreedores.rpInvoiceMen> RepInvoicesMen(
            int SupplierID, int InvTypeID, int PayTypeID,
            int SuppGroupID, int SuppTypeID, string ProvinceID, string Doc,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.Acreedores.rpInvoiceMen> oCollection = new List<EdlERP.Acreedores.rpInvoiceMen>();
            try
            {
                DalERP.Acreedores.daRepInvoices oDal = new DalERP.Acreedores.daRepInvoices();
                DataTable dt = oDal.RepData(3, SupplierID, InvTypeID, PayTypeID,
                    SuppGroupID, SuppTypeID, ProvinceID, Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpInvoiceMen oEntity = new EdlERP.Acreedores.rpInvoiceMen();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.InvTypeID = Bdl256.fnHelper.ConvertToInt32(dr["InvTypeID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SuppTypeID = Bdl256.fnHelper.ConvertToInt32(dr["SuppTypeID"]);
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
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
