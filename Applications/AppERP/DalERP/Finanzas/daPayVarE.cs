using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Finanzas
{
    public class daPayVarE : Bdl256.bdINPC
    {
        public daPayVarE()
        {
            spGetList = "[sal].[uspGetPayVarE]";
            spGetData = "[sal].[uspGetDocsPayVarE]";
            spAddData = "[sal].[uspAddDocsPayVarE]";
            spUpdData = "[sal].[uspUpdDocsPayVarE]";
            spDelData = "[sal].[uspDelDocsPayVarE]";
            spActData = "[sal].[uspActDocsPayVarE]";
        }

        #region GetExpensesDoc
        public DataTable GetExpensesDoc(string DocTyp, int DocID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[fin].[uspGetExpensesDoc]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("DocTyp", SqlDbType.Char, 2).Value = DocTyp;
                oCmd.Parameters.Add("DocID", SqlDbType.Int).Value = DocID;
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
