using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security;

namespace WslAfipPCuit
{
    public class Client
    {
        #region Constructor
        private WebReference.PersonaServiceA5 ws;
        private string wsBizService = "";
        private string wsLogService = "";
        private string wsLogServiceUrl = "";
        private string wsCertificatePath = "";
        private bool wsTesting = true;
        private string Cuit = "";
        private string appUserLog = "";
        private string proxy;
        private string proxyuser;
        private string proxypass;
        public Client(string wsBizService, string wsLogService, string wsLogServiceUrl, string wsCertificatePath,
            bool wsTesting, string Cuit, string AppUserLog,
            string Proxy = null, string ProxyUser = null, string ProxyPass = null)
        {
            try
            {
                this.wsBizService = wsBizService;
                this.wsLogService = wsLogService;
                this.wsLogServiceUrl = wsLogServiceUrl;
                this.wsCertificatePath = wsCertificatePath;
                this.wsTesting = wsTesting;
                this.Cuit = Cuit;
                this.appUserLog = AppUserLog;
                this.proxy = Proxy;
                this.proxyuser = ProxyUser;
                this.proxypass = ProxyPass;
                ws = new WebReference.PersonaServiceA5();
                WebReference.dummyReturn dummy = new WebReference.dummyReturn();
                dummy = ws.dummy();
                if (String.IsNullOrEmpty(dummy.appserver))
                {
                    throw new Exception("NO SE PUDO ESTABLECER LA CONEXION CON EL SERVIDOR DE AFIP");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetClient
        private WslAfipLogin.enTicket SetClient(bool ReConnect)
        {
            WslAfipLogin.enTicket enTA = new WslAfipLogin.enTicket();
            try
            {
                SecureString strPasswordSecureString = new SecureString();
                WslAfipLogin.daTickets oBD = new WslAfipLogin.daTickets();
                enTA = oBD.GetTickets(this.wsBizService, this.wsTesting, this.appUserLog);
                if (ReConnect || DateTime.Now > enTA.ExpDate)
                {
                    WslAfipLogin.Client oBiz = new WslAfipLogin.Client(this.wsBizService, this.wsLogServiceUrl, this.wsCertificatePath, this.appUserLog);
                    enTA = oBiz.GetTicket(strPasswordSecureString, this.proxy, this.proxyuser, this.proxypass);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return enTA;
        }
        #endregion

        #region GetCuit
        public string GetCuit(string Cuit)
        {
            string RetVal = "";
            try
            {
                WslAfipLogin.enTicket enTA = SetClient(false);
                long cuitRepresentada = WslAfipLogin.BaseHelper.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                long idPersona = WslAfipLogin.BaseHelper.ConvertToLong(Cuit);
                WebReference.personaReturn objRetVal = new WebReference.personaReturn();
                try
                {
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                catch
                {
                    enTA = SetClient(true);
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                if (objRetVal.errorConstancia != null)
                {
                    if (!String.IsNullOrEmpty(objRetVal.errorConstancia.error.ToString()))
                    {
                        RetVal = "Estado: INVALIDO" + Environment.NewLine + Environment.NewLine;
                        for (int i = 0; i < objRetVal.errorConstancia.error.Length; i++)
                        {
                            RetVal += objRetVal.errorConstancia.error[i].ToString() + Environment.NewLine;
                        }
                    }
                }
                else
                {
                    string RazonSocial = objRetVal.datosGenerales.razonSocial != null ? objRetVal.datosGenerales.razonSocial :
                        objRetVal.datosGenerales.apellido.Trim() + " " + objRetVal.datosGenerales.nombre;
                    RetVal = "Estado: " + objRetVal.datosGenerales.estadoClave + Environment.NewLine + Environment.NewLine +
                        objRetVal.datosGenerales.tipoClave + " " + idPersona + " " + RazonSocial +
                        Environment.NewLine + Environment.NewLine;
                    if (objRetVal.datosRegimenGeneral != null)
                    {
                        for (int i = 0; i < objRetVal.datosRegimenGeneral.actividad.Length; i++)
                        {
                            RetVal += objRetVal.datosRegimenGeneral.actividad[i].descripcionActividad + Environment.NewLine;
                        }
                    }
                    if (objRetVal.datosMonotributo != null)
                    {
                        RetVal += objRetVal.datosMonotributo.actividadMonotributista.descripcionActividad + Environment.NewLine;
                    }
                    if(objRetVal.errorRegimenGeneral!=null)
                    {
                        for (int i = 0; i < objRetVal.errorRegimenGeneral.error.Length; i++)
                        {
                            RetVal += objRetVal.errorRegimenGeneral.error[i].ToString();
                        }
                    }
                    if (objRetVal.errorMonotributo != null)
                    {
                        RetVal += objRetVal.errorMonotributo.ToString() + Environment.NewLine;
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal = "Estado: INVALIDO" + Environment.NewLine + Environment.NewLine + ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region CheckCuit
        public enRetVal CheckCuit(string Cuit)
        {
            enRetVal RetVal = new enRetVal();
            RetVal.RazonSocial = "";
            RetVal.Actividad = "";
            RetVal.MsgError = "";
            try
            {
                WslAfipLogin.enTicket enTA = SetClient(false);
                long cuitRepresentada = WslAfipLogin.BaseHelper.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                long idPersona = WslAfipLogin.BaseHelper.ConvertToLong(Cuit);
                WebReference.personaReturn objRetVal = new WebReference.personaReturn();
                try
                {
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                catch
                {
                    enTA = SetClient(true);
                    objRetVal = ws.getPersona(enTA.Token, enTA.Sign, cuitRepresentada, idPersona);
                }
                if (objRetVal.errorConstancia != null)
                {
                    RetVal.IsValid = false;
                    RetVal.Estado = "INVALIDO";
                    if (!String.IsNullOrEmpty(objRetVal.errorConstancia.error.ToString()))
                    {
                        for (int i = 0; i < objRetVal.errorConstancia.error.Length; i++)
                        {
                            RetVal.MsgError += objRetVal.errorConstancia.error[i].ToString().ToUpper() + Environment.NewLine;
                        }
                    }
                }
                else
                {
                    RetVal.IsValid = true;
                    RetVal.Estado = objRetVal.datosGenerales.estadoClave;
                    RetVal.RazonSocial = objRetVal.datosGenerales.razonSocial != null ? objRetVal.datosGenerales.razonSocial :
                        objRetVal.datosGenerales.apellido.Trim() + " " + objRetVal.datosGenerales.nombre;
                    if (objRetVal.datosRegimenGeneral != null)
                    {
                        for (int i = 0; i < objRetVal.datosRegimenGeneral.actividad.Length; i++)
                        {
                            RetVal.Actividad += objRetVal.datosRegimenGeneral.actividad[i].descripcionActividad + Environment.NewLine;
                        }
                    }
                    if (objRetVal.datosMonotributo != null)
                    {
                        RetVal.Actividad = objRetVal.datosMonotributo.actividadMonotributista.descripcionActividad;
                    }
                    if (objRetVal.errorRegimenGeneral != null)
                    {
                        RetVal.Estado = "OBSERVADO";
                        for (int i = 0; i < objRetVal.errorRegimenGeneral.error.Length; i++)
                        {
                            RetVal.MsgError += objRetVal.errorRegimenGeneral.error[i].ToString().ToUpper();
                        }
                    }
                    if (objRetVal.errorMonotributo != null)
                    {
                        RetVal.Estado = "OBSERVADO";
                        RetVal.MsgError += objRetVal.errorMonotributo.ToString().ToUpper();
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal.IsValid = false;
                RetVal.Estado = "INVALIDO";
                RetVal.MsgError = ex.Message.ToUpper();
            }
            return RetVal;
        }
        #endregion
    }
}
