using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security;

namespace Wsl256.AfipHomo
{
    public class afipCuit
    {
        const string DEFAULT_PROXY = null;
        const string DEFAULT_PROXY_USER = null;
        const string DEFAULT_PROXY_PASSWORD = null;
        public string GetCuit(string Cuit, string UserLog)
        {
            string RetVal = "";
            try
            {
                Afip.enLoginTicket enTA = new Afip.enLoginTicket();
                string strUrlWsaaWsdl = System.Configuration.ConfigurationManager.AppSettings.Get("AfipUrlwsaahomo");
                string strIdServicioNegocio = System.Configuration.ConfigurationManager.AppSettings.Get("AfipServiceaws");
                string strRutaCertSigner = System.Configuration.ConfigurationManager.AppSettings.Get("AfipCertificatePath");
                SecureString strPasswordSecureString = new SecureString();
                string strProxy = DEFAULT_PROXY;
                string strProxyUser = DEFAULT_PROXY_USER;
                string strProxyPassword = DEFAULT_PROXY_PASSWORD;

                Wsl256.ar.gov.afip.awshomo.PersonaServiceA5 ws = new Wsl256.ar.gov.afip.awshomo.PersonaServiceA5();
                Wsl256.ar.gov.afip.awshomo.dummyReturn dummy = new ar.gov.afip.awshomo.dummyReturn();
                dummy = ws.dummy();
                if(String.IsNullOrEmpty(dummy.appserver))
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
                long cuitRepresentada = Helpers.Base.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                long idPersona = Helpers.Base.ConvertToLong(Cuit);
                Wsl256.ar.gov.afip.awshomo.personaReturn objRetVal=new ar.gov.afip.awshomo.personaReturn();
                try
                {
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                catch
                {
                    Wsl256.AfipHomo.LoginTicket oBiz = new Wsl256.AfipHomo.LoginTicket();
                    enTA = oBiz.ObtenerLoginTicketResponse(strIdServicioNegocio, strUrlWsaaWsdl,
                        strRutaCertSigner, strPasswordSecureString, strProxy, strProxyUser, strProxyPassword, UserLog);
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                if (!String.IsNullOrEmpty(objRetVal.errorConstancia.error.ToString()))
                    RetVal = objRetVal.errorConstancia.error[0].ToString();
                else
                    RetVal = objRetVal.datosGenerales.nombre.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
    }
}
