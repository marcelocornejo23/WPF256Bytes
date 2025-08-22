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
    public class daPProdsInv
    {
        #region RepPProducts
        public DataTable RepData(int Report, 
            int ProductID, int LaboratoryID, int DrugID,
            int PTypeID, int HTypeID, int GroupProdID,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                        SpName = "[stt].[uspRepPProdsInvSum]";
                        break;
                    case 1:
                        SpName = "[stt].[uspRepPProdsInvMen]";
                        break;
                    case 2:
                        SpName = "[stt].[uspRepPProdsInvWek]";
                        break;
                    case 3:
                        SpName = "[stt].[uspRepPProdsInvWed]";
                        break;
                    case 4:
                        SpName = "[stt].[uspRepPProdsInvDay]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = ProductID;
                oCmd.Parameters.Add("@LaboratoryID", SqlDbType.Int).Value = LaboratoryID;
                oCmd.Parameters.Add("@DrugID", SqlDbType.Int).Value = DrugID;
                oCmd.Parameters.Add("@PTypeID", SqlDbType.Int).Value = PTypeID;
                oCmd.Parameters.Add("@HTypeID", SqlDbType.Int).Value = HTypeID;
                oCmd.Parameters.Add("@GroupProdID", SqlDbType.Int).Value = GroupProdID;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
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

        #region RepPProducts
        public async Task<DataTable> RepData(int Report,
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
                        SpName = "[stt].[uspRepPProdsInvSum]";
                        break;
                    case 1:
                        SpName = "[stt].[uspRepPProdsInvMen]";
                        break;
                    case 2:
                        SpName = "[stt].[uspRepPProdsInvWek]";
                        break;
                    case 3:
                        SpName = "[stt].[uspRepPProdsInvWed]";
                        break;
                    case 4:
                        SpName = "[stt].[uspRepPProdsInvDay]";
                        break;
                }

                using (SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString()))
                using (SqlCommand oCmd = new SqlCommand(SpName, oCon))
                {
                    oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                    oCmd.CommandType = CommandType.StoredProcedure;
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
                // 🚫 NO lo atrapes acá si no vas a manejarlo — mejor relanzarlo
                throw;
            }
            catch (Exception ex)
            {
                // Podés loguear acá si querés
                // Logger.LogError(ex, "Error ejecutando RepData");

                // Re-lanzar manteniendo el stack trace
                throw;
            }

            return dt;
        }

        #endregion
    }
}
