using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Threading;

namespace DalERP.Estadisticas
{
    public class daSInvoices
    {
        #region RepSInvoices
        public async Task<DataTable> RepData(int Report, int STypes, 
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,
            string DateIni, string DateEnd, string UserLog,
            CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                        SpName = "[stt].[uspRepSInvoicesSum]";
                        break;
                    case 1:
                        SpName = "[stt].[uspRepSInvoicesMen]";
                        break;
                    case 2:
                        SpName = "[stt].[uspRepSInvoicesWek]";
                        break;
                    case 3:
                        SpName = "[stt].[uspRepSInvoicesWed]";
                        break;
                    case 4:
                        SpName = "[stt].[uspRepSInvoicesDay]";
                        break;
                }
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@STypes", SqlDbType.Int).Value = STypes;
                    oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                    oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                    oCmd.Parameters.Add("@SPersonID", SqlDbType.Int).Value = SPersonID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@CustTypeID", SqlDbType.Int).Value = CustTypeID;
                    oCmd.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = ProvinceID;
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
