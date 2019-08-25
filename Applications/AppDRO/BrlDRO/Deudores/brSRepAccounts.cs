using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlDRO.Deudores
{
    public class brRepAccounts
    {
        #region RepAccountsPen
        public List<EdlDRO.Deudores.rpAccountPen> RepAccountsPen(int RepType,
            int CustomerID, int SPersonID, int CustGroupID, int CustTypeID,
            string ProvinceID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlDRO.Deudores.rpAccountPen> oCollection = new List<EdlDRO.Deudores.rpAccountPen>();
            try
            {
                DalDRO.Deudores.daRepAccounts oDal = new DalDRO.Deudores.daRepAccounts();
                DataTable dt = oDal.RepData(RepType, CustomerID, SPersonID,
                    CustGroupID, CustTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.rpAccountPen oEntity = new EdlDRO.Deudores.rpAccountPen();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.ExpDays = Bdl256.fnHelper.ConvertToInt32(dr["ExpDays"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustInvID = Bdl256.fnHelper.ConvertToInt32(dr["CustInvID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceName = dr["ProvinceName"].ToString().Trim();
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountDeu = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDeu"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.AmountFin = oEntity.AmountDeu - Math.Round(oEntity.AmountDeu * oEntity.DiscFinc / 100, 2);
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
        public List<EdlDRO.Deudores.rpAccountBal> RepAccountsBal(
            int CustomerID, int SPersonID, int CustGroupID, int CustTypeID,
            string ProvinceID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlDRO.Deudores.rpAccountBal> oCollection = new List<EdlDRO.Deudores.rpAccountBal>();
            try
            {
                DalDRO.Deudores.daRepAccounts oDal = new DalDRO.Deudores.daRepAccounts();
                DataTable dt = oDal.RepData(3, CustomerID, SPersonID,
                    CustGroupID, CustTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.rpAccountBal oEntity = new EdlDRO.Deudores.rpAccountBal();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.SubAccount = dr["SubAccount"].ToString().Trim();
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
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
        public List<EdlDRO.Deudores.rpAccountSum> RepAccountsSum(
            int CustomerID, int SPersonID, int CustGroupID, int CustTypeID, string ProvinceID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlDRO.Deudores.rpAccountSum> oCollection = new List<EdlDRO.Deudores.rpAccountSum>();
            try
            {
                DalDRO.Deudores.daRepAccounts oDal = new DalDRO.Deudores.daRepAccounts();
                DataTable dt = oDal.RepData(4, CustomerID, SPersonID,
                    CustGroupID, CustTypeID, ProvinceID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlDRO.Deudores.rpAccountSum oEntity = new EdlDRO.Deudores.rpAccountSum();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CustTypeID = Bdl256.fnHelper.ConvertToInt32(dr["CustTypeID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oEntity.CustTypeName = dr["CustTypeName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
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
