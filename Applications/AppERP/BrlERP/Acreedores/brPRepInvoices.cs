using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;


namespace BrlERP.Acreedores
{
    public class brRepInvoices
    {
        #region RepInvoicesDet
        public async Task<List<EdlERP.Acreedores.rpInvoiceDet>> RepInvoicesDet(
            int SupplierID, int InvTypeID, 
            int GroupID, int SuppTypeID, int ProvinceID,string Doc,
            DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlERP.Acreedores.rpInvoiceDet> oCollection = new List<EdlERP.Acreedores.rpInvoiceDet>();
            try
            {
                DalERP.Acreedores.daRepInvoices oDal = new DalERP.Acreedores.daRepInvoices();
                DataTable dt = await oDal.RepData(1, SupplierID, InvTypeID, 
                    GroupID, SuppTypeID, ProvinceID, Doc,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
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
