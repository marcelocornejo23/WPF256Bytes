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
    }
}
