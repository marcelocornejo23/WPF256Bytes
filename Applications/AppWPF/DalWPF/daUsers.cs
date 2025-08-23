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
    public class daUsers : Bdl256.bdINPC
    {
        public daUsers()
        {
            spGetData = "[dbo].[uspGetCrudUsers]";
            spGetList = "[dbo].[uspGetUsers]";
            spAddData = "[dbo].[uspAddCrudUsers]";
            spUpdData = "[dbo].[uspUpdCrudUsers]";
            spDelData = "[dbo].[uspDelCrudUsers]";
            spActData = "[dbo].[uspActCrudUsers]";
            spRepData = "[dbo].[uspRepUsers]";
        }

        #region RepData
        public async Task<DataTable> RepData(int Filter, int UserGroupID, int UserProfileID, 
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(spRepData, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@UserGroupID", SqlDbType.TinyInt).Value = UserGroupID;
                    oCmd.Parameters.Add("@UserProfileID", SqlDbType.TinyInt).Value = UserProfileID;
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

        #region GetUsersPer
        public DataTable GetUsersPer(string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspGetUsersPer]", oCon);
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
    }
}
