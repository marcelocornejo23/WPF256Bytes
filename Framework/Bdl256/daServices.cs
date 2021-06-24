using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bdl256.Srv
{
    public class Services
    {
        #region GetServiceParams
        public DataTable GetServiceParams(int ServiceID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetSRVBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspGetServiceParams]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@ServiceID", SqlDbType.Int).Value = ServiceID;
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

        #region UpdServiceLogs
        public string UpdServiceLogs(string XmlPath, string XmlData, string UserLog)
        {
            string RetVal = "";
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetSRVBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspUpdServiceLogs]", oCon);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlData", SqlDbType.NVarChar).Value = XmlData;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                }
                catch (Exception exCmd)
                {
                    RetVal = exCmd.Message;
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

        #region GetServiceProcess
        public DataTable GetServiceProcess(int ServiceID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetSRVBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspGetServiceProcess]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@ServiceID", SqlDbType.Int).Value = ServiceID;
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

        #region AddServiceProcess
        public string AddServiceProcess(string XmlPath, string XmlData, string UserLog)
        {
            string RetVal = "";
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetSRVBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspAddServiceProcess]", oCon);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlData", SqlDbType.NVarChar).Value = XmlData;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                }
                catch (Exception exCmd)
                {
                    RetVal = exCmd.Message;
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

        #region UpdServiceProcess
        public string UpdServiceProcess(string XmlPath, string XmlData, string UserLog)
        {
            string RetVal = "";
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetSRVBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspUpdServiceProcess]", oCon);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlData", SqlDbType.NVarChar).Value = XmlData;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                }
                catch (Exception exCmd)
                {
                    RetVal = exCmd.Message;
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
    }
}
