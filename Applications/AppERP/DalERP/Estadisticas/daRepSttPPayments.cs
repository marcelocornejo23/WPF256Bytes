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
    public class daPPayments
    {
        #region RepPPayments
        public async Task<DataTable> RepData(int Report, int STypes, 
            int SupplierID, int InvTypeID, 
            int GroupID, int SuppTypeID, int ProvinceID,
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
                                SpName = "[stt].[uspRepPPaymentsSum]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenSum]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsDueSum]";
                                break;
                        }
                        break;
                    case 1:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsMen]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenMen]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsDueMen]";
                                break;
                        }
                        break;
                    case 2:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsWek]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenWek]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsDueWek]";
                                break;
                        }
                        break;
                    case 3:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsWed]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenWed]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsDueWed]";
                                break;
                        }
                        break;
                    case 4:
                        switch (STypes)
                        {
                            case 0:
                                SpName = "[stt].[uspRepPPaymentsDay]";
                                break;
                            case 1:
                                SpName = "[stt].[uspRepPAccountsPenDay]";
                                break;
                            case 2:
                                SpName = "[stt].[uspRepPAccountsDueDay]";
                                break;
                        }
                        break;
                }
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = SupplierID;
                    oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                    oCmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = GroupID;
                    oCmd.Parameters.Add("@SuppTypeID", SqlDbType.Int).Value = SuppTypeID;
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
