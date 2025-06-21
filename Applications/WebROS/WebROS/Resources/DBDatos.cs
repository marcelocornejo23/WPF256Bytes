using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WebROS.Resources
{
    public static class DBDatos
    {
        #region ConnConfig
        //VS03
        //public static string cadenaConexion = "Server=VSROSFAR03; Database=SGCRosfar; Persist Security Info=True; User ID=Dev0106Login;Password=SinSalabinMalaKazan1866; Connection Timeout=360";

        //VS06
        //public static string cadenaConexion = "Server=VSROSFAR06; Database=SGCRosfar; Persist Security Info=True; User ID=Dev0106Login;Password=SinSalabinMalaKazan1866; Connection Timeout=360";
        public static string cadenaConexion = "Server=VSROSFAR06; Database=WebRosfar; Persist Security Info=True; User ID=Dev0106Login;Password=SinSalabinMalaKazan1866; Connection Timeout=360";
        public static int timeoutConexion = 360;
        #endregion

        #region ListarDataTable
        public static DataTable ListarDataTable(string nombreProcedimiento, List<enParametro> parametros = null)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlConnection oCon = new SqlConnection(cadenaConexion);
                SqlCommand oCmd = new SqlCommand(nombreProcedimiento, oCon);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.CommandTimeout = timeoutConexion;
                try
                {
                    if (parametros != null)
                    {
                        foreach (var parametro in parametros)
                        {
                            oCmd.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
                        }
                    }

                    oCon.Open();
                    SqlDataAdapter da = new SqlDataAdapter(oCmd);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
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
        #endregion //ListarDataTable

        #region Ejecutar
        public static int Ejecutar(string nombreProcedimiento, List<enParametro> parametros = null)
        {
            SqlParameter parReturn = null;
            int i = -1;
            try
            {
                SqlConnection oCon = new SqlConnection(cadenaConexion);
                SqlCommand oCmd = new SqlCommand(nombreProcedimiento, oCon);
                oCmd.CommandType = CommandType.StoredProcedure;
                oCmd.CommandTimeout = timeoutConexion;
                try
                {
                    if (parametros != null)
                    {
                        foreach (var parametro in parametros)
                        {
                            if (parametro.Nombre == "@Flag")
                            {
                                parReturn = new SqlParameter("@Flag", SqlDbType.Int, 4);
                                parReturn.Direction = ParameterDirection.ReturnValue;
                                oCmd.Parameters.Add(parReturn);
                            }
                            else
                            {
                                oCmd.Parameters.AddWithValue(parametro.Nombre, parametro.Valor);
                            }
                        }
                    }

                    oCon.Open();
                    if (parReturn != null)
                    {
                        oCmd.ExecuteNonQuery();
                        i = (int)parReturn.Value;
                    }
                    else
                    {
                        i = oCmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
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
            return i;
        }
        #endregion //Ejecutar
    }
}