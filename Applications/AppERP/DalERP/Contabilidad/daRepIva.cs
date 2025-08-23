using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace DalERP
{
    public class daRepIva
    {
        #region RepIva
        public async Task<DataTable> RepData(int Report, string DateIni, string DateEnd, string UserLog,  CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                    case 4:
                        SpName = "[acc].[uspRepIvaVenDet]";
                        break;
                    case 1:
                    case 5:
                        SpName = "[acc].[uspRepIvaComDet]";
                        break;
                    case 2:
                        SpName = "[acc].[uspRepIvaVenMen]";
                        break;
                    case 3:
                        SpName = "[acc].[uspRepIvaComMen]";
                        break;
                    case 6:
                        SpName = "[acc].[uspRepIvaSiap]";
                        break;
                    case 7:
                        SpName = "[acc].[uspRepIvaVenIns]";
                        break;
                    case 8:
                        SpName = "[acc].[uspRepIvaComIns]";
                        break;
                }
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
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
