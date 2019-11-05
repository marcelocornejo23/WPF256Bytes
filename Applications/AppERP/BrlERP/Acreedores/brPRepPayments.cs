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
    }
}
