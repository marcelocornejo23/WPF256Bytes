using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daGciasRegimenes : Bdl256.bdINPC
    {
        public daGciasRegimenes()
        {
            spGetList = "[acc].[uspGetGciasRegimenes]";
            spGetData = "[acc].[uspGetCrudGciasRegimenes]";
            spAddData = "[acc].[uspAddCrudGciasRegimenes]";
            spUpdData = "[acc].[uspUpdCrudGciasRegimenes]";
            spDelData = "[acc].[uspDelCrudGciasRegimenes]";
        }
    }

    public class daGciasInscTypes
    {
        #region GetList
        public DataTable GetList(string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[acc].[uspGetGciasInscTypes]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar, 20).Value = UserLog;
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

