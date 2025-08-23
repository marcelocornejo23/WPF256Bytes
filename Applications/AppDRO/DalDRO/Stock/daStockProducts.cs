using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace DalDRO
{
    public class daStockProducts
    {
        #region RepStockUniWgBat
        public async Task<DataTable> RepStockUniWgBat(int Report, int Filter, 
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID, 
            int GroupID, string DateIni, string DateEnd, 
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockUniWgBat]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region RepStockUniWhBat
        public async Task<DataTable> RepStockUniWhBat(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockUniWhBat]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion 

        #region RepStockUniWgExp
        public async Task<DataTable> RepStockUniWgExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockUniWgExp]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region RepStockUniWhExp
        public async Task<DataTable> RepStockUniWhExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockUniWhExp]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion 

        #region RepStockUniWgPro
        public async Task<DataTable> RepStockUniWgPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockUniWgPro]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region RepStockUniWhPro
        public async Task<DataTable> RepStockUniWhPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockUniWhPro]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion 

        #region RepStockValWgBat
        public async Task<DataTable> RepStockValWgBat(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockValWgBat]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region RepStockValWhBat
        public async Task<DataTable> RepStockValWhBat(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockValWhBat]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion 

        #region RepStockValWgExp
        public async Task<DataTable> RepStockValWgExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockValWgExp]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region RepStockValWhExp
        public async Task<DataTable> RepStockValWhExp(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockValWhExp]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion 

        #region RepStockValWgPro
        public async Task<DataTable> RepStockValWgPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockValWgPro]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion

        #region RepStockValWhPro
        public async Task<DataTable> RepStockValWhPro(int Report, int Filter,
            int ProductID, int BatchID, int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, string DateIni, string DateEnd,
            string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockValWhPro]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@Report", SqlDbType.TinyInt).Value = Report;
                    oCmd.Parameters.Add("@Filter", SqlDbType.TinyInt).Value = Filter;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion 

        #region RepStockMovProdB
        public async Task<DataTable> RepStockMovProdB(int ProductID, int BatchID, 
            int StockID, string DateIni, string DateEnd, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockMovProdB]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@BatchID", SqlDbType.Int).Value = BatchID;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                    await oCon.OpenAsync(token);
                    using (SqlDataReader reader = await oCmd.ExecuteReaderAsync(token))
                    {
                        dt.Load(reader);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (SqlException) when (token.IsCancellationRequested)
            {
                throw new OperationCanceledException(token);
            }
            catch
            {
                throw;
            }
            return dt;
        }
        #endregion 
    }
}

