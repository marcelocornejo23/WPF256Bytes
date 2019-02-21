using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daCash : Bdl256.bdINPC
    {
        public daCash()
        {
            spGetList = "[fin].[uspGetCashList]";
            spGetData = "[fin].[uspGetCrudCash]";
            spAddData = "[fin].[uspAddCrudCash]";
            spUpdData = "[fin].[uspUpdCrudCash]";
            spDelData = "[fin].[uspDelCrudCash]";
            spActData = "[fin].[uspActCrudCash]";
        }

        #region GetList
        public DataTable GetList(string SearchText, bool SearchByID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[fin].[uspGetCash]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
                oCmd.Parameters.Add("@SearchByID", SqlDbType.Bit).Value = SearchByID;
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

    public class daDocCash : Bdl256.bdDocEnt
    {
        public daDocCash()
        {
            spGetData = "[fin].[uspGetCrudCash]";
            spUpdData = "[fin].[uspUpdDocsCash]";
        }
    }
}

