using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalERP.Acreedores
{
    public class daRegsSupplierGroupsUserAcc : Bdl256.bdRegs
    {
        public daRegsSupplierGroupsUserAcc()
        {
            spGetData = "[pur].[uspGetRegsSupplierGroupsUserAccess]";
            spUpdData = "[pur].[uspUpdRegsSupplierGroupsUserAccess]";
        }

        #region GetData
        public DataTable GetData(int UserID, int SUserID, int GroupTypeID, string UserLog)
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
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                oCmd.Parameters.Add("@GroupTypeID", SqlDbType.Int).Value = GroupTypeID;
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

    public class daRegsSupplierGroupsProfAcc : Bdl256.bdRegs
    {
        public daRegsSupplierGroupsProfAcc()
        {
            spGetData = "[pur].[uspGetRegsSupplierGroupsProfAccess]";
            spUpdData = "[pur].[uspUpdRegsSupplierGroupsProfAccess]";
        }

        #region GetData
        public DataTable GetData(int UserGroupID, int UserProfileID, int SUserGroupID, int SUserProfileID, int GroupTypeID, string UserLog)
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
                oCmd.Parameters.Add("@GroupTypeID", SqlDbType.Int).Value = GroupTypeID;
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

        #region UpdData
        public int UpdData(int UserGroupID, int UserProfileID, string XmlPath, string XmlCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(spUpdData, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserGroupID", SqlDbType.Int).Value = UserGroupID;
                oCmd.Parameters.Add("@UserProfileID", SqlDbType.Int).Value = UserProfileID;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlCollection", SqlDbType.NVarChar).Value = XmlCollection;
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
