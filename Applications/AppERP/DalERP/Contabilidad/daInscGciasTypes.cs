using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalERP
{
    public class daInscGciasTypes : Bdl256.bdINPC
    {
        public daInscGciasTypes()
        {
            spGetList = "[acc].[uspGetInscGciasTypes]";
            spGetData = "[acc].[uspGetCrudInscGciasTypes]";
            spAddData = "[acc].[uspAddCrudInscGciasTypes]";
            spUpdData = "[acc].[uspUpdCrudInscGciasTypes]";
            spDelData = "[acc].[uspDelCrudInscGciasTypes]";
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

