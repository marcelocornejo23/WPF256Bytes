using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daPackages : Bdl256.bdINPC
    {
        public daPackages()
        {
            spGetList = "[log].[uspGetPackages]";
            spGetData = "[log].[uspGetCrudPackages]";
            spAddData = "[log].[uspAddCrudPackages]";
            spUpdData = "[log].[uspUpdCrudPackages]";
            spDelData = "[log].[uspDelCrudPackages]";
            spActData = "[log].[uspActCrudPackages]";
        }

        #region GetCarrierZone
        public DataTable GetCarrierZone(int CarrierID, string ProvCode, int CityID,
            string LogType, int LogAgentID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspGetPackCarrierZone]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CarrierID", SqlDbType.Int).Value = CarrierID;
                oCmd.Parameters.Add("@ProvCode", SqlDbType.Char, 2).Value = ProvCode;
                oCmd.Parameters.Add("@CityID", SqlDbType.Int).Value = CityID;
                oCmd.Parameters.Add("@LogType", SqlDbType.Char, 1).Value = LogType;
                oCmd.Parameters.Add("@LogAgentID", SqlDbType.Int).Value = LogAgentID;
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

        #region GetServiceCode
        public DataTable GetServiceCode(int CarrierID, int ShipTypeID,
            int ColdType, bool Urgent, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspGetPackServiceCode]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CarrierID", SqlDbType.Int).Value = CarrierID;
                oCmd.Parameters.Add("@ShipTypeID", SqlDbType.Int).Value = ShipTypeID;
                oCmd.Parameters.Add("@ColdType", SqlDbType.Int).Value = ColdType;
                oCmd.Parameters.Add("@Urgent", SqlDbType.Bit).Value = Urgent;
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
    }
}
