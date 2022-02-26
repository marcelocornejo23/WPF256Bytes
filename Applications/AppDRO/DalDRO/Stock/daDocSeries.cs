using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daDocSeries
    {
        #region GetSeries
        public DataTable GetSeries(string Doc, int DocID, string UserLog)
        {
            string SpName = "[sto].[uspGetDocsVarSerialsDetail]";
            switch (Doc)
            {
                case "IC":
                case "IN":
                case "ID":
                    SpName = "[sto].[uspGetDocsIngSerialsDetail]";
                    break;
                case "RC":
                    SpName = "[sto].[uspGetDocsRecSerialsDetail]";
                    break;
                case "FC":
                    SpName = "[sto].[uspGetDocsFacSerialsDetail]";
                    break;
                case "OS":
                    SpName = "[sto].[uspGetDocsSerSerialsDetail]";
                    break;
            }
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("Doc", SqlDbType.Char, 2).Value = Doc;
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
        #endregion    }
    }
}
