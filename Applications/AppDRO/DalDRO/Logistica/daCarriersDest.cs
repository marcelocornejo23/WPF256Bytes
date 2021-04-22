using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO
{
    public class daCarriersDest
    {
        #region GetList
        public DataTable GetList(int AgentID, int CityID, int CarrierID, bool NotDispatch, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[log].[uspGetCarriersDest]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@AgentID", SqlDbType.Int).Value = AgentID;
                oCmd.Parameters.Add("@CityID", SqlDbType.Int).Value = CityID;
                oCmd.Parameters.Add("@CarrierID", SqlDbType.Int).Value = CarrierID;
                oCmd.Parameters.Add("@NotDispatch", SqlDbType.Bit).Value = NotDispatch;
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
