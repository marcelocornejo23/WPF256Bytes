using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WslSNT;
using WslSNT.ServiceReference;

namespace SntDRO
{
    public class WsSNTHelper
    {
        #region SendTransc
        public static string[] SendTransc(medicamentosDTO[] parametros)
        {
            string[] Result = new string[2];
            string TransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (System.Configuration.ConfigurationManager.AppSettings["SntTesting"] == "False")
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                    sendMedicamentosResponse respuesta = client.SendMedicamentos(parametros);
                    webServiceResult wsResult = respuesta.@return;
                    string Resultado = wsResult.resultado.ToString();
                    if (wsResult.codigoTransaccion != null)
                        TransNum = wsResult.codigoTransaccion.ToString();
                    if (wsResult.errores != null)
                    {
                        foreach (var error in wsResult.errores)
                            ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                    }
                }
                else
                {
                    TransNum = "111222333444";
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            finally
            {
                Result[0] = TransNum;
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region CancTransc
        public static string[] CancTransc(long TransNum)
        {
            string[] Result = new string[2];
            string AnnTransNum = "";
            string ErrMsg = "";
            try
            {
                edParameter oParameter = brTransHelper.GetParameters();
                if (System.Configuration.ConfigurationManager.AppSettings["SntTesting"] == "False")
                {
                    WslSNT.Service client = new WslSNT.Service(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                    sendCancelacTransaccResponse respuesta = client.SendCancelacTransacc(TransNum);
                    webServiceResult wsResult = respuesta.@return;
                    string Resultado = wsResult.resultado.ToString();
                    if (wsResult.codigoTransaccion != null)
                        AnnTransNum = wsResult.codigoTransaccion.ToString();
                    if (wsResult.errores != null)
                    {
                        foreach (var error in wsResult.errores)
                            ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                    }
                }
                else
                {
                    AnnTransNum = "111222333444";
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            finally
            {
                Result[0] = AnnTransNum;
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion

        #region GetCatalogoElectronicoByGLN
        public static string[] GetCatalogoElectronicoByGLN(Edl256.cmProc obj, int ID,
            string GLN, string CUIT,
            string Descripcion, long idProvincia, long idTipoAgente,
            long NumeroPagina, long RenglonesPorPagina, string arg9 = "")
        {
            string[] Result = new string[2];
            string RunOK = "";
            string ErrMsg = "";
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));

                int provincias = 24;
                int tiposagentes = 10;
                int paginas = 1000;
                int maxrenglones = 90;
                string gln = "";
                string cuit = "";
                string description = "";
                List<agente> Agentes = new List<agente>();
                for (int x = 1; x <= provincias; x++)
                {
                    for (int y = 1; y <= tiposagentes; y++)
                    {
                        int renglones = maxrenglones;
                        bool processpag = true;
                        for (int z = 1; z <= paginas; z++)
                        {
                            int intentos = 1;
                            bool process = true;
                            while (process)
                            {
                                try
                                {
                                    int idprovincia = x;
                                    int idtipoagente = y;
                                    int pagina = z;
                                    getCatalogoElectronicoByGLNResponse response = client.GetCatalogoElectronicoByGLN(gln, cuit,
                                        description, idprovincia, idtipoagente, pagina, renglones);
                                    if (response.@return.errores != null)
                                    {
                                        foreach (var error in response.@return.errores)
                                            ErrMsg += error._c_error.ToString() + " - " + error._d_error.ToString() + Environment.NewLine;
                                    }
                                    else
                                    {
                                        if (response.@return.list != null)
                                        {
                                            string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                                            Agentes Catalogo = Bdl256.bdHelper.DeserializeXMLToObject<Agentes>(XmlCollection);
                                            Agentes.AddRange(Catalogo.agentes);
                                            //obj.Process.Where(q => q.ProcTypeID == ProcTypeID).Update(q => q.Registros = Agentes.Count);
                                        }
                                        else
                                        {
                                            processpag = false;
                                            break;
                                        }
                                    }
                                    process = false;
                                }
                                catch (Exception ex)
                                {
                                    if (ex.Message.Contains("maximum"))
                                    {
                                        renglones -= 10;
                                        if (renglones <= 0)
                                            break;
                                    }
                                    else
                                    {
                                        if (ex.Message.Contains("timed out"))
                                        {
                                            intentos++;
                                            if (intentos > 5) throw ex;
                                        }
                                        else throw ex;
                                    }
                                }
                            }
                            if (!processpag) break;
                        }
                    }
                }
            }
            catch (Exception exCon)
            {
                throw (exCon);
            }
            finally
            {
                Result[0] = RunOK;
                Result[1] = ErrMsg;
            }
            return Result;
        }
        #endregion
    }
}
