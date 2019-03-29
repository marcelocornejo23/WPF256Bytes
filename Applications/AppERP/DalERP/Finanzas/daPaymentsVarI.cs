using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Finanzas
{
    public class daPaymentsVarI : Bdl256.bdINPC
    {
        public daPaymentsVarI()
        {
            spGetList = "[fin].[uspGetPaymentsVarI]";
            spGetData = "[fin].[uspGetDocsPaymentsVarI]";
            spAddData = "[fin].[uspAddDocsPaymentsVarI]";
            spUpdData = "[fin].[uspUpdDocsPaymentsVarI]";
            spDelData = "[fin].[uspDelDocsPaymentsVarI]";
            spActData = "[fin].[uspActDocsPaymentsVarI]";
        }

        #region GetExpensesDoc
        public DataTable GetExpensesDoc(string DocTyp, int DocID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[fin].[uspGetExpensesDoc]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("DocTyp", SqlDbType.Char, 2).Value = DocTyp;
                oCmd.Parameters.Add("DocID", SqlDbType.Int).Value = DocID;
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

        #region AddData
        public string AddData(string XmlPath, string XmlEntity,
            string XmlPathChecT, string XmlPathTranT, string XmlPathCashs,
            string XmlPathEntry, string XmlPathExpenses, string UserLog)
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
                oCmd.Parameters.Add("@XmlPathChecT", SqlDbType.VarChar).Value = XmlPathChecT;
                oCmd.Parameters.Add("@XmlPathTranT", SqlDbType.VarChar).Value = XmlPathTranT;
                oCmd.Parameters.Add("@XmlPathCashs", SqlDbType.VarChar).Value = XmlPathCashs;
                oCmd.Parameters.Add("@XmlPathEntry", SqlDbType.VarChar).Value = XmlPathEntry;
                oCmd.Parameters.Add("@XmlPathExpenses", SqlDbType.VarChar).Value = XmlPathExpenses;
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
            string XmlPathChecT, string XmlPathTranT, string XmlPathCashs,
            string XmlPathEntry, string XmlPathExpenses, string UserLog)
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
                oCmd.Parameters.Add("@XmlPathChecT", SqlDbType.VarChar).Value = XmlPathChecT;
                oCmd.Parameters.Add("@XmlPathTranT", SqlDbType.VarChar).Value = XmlPathTranT;
                oCmd.Parameters.Add("@XmlPathCashs", SqlDbType.VarChar).Value = XmlPathCashs;
                oCmd.Parameters.Add("@XmlPathEntry", SqlDbType.VarChar).Value = XmlPathEntry;
                oCmd.Parameters.Add("@XmlPathExpenses", SqlDbType.VarChar).Value = XmlPathExpenses;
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
    }
}
