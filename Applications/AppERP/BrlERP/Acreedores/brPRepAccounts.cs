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
    public class brRepAccounts
    {
        #region RepAccountsPen
        public async Task<List<EdlERP.Acreedores.rpAccountPen>> RepAccountsPen(int RepType,
            int SupplierID, int InvTypeID, int GroupID, int SuppTypeID,
            int ProvinceID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlERP.Acreedores.rpAccountPen> oCollection = new List<EdlERP.Acreedores.rpAccountPen>();
            try
            {
                DalERP.Acreedores.daRepAccounts oDal = new DalERP.Acreedores.daRepAccounts();
                DataTable dt = await oDal.RepData(RepType, SupplierID, InvTypeID,
                    GroupID, SuppTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpAccountPen oEntity = new EdlERP.Acreedores.rpAccountPen();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.DueDays = Bdl256.fnHelper.ConvertToInt32(dr["DueDays"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SuppInvID = Bdl256.fnHelper.ConvertToInt32(dr["SuppInvID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountFin = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeu"]);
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
        public async Task<List<EdlERP.Acreedores.rpAccountBal>> RepAccountsBal(int RepType,
            int SupplierID, int InvTypeID, int GroupID, int SuppTypeID,
            int ProvinceID,DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlERP.Acreedores.rpAccountBal> oCollection = new List<EdlERP.Acreedores.rpAccountBal>();
            try
            {
                DalERP.Acreedores.daRepAccounts oDal = new DalERP.Acreedores.daRepAccounts();
                DataTable dt = await oDal.RepData(RepType, SupplierID, InvTypeID,
                    GroupID, SuppTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpAccountBal oEntity = new EdlERP.Acreedores.rpAccountBal();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.AmountDeb = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeb"]);
                    oEntity.AmountHab = Bdl256.fnHelper.ConvertToDecimal(dr["AmountHab"]);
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
        public async Task<List<EdlERP.Acreedores.rpAccountSum>> RepAccountsSum(int RepType,
            int SupplierID, int InvTypeID, int GroupID, int SuppTypeID, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Acreedores.rpAccountSum> oCollection = new List<EdlERP.Acreedores.rpAccountSum>();
            try
            {
                DalERP.Acreedores.daRepAccounts oDal = new DalERP.Acreedores.daRepAccounts();
                DataTable dt = await oDal.RepData(RepType, SupplierID, InvTypeID,
                    GroupID, SuppTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Acreedores.rpAccountSum oEntity = new EdlERP.Acreedores.rpAccountSum();
                    oEntity.SupplierID = Bdl256.fnHelper.ConvertToInt32(dr["SupplierID"]);
                    oEntity.SupplierName = dr["SupplierName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SuppTypeName = dr["SuppTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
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
    }
}
