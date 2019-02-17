using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security;

namespace Wsl256.AfipHomo
{
    public class afipCae
    {
        const string DEFAULT_PROXY = null;
        const string DEFAULT_PROXY_USER = null;
        const string DEFAULT_PROXY_PASSWORD = null;
        public string GetCae(string Cuit, string Fecha, string CuitCliente, string DocL, string Doc, int DocPto, long DocNum, decimal Amount, string Cae, string UserLog)
        {
            string RetVal = "";
            try
            {
                Afip.enLoginTicket enTA = new Afip.enLoginTicket();
                string strUrlWsaaWsdl = System.Configuration.ConfigurationManager.AppSettings.Get("AfipUrlwsaahomo");
                string strIdServicioNegocio = System.Configuration.ConfigurationManager.AppSettings.Get("AfipServicewscdc");
                string strRutaCertSigner = System.Configuration.ConfigurationManager.AppSettings.Get("AfipCertificatePath");
                SecureString strPasswordSecureString = new SecureString();
                string strProxy = DEFAULT_PROXY;
                string strProxyUser = DEFAULT_PROXY_USER;
                string strProxyPassword = DEFAULT_PROXY_PASSWORD;

                Wsl256.ar.gov.afip.wscdchomo.Service ws = new ar.gov.afip.wscdchomo.Service();
                Wsl256.ar.gov.afip.wscdchomo.DummyResponse dummy = new ar.gov.afip.wscdchomo.DummyResponse();
                dummy = ws.ComprobanteDummy();
                if (String.IsNullOrEmpty(dummy.AppServer))
                {
                    throw new Exception("NO SE PUDO ESTABLECER LA CONEXION CON EL SERVIDOR DE AFIP");
                }
                Wsl256.Helpers.BDAfip oBD = new Wsl256.Helpers.BDAfip();
                enTA = oBD.GetTicket(strIdServicioNegocio, UserLog);
                if (DateTime.Now > enTA.ExpDate)
                {
                    Wsl256.AfipHomo.LoginTicket oBiz = new Wsl256.AfipHomo.LoginTicket();
                    enTA = oBiz.ObtenerLoginTicketResponse(strIdServicioNegocio, strUrlWsaaWsdl,
                        strRutaCertSigner, strPasswordSecureString, strProxy, strProxyUser, strProxyPassword, UserLog);
                }

                Wsl256.ar.gov.afip.wscdchomo.CmpDatos CmpReq = new ar.gov.afip.wscdchomo.CmpDatos();
                CmpReq.CuitEmisor = Helpers.Base.ConvertToLong(Cuit);
                CmpReq.PtoVta = DocPto;
                CmpReq.CbteNro = DocNum+123;
                CmpReq.CbteFch = Fecha;
                CmpReq.ImpTotal = Convert.ToDouble(Helpers.Base.DecimalFormat(Amount, 15, 2));
                CmpReq.CodAutorizacion = Cae;
                CmpReq.DocNroReceptor = CuitCliente;

                Wsl256.ar.gov.afip.wscdchomo.CmpAuthRequest Auth = new ar.gov.afip.wscdchomo.CmpAuthRequest();
                Auth.Cuit= Helpers.Base.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                Auth.Token = enTA.Token;
                Auth.Sign = enTA.Sign;

                Wsl256.ar.gov.afip.wscdchomo.CmpResponse objRetVal = new ar.gov.afip.wscdchomo.CmpResponse();
                Wsl256.ar.gov.afip.wscdchomo.FacModTipoResponse objModTipo = new ar.gov.afip.wscdchomo.FacModTipoResponse();
                Wsl256.ar.gov.afip.wscdchomo.CbteTipoResponse objCbteTipo = new ar.gov.afip.wscdchomo.CbteTipoResponse();
                Wsl256.ar.gov.afip.wscdchomo.DocTipoResponse objDocTipo = new ar.gov.afip.wscdchomo.DocTipoResponse();

                try
                {
                    objModTipo = ws.ComprobantesModalidadConsultar(Auth);
                    CmpReq.CbteModo = objModTipo.ResultGet[0].Cod;
                    objCbteTipo = ws.ComprobantesTipoConsultar(Auth);
                    CmpReq.CbteTipo = objCbteTipo.ResultGet[0].Id;
                    objDocTipo = ws.DocumentosTipoConsultar(Auth);
                    CmpReq.DocTipoReceptor = objDocTipo.ResultGet[0].Id;
                    objRetVal = ws.ComprobanteConstatar(Auth, CmpReq);
                }
                catch
                {
                    Wsl256.AfipHomo.LoginTicket oBiz = new Wsl256.AfipHomo.LoginTicket();
                    enTA = oBiz.ObtenerLoginTicketResponse(strIdServicioNegocio, strUrlWsaaWsdl,
                        strRutaCertSigner, strPasswordSecureString, strProxy, strProxyUser, strProxyPassword, UserLog);
                    Auth.Token = enTA.Token;
                    Auth.Sign = enTA.Sign;
                    objModTipo = ws.ComprobantesModalidadConsultar(Auth);
                    CmpReq.CbteModo = objModTipo.ResultGet[0].Cod;
                    objCbteTipo = ws.ComprobantesTipoConsultar(Auth);
                    CmpReq.CbteTipo = objCbteTipo.ResultGet[0].Id;
                    objDocTipo = ws.DocumentosTipoConsultar(Auth);
                    CmpReq.DocTipoReceptor = objDocTipo.ResultGet[0].Id;
                    objRetVal = ws.ComprobanteConstatar(Auth, CmpReq);
                }
                if (objRetVal.Errors!=null)
                    RetVal = objRetVal.Errors[0].Msg.ToString();
                else
                    RetVal = objRetVal.Observaciones[0].Msg.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
    }
}
