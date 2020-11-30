using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wsAlfaBeta
{
    public class Dal
    {
        #region GetServiceParams
        public DataTable GetServiceParams(int ServiceID)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlConnection oCon = new SqlConnection(HelperBD.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspGetServiceParams]", oCon);
                oCmd.CommandTimeout = HelperBD.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@ServiceID", SqlDbType.Int).Value = ServiceID;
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

        #region UpdServiceLogs
        public string UpdServiceLogs(string XmlPath, string XmlData)
        {
            string RetVal = "";
            try
            {
                SqlConnection oCon = new SqlConnection(HelperBD.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspUpdServiceLogs]", oCon);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.CommandTimeout = HelperBD.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@XmlPath", SqlDbType.VarChar).Value = XmlPath;
                oCmd.Parameters.Add("@XmlData", SqlDbType.NVarChar).Value = XmlData;
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                }
                catch (Exception exCmd)
                {
                    RetVal = exCmd.Message;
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
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region UpdAlfaBeta
        public string UpdAlfaBeta(bool BaseCompleta, 
            string XmlPathProd, string XmlPathList, 
            string XmlArticulos, string XmlLaborato, string XmlTipoVen,
            string XmlTamanio, string XmlFormas, string XmlVia, 
            string XmlMonodro, string XmlAcciones, string XmlNuevaDro, 
            string XmlPotencia, string XmlCantidad, string XmlControl,
            string UserLog)
        {
            string RetVal = "";
            try
            {
                SqlConnection oCon = new SqlConnection(HelperBD.GetBDConnectionString());
                SqlCommand oCmd = new SqlCommand("[srv].[uspUpdAlfaBeta]", oCon);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.CommandTimeout =HelperBD.GetBDCommandTimeout();
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.Parameters.Add("@BaseCompleta", SqlDbType.Bit).Value = BaseCompleta;
                oCmd.Parameters.Add("@XmlPathProd", SqlDbType.VarChar).Value = XmlPathProd;
                oCmd.Parameters.Add("@XmlPathList", SqlDbType.NVarChar).Value = XmlPathList;
                oCmd.Parameters.Add("@XmlArticulos", SqlDbType.VarChar).Value = XmlArticulos;
                oCmd.Parameters.Add("@XmlLaborato", SqlDbType.VarChar).Value = XmlLaborato;
                oCmd.Parameters.Add("@XmlTipoVen", SqlDbType.VarChar).Value = XmlTipoVen;
                oCmd.Parameters.Add("@XmlTamanio", SqlDbType.VarChar).Value = XmlTamanio;
                oCmd.Parameters.Add("@XmlFormas", SqlDbType.VarChar).Value = XmlFormas;
                oCmd.Parameters.Add("@XmlVia", SqlDbType.VarChar).Value = XmlVia;
                oCmd.Parameters.Add("@XmlMonodro", SqlDbType.VarChar).Value = XmlMonodro;
                oCmd.Parameters.Add("@XmlAcciones", SqlDbType.VarChar).Value = XmlAcciones;
                oCmd.Parameters.Add("@XmlNuevaDro", SqlDbType.VarChar).Value = XmlNuevaDro;
                oCmd.Parameters.Add("@XmlPotencia", SqlDbType.VarChar).Value = XmlPotencia;
                oCmd.Parameters.Add("@XmlCantidad", SqlDbType.VarChar).Value = XmlCantidad;
                oCmd.Parameters.Add("@XmlControl", SqlDbType.VarChar).Value = XmlControl;
                oCmd.Parameters.Add("@UserLog", SqlDbType.VarChar).Value = UserLog;
                try
                {
                    oCon.Open();
                    oCmd.ExecuteNonQuery();
                }
                catch (Exception exCmd)
                {
                    RetVal=exCmd.Message;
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
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion
    }
}
