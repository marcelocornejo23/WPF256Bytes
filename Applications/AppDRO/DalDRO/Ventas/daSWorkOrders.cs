using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO.Ventas
{
    public class daSWorkOrders
    {
        #region GetWorkOrdersPrn
        public DataTable GetWorkOrdersPrn(int CarrierID, int InvTypeID, int ScheduleID, 
            int PrnNum, int PrnQty, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[sal].[uspGetWorkOrdersPrn]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("CarrierID", SqlDbType.Int).Value = CarrierID;
                oCmd.Parameters.Add("InvTypeID", SqlDbType.Int).Value = InvTypeID;
                oCmd.Parameters.Add("ScheduleID", SqlDbType.Int).Value = ScheduleID;
                oCmd.Parameters.Add("PrnNum", SqlDbType.Int).Value = PrnNum;
                oCmd.Parameters.Add("PrnQty", SqlDbType.Int).Value = PrnQty;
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
