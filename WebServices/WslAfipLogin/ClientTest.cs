using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Net;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.IO;

namespace WslAfipLogin
{
    public class ClientTest
    {
        #region Constructor
        private string wsBizService = "";
        private string wsLogServiceUrl = "";
        private string wsCertificatePath = "";
        private string appUserLog = "";
        private bool wsTesting = true;
        public ClientTest(string wsBizService, string wsLogServiceUrl, string wsCertificatePath, string AppUserLog)
        {
            this.wsBizService = wsBizService;
            this.wsLogServiceUrl = wsLogServiceUrl;
            this.wsCertificatePath = wsCertificatePath;
            this.appUserLog = AppUserLog;
        }
        #endregion

        #region Fields
        public UInt32 UniqueId; // Entero de 32 bits sin signo que identifica el requerimiento
        public DateTime GenerationTime; // Momento en que fue generado el requerimiento
        public DateTime ExpirationTime; // Momento en el que expira la solicitud
        public string Sign; // Firma de seguridad recibida en la respuesta
        public string Token; // Token de seguridad recibido en la respuesta
        public XmlDocument XmlLoginTicketRequest = null;
        public XmlDocument XmlLoginTicketResponse = null;
        public string XmlStrLoginTicketRequestTemplate = "<loginTicketRequest><header><uniqueId></uniqueId><generationTime></generationTime><expirationTime></expirationTime></header><service></service></loginTicketRequest>";
        private static UInt32 _globalUniqueID = 0; // OJO! NO ES THREAD-SAFE
        #endregion

        public enTicket GetTicket(SecureString argPassword,
            string argProxy, string argProxyUser, string argProxyPassword)
        {
            #region Constant
            string cmsFirmadoBase64 = null;
            string loginTicketResponse = null;
            XmlNode xmlNodoUniqueId = default(XmlNode);
            XmlNode xmlNodoGenerationTime = default(XmlNode);
            XmlNode xmlNodoExpirationTime = default(XmlNode);
            XmlNode xmlNodoService = default(XmlNode);
            #endregion
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            enTicket enTA = new enTicket();

            try
            {
                #region Genero el Login Ticket Request
                _globalUniqueID += 1;
                XmlLoginTicketRequest = new XmlDocument();
                XmlLoginTicketRequest.LoadXml(XmlStrLoginTicketRequestTemplate);
                xmlNodoUniqueId = XmlLoginTicketRequest.SelectSingleNode("//uniqueId");
                xmlNodoGenerationTime = XmlLoginTicketRequest.SelectSingleNode("//generationTime");
                xmlNodoExpirationTime = XmlLoginTicketRequest.SelectSingleNode("//expirationTime");
                xmlNodoService = XmlLoginTicketRequest.SelectSingleNode("//service");
                xmlNodoGenerationTime.InnerText = DateTime.Now.AddMinutes(-10).ToString("s");
                xmlNodoExpirationTime.InnerText = DateTime.Now.AddMinutes(+10).ToString("s");
                xmlNodoUniqueId.InnerText = Convert.ToString(_globalUniqueID);
                xmlNodoService.InnerText = this.wsBizService;
                #endregion

                #region Firmo el Login Ticket Request
                X509Certificate2 certFirmante = Certificates.ObtieneCertificadoDesdeArchivo(this.wsCertificatePath, argPassword);
                // Convierto el Login Ticket Request a bytes, firmo el msg y lo convierto a Base64
                Encoding EncodedMsg = Encoding.UTF8;
                byte[] msgBytes = EncodedMsg.GetBytes(XmlLoginTicketRequest.OuterXml);
                byte[] encodedSignedCms = Certificates.FirmaBytesMensaje(msgBytes, certFirmante);
                cmsFirmadoBase64 = Convert.ToBase64String(encodedSignedCms);
                #endregion

                #region Invoco al WSAA para obtener el Login Ticket Response
                WebTestReference.LoginCMSService wsTA = new WebTestReference.LoginCMSService();
                wsTA.Url = this.wsLogServiceUrl;
                if (argProxy != null)
                {
                    wsTA.Proxy = new WebProxy(argProxy, true);
                    if (argProxyUser != null)
                    {
                        NetworkCredential Credentials = new NetworkCredential(argProxyUser, argProxyPassword);
                        wsTA.Proxy.Credentials = Credentials;
                    }
                }
                loginTicketResponse = wsTA.loginCms(cmsFirmadoBase64);
                #endregion

                #region Analizo el Login Ticket Response recibido del WSAA
                XmlLoginTicketResponse = new XmlDocument();
                XmlLoginTicketResponse.LoadXml(loginTicketResponse);
                this.UniqueId = UInt32.Parse(XmlLoginTicketResponse.SelectSingleNode("//uniqueId").InnerText);
                this.GenerationTime = DateTime.Parse(XmlLoginTicketResponse.SelectSingleNode("//generationTime").InnerText);
                this.ExpirationTime = DateTime.Parse(XmlLoginTicketResponse.SelectSingleNode("//expirationTime").InnerText);
                this.Sign = XmlLoginTicketResponse.SelectSingleNode("//sign").InnerText;
                this.Token = XmlLoginTicketResponse.SelectSingleNode("//token").InnerText;
                #endregion

                #region Actualizo Ticket en la Base de Datos
                enTA.Service = this.wsBizService;
                enTA.GenDate = this.GenerationTime;
                enTA.ExpDate = this.ExpirationTime;
                enTA.Sign = this.Sign;
                enTA.Token = this.Token;
                enTA.Testing = this.wsTesting;
                daTickets oBdl = new daTickets();
                int Flag = oBdl.UpdTickets(enTA, this.appUserLog);
                #endregion

                return enTA;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
