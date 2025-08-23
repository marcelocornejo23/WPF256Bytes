using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace BrlERP.Deudores
{
    public class brRepInvoices
    {
        #region RepInvoicesDet
        public async Task<List<EdlERP.Deudores.rpInvoiceDet>> RepInvoicesDet(int CustomerID,
            int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,string Doc, string StdID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Deudores.rpInvoiceDet> oCollection = new List<EdlERP.Deudores.rpInvoiceDet>();
            try
            {
                DalERP.Deudores.daRepInvoices oDal = new DalERP.Deudores.daRepInvoices();
                DataTable dt = await oDal.RepData(1, CustomerID, InvTypeID, SPersonID,
                    GroupID, CustTypeID, ProvinceID, Doc, StdID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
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
    }
}
