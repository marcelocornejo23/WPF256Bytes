using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daProductsInf : Bdl256.baINPC
    {
        #region GetList
        public DataTable GetList(int StockID, int LaboratoryID, int DrugID, string SearchText, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pro].[uspGetProductsInf]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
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

