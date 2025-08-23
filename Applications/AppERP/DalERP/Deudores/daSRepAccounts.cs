using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace DalERP.Deudores
{
    public class daRepAccounts
    {
        #region RepAccounts
        public async Task<DataTable> RepData(int Report, int CustomerID, 
            int InvTypeID, int SPersonID,
            int GroupID, int CustTypeID, int ProvinceID,
            string DateIni, string DateEnd, string UserLog,  CancellationToken token)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                        SpName = "[sal].[uspRepAccountsPen]";
                        break;
                    case 1:
                        SpName = "[sal].[uspRepAccountsDue]";
                        break;
                    case 2:
                        SpName = "[sal].[uspRepAccountsTol]";
                        break;
                    case 3:
                        SpName = "[sal].[uspRepAccountsBal]";
                        break;
                    case 4:
                        SpName = "[sal].[uspRepAccountsSum]";
                        break;
                    case 5:
                        SpName = "[sal].[uspRepAccountsHis]";
                        break;
                    case 6:
                        SpName = "[sal].[uspRepAccountsSuh]";
                        break;
                }
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = CustomerID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@InvTypeID", SqlDbType.TinyInt).Value = InvTypeID;
                    oCmd.Parameters.Add("@SPersonID", SqlDbType.TinyInt).Value = SPersonID;
                    oCmd.Parameters.Add("@CustTypeID", SqlDbType.TinyInt).Value = CustTypeID;
                    oCmd.Parameters.Add("@ProvinceID", SqlDbType.TinyInt).Value = ProvinceID;
                    if (Report == 0 || Report == 1 || Report == 2 || Report == 3 || Report == 5)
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
