using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Deudores
{
    public class daRepCtrlNumsInv
    {
        #region RepData
        public DataTable RepData(string DateIni, string DateEnd, 
            int CbteTipo, int DocPto, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspRepCtrlNumsInv]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                oCmd.Parameters.Add("@CbteTipo", SqlDbType.Int).Value = CbteTipo;
                oCmd.Parameters.Add("@DocPto", SqlDbType.Int).Value = DocPto;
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
