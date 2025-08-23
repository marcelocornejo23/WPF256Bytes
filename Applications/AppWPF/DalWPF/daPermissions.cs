using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DalWPF
{
    public class daPermissionGroups : Bdl256.bdRegs
    {
        public daPermissionGroups()
        {
            spGetData = "[dbo].[uspGetRegsPermissionGroups]";
            spUpdData = "[dbo].[uspUpdRegsPermissionGroups]";
        }

        #region GetData
        public DataTable GetData(int UserGroupID, int UserProfileID, int SUserGroupID, int SUserProfileID, int PadID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetData, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserGroupID", SqlDbType.Int).Value = UserGroupID;
                oCmd.Parameters.Add("@UserProfileID", SqlDbType.Int).Value = UserProfileID;
                oCmd.Parameters.Add("@SUserGroupID", SqlDbType.Int).Value = UserGroupID;
                oCmd.Parameters.Add("@SUserProfileID", SqlDbType.Int).Value = SUserProfileID;
                oCmd.Parameters.Add("@PadID", SqlDbType.Int).Value = PadID;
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

        #region RepData
        public async Task<DataTable> RepData(int UserGroupID, int UserProfileID,
            int PadID, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[dbo].[uspRepPermissionGroups]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@UserGroupID", SqlDbType.TinyInt).Value = UserGroupID;
                    oCmd.Parameters.Add("@UserProfileID", SqlDbType.TinyInt).Value = UserProfileID;
                    oCmd.Parameters.Add("@PadID", SqlDbType.TinyInt).Value = PadID;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion
    }
    public class daPermissions : Bdl256.bdRegs
    {
        public daPermissions()
        {
            spGetData = "[dbo].[uspGetRegsPermissions]";
            spUpdData = "[dbo].[uspUpdRegsPermissions]";
        }

        #region GetData
        public DataTable GetData(int UserID, int SUserID, int PadID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spGetData, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oCmd.Parameters.Add("@SUserID", SqlDbType.Int).Value = SUserID;
                oCmd.Parameters.Add("@PadID", SqlDbType.Int).Value = PadID;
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

        #region GetAdmp
        public DataTable GetAdmp(string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspGetRegsPermisAdmin]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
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

        #region RepData
        public async Task<DataTable> RepData(int UserID, int UserGroupID, int UserProfileID,
            int PadID, bool IsCustom, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[dbo].[uspRepPermissions]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@UserID", SqlDbType.TinyInt).Value = UserID;
                    oCmd.Parameters.Add("@UserGroupID", SqlDbType.TinyInt).Value = UserGroupID;
                    oCmd.Parameters.Add("@UserProfileID", SqlDbType.TinyInt).Value = UserProfileID;
                    oCmd.Parameters.Add("@PadID", SqlDbType.TinyInt).Value = PadID;
                    oCmd.Parameters.Add("@IsCustom", SqlDbType.Bit).Value = IsCustom;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion
    }
}
