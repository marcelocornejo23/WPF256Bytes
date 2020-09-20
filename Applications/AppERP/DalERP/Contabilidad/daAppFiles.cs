using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Contabilidad
{
    public class daAppFiles
    {
        #region RepData
        public DataTable RepData(int Report, int ProvinceID,
            string DateIni, string DateEnd, string UserLog)
        {
            DataTable dt = new DataTable();
            try
            {
                string SpName = "";
                switch (Report)
                {
                    case 0:
                        SpName = "[acc].[uspRepPercepcionesActivo]";
                        break;
                    case 1:
                        SpName = "[acc].[uspRepPercepcionesPasivo]";
                        break;
                    case 2:
                        SpName = "[acc].[uspRepRetencionesActivo]";
                        break;
                    case 3:
                        SpName = "[acc].[uspRepRetencionesPasivo]";
                        break;
                    case 4:
                        SpName = "[acc].[uspRepRetencionesGcias]";
                        break;
                    case 5:
                        SpName = "[acc].[uspRepIvaDigitalVentas]";
                        break;
                    case 6:
                        SpName = "[acc].[uspRepIvaDigitalCompras]";
                        break;
                    case 7:
                        SpName = "[acc].[uspRepIvaDigitalVentasAlicuotas]";
                        break;
                    case 8:
                        SpName = "[acc].[uspRepIvaDigitalComprasAlicuotas]";
                        break;
                }
                SqlConnection oCon = new SqlConnection(Bdl256.bdHelper.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand(SpName, oCon);
                oCmd.CommandTimeout = Bdl256.bdHelper.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@DateIni", SqlDbType.Char, 8).Value = DateIni;
                oCmd.Parameters.Add("@DateEnd", SqlDbType.Char, 8).Value = DateEnd;
                if (Report < 4)
                    oCmd.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = ProvinceID;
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
