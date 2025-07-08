using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalROS.IGM
{
    public class daFarmacias 
    {
        #region RepData
        public DataTable RepData(int CodigoLocalidad, int CodigoProvincia, 
            bool ErpVinculado, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[igm].[uspRepFarmacias]", oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@CodigoLocalidad", SqlDbType.Int).Value = CodigoLocalidad;
                oCmd.Parameters.Add("@CodigoProvincia", SqlDbType.Int).Value = CodigoProvincia;
                oCmd.Parameters.Add("@ErpVinculado", SqlDbType.Bit).Value = ErpVinculado;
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
