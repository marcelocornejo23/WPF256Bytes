using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Threading;

namespace DalDRO.Estadisticas
{
    public class daPProducts
    {
        #region RepPProducts
        public async Task<DataTable> RepData(int Report, int STypes, 
            int SupplierID, int InvTypeID, 
            int GroupSuppID, int SuppTypeID, 
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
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
                        SpName = "[stt].[uspRepPInvProdsSum]";
                        break;
                    case 1:
                        SpName = "[stt].[uspRepPInvProdsMen]";
                        break;
                    case 2:
                        SpName = "[stt].[uspRepPInvProdsWek]";
                        break;
                    case 3:
                        SpName = "[stt].[uspRepPInvProdsWed]";
                        break;
                    case 4:
                        SpName = "[stt].[uspRepPInvProdsDay]";
                        break;
                }
                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
                    oCmd.Parameters.Add("@STypes", SqlDbType.Int).Value = STypes;
                    oCmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = SupplierID;
                    oCmd.Parameters.Add("@InvTypeID", SqlDbType.Int).Value = InvTypeID;
                    oCmd.Parameters.Add("@GroupSuppID", SqlDbType.Int).Value = GroupSuppID;
                    oCmd.Parameters.Add("@SuppTypeID", SqlDbType.Int).Value = SuppTypeID;
                    oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                    oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                    oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                    oCmd.Parameters.Add("@PTypeID", SqlDbType.Int).Value = PTypeID;
                    oCmd.Parameters.Add("@HTypeID", SqlDbType.Int).Value = HTypeID;
                    oCmd.Parameters.Add("@GroupProdID", SqlDbType.Int).Value = GroupProdID;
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
