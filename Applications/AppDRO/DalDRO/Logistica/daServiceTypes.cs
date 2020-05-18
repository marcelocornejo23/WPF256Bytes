using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daServiceTypes : Bdl256.bdINPC
    {
        public daServiceTypes()
        {
            spGetList = "[log].[uspGetServiceTypes]";
            spGetData = "[log].[uspGetCrudServiceTypes]";
            spAddData = "[log].[uspAddCrudServiceTypes]";
            spUpdData = "[log].[uspUpdCrudServiceTypes]";
            spDelData = "[log].[uspDelCrudServiceTypes]";
            spActData = "[log].[uspActCrudServiceTypes]";
        }

        #region GetServiceCode
        public DataTable GetServiceCode(int CarrierID, int ShipTypeID,
            int ColdType, bool Urgent, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspGetServiceCode]", oCon);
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

