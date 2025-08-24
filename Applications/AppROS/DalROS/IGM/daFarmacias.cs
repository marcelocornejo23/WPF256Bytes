using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace DalROS.IGM
{
    public class daFarmacias 
    {
        #region RepData
        public async Task<DataTable> RepData(int CodigoLocalidad, int CodigoProvincia, 
            bool ErpVinculado, string UserLog, CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "[igm].[uspRepFarmacias]";
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@CodigoLocalidad", SqlDbType.Int).Value = CodigoLocalidad;
                    oCmd.Parameters.Add("@CodigoProvincia", SqlDbType.Int).Value = CodigoProvincia;
                    oCmd.Parameters.Add("@ErpVinculado", SqlDbType.Bit).Value = ErpVinculado;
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
