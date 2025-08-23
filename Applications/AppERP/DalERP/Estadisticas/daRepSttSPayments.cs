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
    public class daSPayments
    {
        #region RepSPayments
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
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsSum]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenSum]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsDueSum]";
                                break;
                        }
                        break;
                    case 1:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsMen]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenMen]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsDueMen]";
                                break;
                        }
                        break;
                    case 2:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsWek]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccou" +
                                    "ntsPenWek]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsDueWek]";
                                break;
                        }
                        break;
                    case 3:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsWed]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenWed]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsDueWed]";
                                break;
                        }
                        break;
                    case 4:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepSPaymentsDay]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepSAccountsPenDay]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepSAccountsDueDay]";
                                break;
                        }
                        break;
                }
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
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
