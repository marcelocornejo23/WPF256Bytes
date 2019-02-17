using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace DalDRO
{
    public class daCarrierZones : Bdl256.bdINPC
    {
        public daCarrierZones()
        {
            spGetList = "[log].[uspGetCarrierZones]";
            spGetData = "[log].[uspGetCrudCarrierZones]";
            spAddData = "[log].[uspAddCrudCarrierZones]";
            spUpdData = "[log].[uspUpdCrudCarrierZones]";
            spDelData = "[log].[uspDelCrudCarrierZones]";
            spActData = "[log].[uspActCrudCarrierZones]";
        }
    }

    #region GetCarrierZoneCarr
    public class daCarrierZonesCarr
    {
        #region GetList
        public DataTable GetList(int EntityID, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspGetCrudCarrierZoneCarr]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@EntityID", SqlDbType.Int).Value = EntityID;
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
    #endregion
}


