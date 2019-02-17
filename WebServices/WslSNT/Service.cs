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

namespace WslSNT
{
    public class Service 
    {
        #region Constructor
        private ServiceReference.IWebServicePortTypeChannel ws;
        private string WsUrl = "";
        private string WsUser = "";
        private string WsPass = "";
        public string User = "";
        public string Pass = "";
        public Service(string WsUrl, string WsUser, string WsPass, string User, string Pass)
        {
            try
            {
                this.WsUrl = WsUrl;
                this.WsUser = WsUser;
                this.WsPass = WsPass;
                this.User = User;
                this.Pass = Pass;
                ws = SetService();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetService
        private ServiceReference.IWebServicePortTypeChannel SetService()
        {
            CustomBinding customBinding = (CustomBinding)CreateMultiFactorAuthenticationBinding();
            EndpointAddress endpointAddress = new EndpointAddress(this.WsUrl);
            ServiceReference.IWebServicePortTypeChannel proxy = ChannelFactory<ServiceReference.IWebServicePortTypeChannel>.CreateChannel(customBinding, endpointAddress);
            ServicePointManager.ServerCertificateValidationCallback += new System.Net.Security.RemoteCertificateValidationCallback(customXertificateValidation);
            ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3;
            ChannelFactory _bankChannel = new ChannelFactory<ServiceReference.IWebServicePortTypeChannel>(customBinding, this.WsUrl);
            ChannelFactory<ServiceReference.IWebServicePortTypeChannel> channelFactory = null;
            ServiceReference.IWebServicePortTypeChannel client = null;
            channelFactory = new ChannelFactory<ServiceReference.IWebServicePortTypeChannel>(customBinding, endpointAddress);
            channelFactory.Credentials.UserName.UserName = this.WsUser;
            channelFactory.Credentials.UserName.Password = this.WsPass;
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

        #region CancelTransac
        public string CancelTransac(long idTransaccion)
        {
            //wsSNT.Service client = new wsSNT.Service(
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
            //MessageBox.Show(client.CancelTransac(idTransaccion));

            string RetVal = "";
            try
            {
                ServiceReference.sendCancelacTransacc request = new ServiceReference.sendCancelacTransacc(idTransaccion, this.User, this.Pass);
                ServiceReference.sendCancelacTransaccResponse response = ws.sendCancelacTransacc(request);
                ServiceReference.webServiceResult Result = response.@return;
                string strRespuesta = Result.errores != null ? Result.errores[0]._d_error : "Transaccion Aprobada Nº: " + Result.codigoTransaccion.ToString();
                RetVal = "ME CONECTE RE BIEN AL SISTEMA NACIONAL DE TRAZABILIDAD" + Environment.NewLine + Environment.NewLine +
                    "SERVICEREFERENCE" + Environment.NewLine + Environment.NewLine + strRespuesta;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
