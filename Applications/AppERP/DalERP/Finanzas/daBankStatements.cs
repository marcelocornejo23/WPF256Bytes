using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Finanzas
{
    public class daBankStatements : Bdl256.bdINPC
    {
        public daBankStatements()
        {
            spGetList = "[fin].[uspGetBankStatements]";
            spGetData = "[fin].[uspGetDocsBankStatements]";
            spAddData = "[fin].[uspAddDocsBankStatements]";
            spUpdData = "[fin].[uspUpdDocsBankStatements]";
            spDelData = "[fin].[uspDelDocsBankStatements]";
            spActData = "[fin].[uspActDocsBankStatements]";
        }

        #region AddData
        public string AddData(string XmlPath, string XmlEntity,
            string XmlPathBankB, string XmlPathTranP, string XmlPathEntry, string UserLog)
        {
            string RetVal = "";
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spAddData, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathBankB", SqlDbType.VarChar).Value = XmlPathBankB;
                oCmd.Parameters.Add("@XmlPathTranT", SqlDbType.VarChar).Value = XmlPathTranP;
                oCmd.Parameters.Add("@XmlPathEntry", SqlDbType.VarChar).Value = XmlPathEntry;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parRetVal = new SqlParameter("@Retval", SqlDbType.VarChar, 100);
                parRetVal.Direction = ParameterDirection.Output;
                oCmd.Parameters.Add(parRetVal);
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    RetVal = (string)parRetVal.Value;
                    Flag = (int)parReturn.Value;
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
            return RetVal;
        }
        #endregion

        #region UpdData
        public int UpdData(string XmlPath, string XmlEntity,
            string XmlPathBankB, string XmlPathTranP, string XmlPathEntry, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlEntity", SqlDbType.NVarChar).Value = XmlEntity;
                oCmd.Parameters.Add("@XmlPathBankB", SqlDbType.VarChar).Value = XmlPathBankB;
                oCmd.Parameters.Add("@XmlPathTranT", SqlDbType.VarChar).Value = XmlPathTranP;
                oCmd.Parameters.Add("@XmlPathEntry", SqlDbType.VarChar).Value = XmlPathEntry;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                parReturn.Direction = ParameterDirection.ReturnValue;
                oCmd.Parameters.Add(parReturn);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    Flag = (int)parReturn.Value;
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
            return Flag;
        }
        #endregion

        #region GetAmountSIB
        public decimal GetAmountSIB(int BankID, string Date, int DocID, string UserLog)
        {
            decimal RetVal = 0;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[fin].[uspGetBSAmountDate]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@BankID", SqlDbType.Int).Value = BankID;
                oCmd.Parameters.Add("@Date", SqlDbType.Char, 8).Value = Date;
                oCmd.Parameters.Add("@DocID", SqlDbType.Int).Value = DocID;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                SqlParameter parRetVal = new SqlParameter("@Retval", SqlDbType.Money);
                parRetVal.Direction = ParameterDirection.Output;
                oCmd.Parameters.Add(parRetVal);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    RetVal = (decimal)parRetVal.Value;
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
            return RetVal;
        }
        #endregion

        #region GetDataByBankID
        public DataTable GetDataByBankID(string Type, int BankID, 
            int DocID, string Condition, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch(Type)
                {
                    case "CashDp":
                        SpName = "[fin].[uspGetBSCashDpBankID]";
                        break;
                    case "CheckP":
                        SpName = "[fin].[uspGetBSCheckPBankID]";
                        break;
                    case "CheckT":
                        SpName = "[fin].[uspGetBSCheckTBankID]";
                        break;
                    case "Expens":
                        SpName = "[fin].[uspGetBSExpensBankID]";
                        break;
                    case "TransF":
                        SpName = "[fin].[uspGetBSTransFBankID]";
                        break;
                    case "TransP":
                        SpName = "[fin].[uspGetBSTransPBankID]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@BankID", SqlDbType.Int).Value = BankID;
                if (Type != "Expens")
                {
                    oCmd.Parameters.Add("@DocID", SqlDbType.Int).Value = DocID;
                    oCmd.Parameters.Add("@Condition", SqlDbType.VarChar).Value = Condition;
                }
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

        #region GetDataByDate
        public DataTable GetDataByDate(string Type, int BankID, string Date,string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Type)
                {
                    case "CashDp":
                        SpName = "[fin].[uspGetBSCashDpDate]";
                        break;
                    case "CheckP":
                        SpName = "[fin].[uspGetBSCheckPDate]";
                        break;
                    case "CheckT":
                        SpName = "[fin].[uspGetBSCheckTDate]";
                        break;
                    case "TransF":
                        SpName = "[fin].[uspGetBSTransFDate]";
                        break;
                    case "TransP":
                        SpName = "[fin].[uspGetBSTransPDate]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@BankID", SqlDbType.Int).Value = BankID;
                oCmd.Parameters.Add("@Date", SqlDbType.Char, 8).Value = Date;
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

        #region GetDataByDocID
        public DataTable GetDataByDocID(string Type, int DocID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Type)
                {
                    case "BankBk":
                        SpName = "[fin].[uspGetBSBankBkDocID]";
                        break;
                    case "CashDp":
                        SpName = "[fin].[uspGetBSCashDpDocID]";
                        break;
                    case "CheckP":
                        SpName = "[fin].[uspGetBSCheckPDocID]";
                        break;
                    case "CheckT":
                        SpName = "[fin].[uspGetBSCheckTDocID]";
                        break;
                    case "Expens":
                        SpName = "[fin].[uspGetBSExpensDocID]";
                        break;
                    case "TransF":
                        SpName = "[fin].[uspGetBSTransFDocID]";
                        break;
                    case "TransP":
                        SpName = "[fin].[uspGetBSTransPDocID]";
                        break;
                    case "TransT":
                        SpName = "[fin].[uspGetBSTransTDocID]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@DocID", SqlDbType.Int).Value = DocID;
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
