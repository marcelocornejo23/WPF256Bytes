using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Dal256
{
    public class daThemes: Bdl256.bdGetCollection
    {
        public daThemes()
        {
            spGetList = "[dbo].[uspGetThemesApp]";
            spGetListById = "[dbo].[uspGetThemeById]";
        }

        #region GetThemeByUser
        public string GetThemeByUser(string UserName)
        {
            string RetVal = "";
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspGetThemeByUser]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserName", SqlDbType.VarChar, 30).Value = UserName;
                SqlParameter parRetVal = new SqlParameter("@RetVal", SqlDbType.VarChar, 40);
                parRetVal.Direction = ParameterDirection.Output;
                oCmd.Parameters.Add(parRetVal);
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                    RetVal = (string)parRetVal.Value;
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
    }
}
