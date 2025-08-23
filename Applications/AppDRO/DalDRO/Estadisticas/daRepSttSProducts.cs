using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace DalDRO.Estadisticas
{
    public class daSProducts
    {
        #region GetProdClips
        public DataTable GetProdClips(int LaboratoryID, string SearchText, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[stt].[uspGetProdClips]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@SearchText", SqlDbType.VarChar).Value = SearchText;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception exCmd)
                {
                    throw exCmd;
                }
                finally
                {
                    if (oCmd != null)
                        oCmd = null;
                    if (oCon != null)
                        oCon.Close();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }
        #endregion

        #region RepSProducts
        public async Task<DataTable> RepData(int Report, int STypes, 
            int CustomerID, int InvTypeID, int SPersonID,
            int GroupCustID, int CustTypeID, int ProvinceID,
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
                        SpName = "[stt].[uspRepSInvProdsSum]";
                        break;
                    case 1:
                        SpName = "[stt].[uspRepSInvProdsMen]";
                        break;
                    case 2:
                        SpName = "[stt].[uspRepSInvProdsWek]";
                        break;
                    case 3:
                        SpName = "[stt].[uspRepSInvProdsWed]";
                        break;
                    case 4:
                        SpName = "[stt].[uspRepSInvProdsDay]";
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
                    oCmd.Parameters.Add("@GroupCustID", SqlDbType.Int).Value = GroupCustID;
                    oCmd.Parameters.Add("@CustTypeID", SqlDbType.Int).Value = CustTypeID;
                    oCmd.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = ProvinceID;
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
