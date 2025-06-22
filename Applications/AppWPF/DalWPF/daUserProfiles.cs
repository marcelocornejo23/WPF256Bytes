using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalWPF
{
    public class daUserProfiles: Bdl256.bdINPC
    {
        public daUserProfiles()
        {
            spGetList = "[dbo].[uspGetUserProfiles]";
            spGetData = "[dbo].[uspGetCrudUserProfiles]";
            spAddData = "[dbo].[uspAddCrudUserProfiles]";
            spUpdData = "[dbo].[uspUpdCrudUserProfiles]";
            spDelData = "[dbo].[uspDelCrudUserProfiles]";
        }

        #region GetUserProfilesPer
        public DataTable GetUserProfilesPer(string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspGetUserProfilesPer]", oCon);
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

