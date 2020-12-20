using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO.Compras
{
    public class daProducts
    {
        #region GetProdsAlt
        public DataTable GetProdsAlt(int SupplierID, int FacTypeID, int DesID, int ProductID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspGetProductsAlt]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("SupplierID", SqlDbType.Int).Value = SupplierID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("ProductID", SqlDbType.Int).Value = ProductID;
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

        #region GetProdsDrg
        public DataTable GetProdsDrg(int SupplierID, int FacTypeID, int DesID, int DrugID,
            string Power, int MUnitID, int DosageID, int LaboratoryID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspGetProductsDrg]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("SupplierID", SqlDbType.Int).Value = SupplierID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("Power", SqlDbType.VarChar, 20).Value = Power;
                oCmd.Parameters.Add("MUnitID", SqlDbType.Int).Value = MUnitID;
                oCmd.Parameters.Add("DosageID", SqlDbType.Int).Value = DosageID;
                oCmd.Parameters.Add("LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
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

        #region GetProdsLab
        public DataTable GetProdsLab(int LaboratoryID, string SearchText, bool SearchByID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[pur].[uspGetProductsLab]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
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

        #region GetProdPriceStock
        public DataTable GetProdPriceStock(int ProductID,
            int EntityID, int FacTypeID, int FacItemID, int DesID,
            int StockID, string ExpDate, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetProdPriceStock]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("EntityID", SqlDbType.Int).Value = EntityID;
                oCmd.Parameters.Add("FacTypeID", SqlDbType.Int).Value = FacTypeID;
                oCmd.Parameters.Add("FacItemID", SqlDbType.Int).Value = FacItemID;
                oCmd.Parameters.Add("DesID", SqlDbType.Int).Value = DesID;
                oCmd.Parameters.Add("StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@ExpDate", SqlDbType.VarChar).Value = ExpDate;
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
