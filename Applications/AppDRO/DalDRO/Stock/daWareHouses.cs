using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daWareHouses : Bdl256.bdINPC
    {
        public daWareHouses()
        {
            spGetList = "[sto].[uspGetWareHouses]";
            spGetData = "[sto].[uspGetCrudWareHouses]";
            spAddData = "[sto].[uspAddCrudWareHouses]";
            spUpdData = "[sto].[uspUpdCrudWareHouses]";
            spDelData = "[sto].[uspDelCrudWareHouses]";
            spActData = "[sto].[uspActCrudWareHouses]";
        }

        #region GetList
        public DataTable GetList(string SearchText, bool SearchByID,
            int StockID, int ProductID, int BatchID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspGetWareHousesStock]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
                oCmd.Parameters.Add("@SearchByID", SqlDbType.Bit).Value = SearchByID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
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

