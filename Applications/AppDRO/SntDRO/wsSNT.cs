using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WsConnector;
using WsConnector.ServiceReference;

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
                    WsConnector.ServiceClient client = new ServiceClient(
                    System.Configuration.ConfigurationManager.AppSettings["EndPointAddr"],
                    System.Configuration.ConfigurationManager.AppSettings["WsUser"],
                    System.Configuration.ConfigurationManager.AppSettings["WsPass"]);

                    sendMedicamentosResponse respuesta = client.SendMedicamentos(parametros,
                        System.Configuration.ConfigurationManager.AppSettings["SntUser"], oParameter.SNTPassword);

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
                    WsConnector.ServiceClient client = new ServiceClient(
                        System.Configuration.ConfigurationManager.AppSettings["EndPointAddr"],
                        System.Configuration.ConfigurationManager.AppSettings["WsUser"],
                        System.Configuration.ConfigurationManager.AppSettings["WsPass"]);

                    sendCancelacTransaccResponse respuesta = client.SendCancelacTransac(TransNum,
                      System.Configuration.ConfigurationManager.AppSettings["SntUser"], oParameter.SNTPassword);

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
