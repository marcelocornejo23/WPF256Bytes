using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace Dal256
{
    public class daPrinterTrays : Bdl256.bdINPC
    {
        #region GetList
        public DataTable GetList(string PrintFormName, string UserLog, string ComputerName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[dbo].[uspGetPrinterTrays]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("PrintFormName", SqlDbType.VarChar).Value = PrintFormName;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                oCmd.Parameters.Add("@ComputerName", SqlDbType.VarChar).Value = ComputerName;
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
