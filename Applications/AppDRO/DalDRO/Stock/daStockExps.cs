using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daStockExps
    {
        #region RepStockExpsPro
        public DataTable RepStockExpsPro(string ExpIni, string ExpEnd,
            int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID, 
            int ProdGroupID, int ProductID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockExpsPro]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@ExpIni", SqlDbType.Char,4).Value = ExpIni;
                oCmd.Parameters.Add("@ExpEnd", SqlDbType.Char,4).Value = ExpEnd;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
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

        #region RepStockExpsSer
        public DataTable RepStockExpsSer(string ExpIni, string ExpEnd,
            int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, int ProductID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockExpsSer]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@ExpIni", SqlDbType.Char, 4).Value = ExpIni;
                oCmd.Parameters.Add("@ExpEnd", SqlDbType.Char, 4).Value = ExpEnd;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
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

