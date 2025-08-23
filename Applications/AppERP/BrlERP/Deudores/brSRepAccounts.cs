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
    public class brRepAccounts
    {
        #region RepAccountsPen
        public async Task<List<EdlERP.Deudores.rpAccountPen>> RepAccountsPen(int RepType,
            int CustomerID, int InvTypeID, int SPersonID, int GroupID, int CustTypeID,
            int ProvinceID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlERP.Deudores.rpAccountPen> oCollection = new List<EdlERP.Deudores.rpAccountPen>();
            try
            {
                DalERP.Deudores.daRepAccounts oDal = new DalERP.Deudores.daRepAccounts();
                DataTable dt = await oDal.RepData(RepType, CustomerID, InvTypeID, SPersonID,
                    GroupID, CustTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpAccountPen oEntity = new EdlERP.Deudores.rpAccountPen();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.TolDate = Bdl256.fnHelper.ConvertToDateTime(dr["TolDate"]);
                    oEntity.DueDays = Bdl256.fnHelper.ConvertToInt32(dr["DueDays"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountDeu = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeu"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.AmountFin = oEntity.AmountDeu - Math.Round(oEntity.AmountDeu * oEntity.DiscFinc / 100, 2);
                    oEntity.DaysCre = Convert.ToInt32((oEntity.FinDate - oEntity.DueDate).TotalDays);
                    oEntity.DaysTol = Convert.ToInt32((oEntity.TolDate - oEntity.FinDate).TotalDays);
                    oEntity.DaysPlz= oEntity.DueDays > 0 ? oEntity.DueDays.ToString("###") : "";
                    if(string.IsNullOrEmpty(oEntity.DaysPlz))
                        oEntity.DaysPlz = oEntity.DaysCre > 0 ? oEntity.DaysCre.ToString("###") : "";
                    else
                        oEntity.DaysPlz = oEntity.DaysPlz + (oEntity.DaysCre > 0 ? "+" + oEntity.DaysCre.ToString("###") : "");
                    if (string.IsNullOrEmpty(oEntity.DaysPlz))
                        oEntity.DaysPlz = oEntity.DaysTol > 0 ? oEntity.DaysTol.ToString("###") : "";
                    else
                        oEntity.DaysPlz = oEntity.DaysPlz + (oEntity.DaysTol > 0 ? "+" + oEntity.DaysTol.ToString("###") : "");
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
        public async Task<List<EdlERP.Deudores.rpAccountBal>> RepAccountsBal(int RepType,
            int CustomerID, int InvTypeID, int SPersonID, int GroupID, int CustTypeID,
            int ProvinceID, DateTime DateIni, DateTime DateEnd, 
            string UserLog, CancellationToken token)
        {
            List<EdlERP.Deudores.rpAccountBal> oCollection = new List<EdlERP.Deudores.rpAccountBal>();
            try
            {
                DalERP.Deudores.daRepAccounts oDal = new DalERP.Deudores.daRepAccounts();
                DataTable dt = await oDal.RepData(RepType, CustomerID, InvTypeID, SPersonID,
                    GroupID, CustTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpAccountBal oEntity = new EdlERP.Deudores.rpAccountBal();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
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
        public async Task<List<EdlERP.Deudores.rpAccountSum>> RepAccountsSum(int RepType,
            int CustomerID, int InvTypeID, int SPersonID, int GroupID, int CustTypeID, int ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog, CancellationToken token)
        {
            List<EdlERP.Deudores.rpAccountSum> oCollection = new List<EdlERP.Deudores.rpAccountSum>();
            try
            {
                DalERP.Deudores.daRepAccounts oDal = new DalERP.Deudores.daRepAccounts();
                DataTable dt = await oDal.RepData(RepType, CustomerID, InvTypeID, SPersonID,
                    GroupID, CustTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog, token);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.rpAccountSum oEntity = new EdlERP.Deudores.rpAccountSum();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.InvTypeName = dr["InvTypeName"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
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
