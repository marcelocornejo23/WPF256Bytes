using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Xml.Serialization;

namespace DalDRO.Deudores
{
    public class daInvDocs
    {
        #region GetDocsHeaders
        public DataTable GetDocsHeaders(int CustomerID, int InvTypeID, int CustGroupID,
            int CustTypeID, int PayTypeID, string ProvinceID, string Doc,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspRepDocsInvHeaders]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@CustGroupID", SqlDbType.Int).Value = CustGroupID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                oCmd.Parameters.Add("@PayTypeID", SqlDbType.TinyInt).Value = PayTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Char, 2).Value = ProvinceID;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region GetDocsDesDetail
        public DataTable GetDocsDesDetail(int CustomerID, int InvTypeID, int CustGroupID,
            int CustTypeID, int PayTypeID, string ProvinceID, string Doc,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspRepDocsInvDesDetail]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@CustGroupID", SqlDbType.Int).Value = CustGroupID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                oCmd.Parameters.Add("@PayTypeID", SqlDbType.TinyInt).Value = PayTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Char, 2).Value = ProvinceID;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region GetDocsTaxBook
        public DataTable GetDocsTaxBook(int CustomerID, int InvTypeID, int CustGroupID,
            int CustTypeID, int PayTypeID, string ProvinceID, string Doc,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspRepDocsInvTaxBook]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@CustGroupID", SqlDbType.Int).Value = CustGroupID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                oCmd.Parameters.Add("@PayTypeID", SqlDbType.TinyInt).Value = PayTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Char, 2).Value = ProvinceID;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region GetDocsDesCheck
        public DataTable GetDocsDesCheck(int CustomerID, int InvTypeID, int CustGroupID,
            int CustTypeID, int PayTypeID, string ProvinceID, string Doc,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspRepDocsInvDesCheck]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@CustGroupID", SqlDbType.Int).Value = CustGroupID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                oCmd.Parameters.Add("@PayTypeID", SqlDbType.TinyInt).Value = PayTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Char, 2).Value = ProvinceID;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region GetDocsDesProds
        public DataTable GetDocsDesProds(int CustomerID, int InvTypeID, int CustGroupID,
            int CustTypeID, int PayTypeID, string ProvinceID, string Doc,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspRepDocsInvDesProds]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("@CustGroupID", SqlDbType.Int).Value = CustGroupID;
                oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                oCmd.Parameters.Add("@PayTypeID", SqlDbType.TinyInt).Value = PayTypeID;
                oCmd.Parameters.Add("@ProvinceID", SqlDbType.Char, 2).Value = ProvinceID;
                oCmd.Parameters.Add("@Doc", SqlDbType.Char, 2).Value = Doc;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion
    }
}
