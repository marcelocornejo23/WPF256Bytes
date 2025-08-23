using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace DalERP.Contabilidad
{
    public class daAppFiles
    {
        #region RepData
        public async Task<DataTable> RepData(int Report, int ProvinceID,
            string DateIni, string DateEnd, string UserLog,  CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                        SpName = "[acc].[uspRepPercepcionesActivo]";
                        break;
                    case 1:
                        SpName = "[acc].[uspRepPercepcionesPasivo]";
                        break;
                    case 2:
                        SpName = "[acc].[uspRepRetencionesActivo]";
                        break;
                    case 3:
                        SpName = "[acc].[uspRepRetencionesPasivo]";
                        break;
                    case 4:
                        SpName = "[acc].[uspRepRetencionesGcias]";
                        break;
                    case 5:
                        SpName = "[acc].[uspRepIvaDigitalVentas]";
                        break;
                    case 6:
                        SpName = "[acc].[uspRepIvaDigitalCompras]";
                        break;
                    case 7:
                        SpName = "[acc].[uspRepIvaDigitalVentasAlicuotas]";
                        break;
                    case 8:
                        SpName = "[acc].[uspRepIvaDigitalComprasAlicuotas]";
                        break;
                }
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                    oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                    if (Report < 4)
                        oCmd.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = ProvinceID;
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
