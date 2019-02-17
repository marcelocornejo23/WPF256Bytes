using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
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

        #region RepData
        public DataTable RepData(int UserGroupID, int UserLevelID,
            int PadID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspRepPermissionGroups]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserGroupID", SqlDbType.TinyInt).Value = UserGroupID;
                oCmd.Parameters.Add("@UserLevelID", SqlDbType.TinyInt).Value = UserLevelID;
                oCmd.Parameters.Add("@PadID", SqlDbType.TinyInt).Value = PadID;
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
    public class daPermissions : Bdl256.bdRegs
    {
        public daPermissions()
        {
            spGetData = "[dbo].[uspGetRegsPermissions]";
            spUpdData = "[dbo].[uspUpdRegsPermissions]";
        }
        #region RepData
        public DataTable RepData(int UserID, int UserGroupID, int UserLevelID,
            int PadID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspRepPermissions]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserID", SqlDbType.TinyInt).Value = UserID;
                oCmd.Parameters.Add("@UserGroupID", SqlDbType.TinyInt).Value = UserGroupID;
                oCmd.Parameters.Add("@UserLevelID", SqlDbType.TinyInt).Value = UserLevelID;
                oCmd.Parameters.Add("@PadID", SqlDbType.TinyInt).Value = PadID;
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
