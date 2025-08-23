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
    public class daStockExps
    {
        #region RepStockExpsPro
        public async Task<DataTable> RepStockExpsPro(string ExpIni, string ExpEnd,
            int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID, 
            int GroupID, int ProductID, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockExpsPro]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@ExpIni", SqlDbType.Char, 4).Value = ExpIni;
                    oCmd.Parameters.Add("@ExpEnd", SqlDbType.Char, 4).Value = ExpEnd;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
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

        #region RepStockExpsSer
        public async Task<DataTable> RepStockExpsSer(string ExpIni, string ExpEnd,
            int StockID, int WarehID,
            int LaboratoryID, int DrugID, int PTypeID, int CTempID,
            int GroupID, int ProductID, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[sto].[uspRepStockExpsSer]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@ExpIni", SqlDbType.Char, 4).Value = ExpIni;
                    oCmd.Parameters.Add("@ExpEnd", SqlDbType.Char, 4).Value = ExpEnd;
                    oCmd.Parameters.Add("@StockID", SqlDbType.Int).Value = StockID;
                    oCmd.Parameters.Add("@WarehID", SqlDbType.Int).Value = WarehID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.TinyInt).Value = PTypeID;
                    oCmd.Parameters.Add("@CTempID", SqlDbType.TinyInt).Value = CTempID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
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

