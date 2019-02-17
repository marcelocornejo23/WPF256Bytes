using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security.Tokens;
using System.Net;
using System.Xml;
using System.Security;

namespace WslAfipLogin
{
    public class Service 
    {
        #region Constructor
        private string wsBizService = "";
        private string wsLogServiceUrl = "";
        private string wsCertificatePath = "";
        private string appUserLog = "";
        public Service(string wsBizService, string wsLogServiceUrl, string wsCertificatePath, string AppUserLog)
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

        #region SetService
        private ServiceReference.LoginCMSChannel SetService()
        {
            CustomBinding customBinding = (CustomBinding)CreateMultiFactorAuthenticationBinding();
            EndpointAddress endpointAddress = new EndpointAddress(this.wsLogServiceUrl);
            ServiceReference.LoginCMSChannel proxy = ChannelFactory<ServiceReference.LoginCMSChannel>.CreateChannel(customBinding, endpointAddress);
            ServicePointManager.ServerCertificateValidationCallback += new System.Net.Security.RemoteCertificateValidationCallback(customXertificateValidation);
            ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3;
            ChannelFactory _bankChannel = new ChannelFactory<ServiceReference.LoginCMSChannel>(customBinding, this.wsLogServiceUrl);
            ChannelFactory<ServiceReference.LoginCMSChannel> channelFactory = null;
            ServiceReference.LoginCMSChannel client = null;
            channelFactory = new ChannelFactory<ServiceReference.LoginCMSChannel>(customBinding, endpointAddress);
            client = channelFactory.CreateChannel();
            return client;
        }

        private static Binding CreateMultiFactorAuthenticationBinding()
        {
            HttpsTransportBindingElement httpTransport = new HttpsTransportBindingElement();
            CustomBinding binding = new CustomBinding();
            binding.Name = "myCustomBinding";
            TransportSecurityBindingElement messageSecurity = TransportSecurityBindingElement.CreateUserNameOverTransportBindingElement();
            messageSecurity.IncludeTimestamp = false;
            messageSecurity.MessageSecurityVersion = MessageSecurityVersion.WSSecurity11WSTrust13WSSecureConversation13WSSecurityPolicy12;
            messageSecurity.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
            messageSecurity.SetKeyDerivation(false);
            TextMessageEncodingBindingElement Quota = new TextMessageEncodingBindingElement(MessageVersion.Soap11, System.Text.Encoding.UTF8);
            Quota.ReaderQuotas.MaxDepth = 32;
            Quota.ReaderQuotas.MaxStringContentLength = Int32.MaxValue;
            Quota.ReaderQuotas.MaxArrayLength = 16384;
            Quota.ReaderQuotas.MaxBytesPerRead = 4096;
            Quota.ReaderQuotas.MaxNameTableCharCount = 16384;
            binding.Elements.Add(Quota);
            binding.Elements.Add(messageSecurity);
            binding.Elements.Add(httpTransport);
            return binding;
        }

        private static bool customXertificateValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            if (true)
            {
                return true;
            }
        }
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

                //CORREGIR, NO FUNCIONA

                //ServiceReference.LoginCMSClient wsTA = new ServiceReference.LoginCMSClient();
                //loginTicketResponse = wsTA.loginCms(cmsFirmadoBase64);
                ServiceReference.LoginCMSChannel ws = SetService();
                ServiceReference.loginCmsRequest request = new ServiceReference.loginCmsRequest(cmsFirmadoBase64);
                ServiceReference.loginCmsResponse response = ws.loginCms(request);
                loginTicketResponse = response.loginCmsReturn;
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