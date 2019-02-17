using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daStockProducts
    {
        #region RepStockUniWgBat
        public DataTable RepStockUniWgBat(int Report, int Filter, 
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID, 
            int ProdGroupID, string DateIni, string DateEnd, 
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockUniWgBat]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockUniWhBat
        public DataTable RepStockUniWhBat(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockUniWhBat]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockUniWgExp
        public DataTable RepStockUniWgExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockUniWgExp]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockUniWhExp
        public DataTable RepStockUniWhExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockUniWhExp]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockUniWgPro
        public DataTable RepStockUniWgPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockUniWgPro]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockUniWhPro
        public DataTable RepStockUniWhPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockUniWhPro]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockValWgBat
        public DataTable RepStockValWgBat(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockValWgBat]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockValWhBat
        public DataTable RepStockValWhBat(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockValWhBat]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockValWgExp
        public DataTable RepStockValWgExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockValWgExp]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockValWhExp
        public DataTable RepStockValWhExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockValWhExp]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockValWgPro
        public DataTable RepStockValWgPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockValWgPro]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockValWhPro
        public DataTable RepStockValWhPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WareHID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int ProdGroupID, string DateIni, string DateEnd,
            string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockValWhPro]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@WareHID", SqlDbType.Int).Value = WareHID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                oCmd.Parameters.Add("@ProdGroupID", SqlDbType.Int).Value = ProdGroupID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepStockMovProdB
        public DataTable RepStockMovProdB(int ProductID, int BatchID, 
            int StockID, string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sto].[uspRepStockMovProdB]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

