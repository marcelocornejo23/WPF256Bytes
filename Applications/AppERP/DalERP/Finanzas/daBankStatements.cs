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
            string XmlPathTranP, string XmlPathEntry, string UserLog)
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
                oCmd.Parameters.Add("@XmlPathTranP", SqlDbType.VarChar).Value = XmlPathTranP;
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
            string XmlPathTranP, string XmlPathEntry, string UserLog)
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
                oCmd.Parameters.Add("@XmlPathTranP", SqlDbType.VarChar).Value = XmlPathTranP;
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


        #region GetDataByDocID
        public DataTable GetDataByDocID(string Type, int DocID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch(Type)
                {
                    case "BankB":
                        SpName = "[fin].[uspGetBSBankBkDocID]";
                        break;
                    case "CashD":
                        SpName = "[fin].[uspGetBSCashDpDocID]";
                        break;
                    case "ChecP":
                        SpName = "[fin].[uspGetBSCheckPDocID]";
                        break;
                    case "ChecT":
                        SpName = "[fin].[uspGetBSCheckTDocID]";
                        break;
                    case "Expen":
                        SpName = "[fin].[uspGetBSExpensDocID]";
                        break;
                    case "TranF":
                        SpName = "[fin].[uspGetBSTransFDocID]";
                        break;
                    case "TranP":
                        SpName = "[fin].[uspGetBSTransPDocID]";
                        break;
                    case "TranT":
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
