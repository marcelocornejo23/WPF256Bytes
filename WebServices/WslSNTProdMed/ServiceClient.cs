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
using WslSNTProdMed.ServiceReference;

namespace WslSNTProdMed
{
    public class ServiceClient
    {
        #region Constructor
        private IWebServiceChannel client;
        private string WsUrl = "";
        private string WsUser = "";
        private string WsPass = "";
        public string User = "";
        public string Pass = "";
        public ServiceClient(string WsUrl, string WsUser, string WsPass, string User, string Pass)
        {
            try
            {
                this.WsUrl = WsUrl;
                this.WsUser = WsUser;
                this.WsPass = WsPass;
                this.User = User;
                this.Pass = Pass;
                client = SetService();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetService
        private IWebServiceChannel SetService()
        {
            CustomBinding customBinding = (CustomBinding)CreateMultiFactorAuthenticationBinding();
            EndpointAddress endpointAddress = new EndpointAddress(this.WsUrl);
            IWebServiceChannel proxy = ChannelFactory<IWebServiceChannel>.CreateChannel(customBinding, endpointAddress);
            ServicePointManager.ServerCertificateValidationCallback += new System.Net.Security.RemoteCertificateValidationCallback(customXertificateValidation);
            ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3;
            ChannelFactory _bankChannel = new ChannelFactory<IWebServiceChannel>(customBinding, this.WsUrl);
            ChannelFactory<IWebServiceChannel> channelFactory = null;
            IWebServiceChannel client = null;
            channelFactory = new ChannelFactory<IWebServiceChannel>(customBinding, endpointAddress);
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


        #region 01-SendCancelacTransacc
        public sendCancelacTransaccResponse SendCancelacTransacc(long idTransaccion)
        {
            try
            {
                sendCancelacTransacc request = new sendCancelacTransacc(idTransaccion, this.User, this.Pass);
                sendCancelacTransaccResponse response = client.sendCancelacTransacc(request);
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region 09-SendCancelacTransaccParcial
        public sendCancelacTransaccParcialResponse SendCancelacTransaccParcial(long idTransaccion, string GTIN, string Serie)
        {
            try
            {
                sendCancelacTransaccParcial request = new sendCancelacTransaccParcial(idTransaccion, this.User, this.Pass,
                    GTIN, Serie);
                sendCancelacTransaccParcialResponse response = client.sendCancelacTransaccParcial(request);
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region 11-GetTransaccionesWS
        public getTransaccionesWSResponse GetTransaccionesWS(long idTransaccion,
            string GLNOrigen, string GLNDestino, string GTIN, long idEvento,
            string FechaOpeDesde, string FechaOpeHasta, string FechaTranDesde, string FechaTranHasta,
            string FechaVencimientoDesde, string FechaVencimientoHasta, string nroRemito, string nroFactura,
            long estadoTransaccion, long NumeroPagina = -1, long idPrograma = -1)
        {
            try
            {


                string glnAgenteInformador = "";
                string lote = "";
                string serie = "";
                long idProvincia = -1;
                long pagina = -1;
                long offset = -1;
                string orderBy ="";
                getTransaccionesWS request = new getTransaccionesWS(this.User, this.Pass, idTransaccion, GLNOrigen,
                                                                    GLNDestino, glnAgenteInformador, GTIN, lote,
                                                                    serie, idEvento,
                                                                    FechaOpeDesde, FechaOpeHasta, FechaTranDesde, FechaTranHasta, FechaVencimientoDesde, FechaVencimientoHasta,
                                                                    nroRemito, nroFactura, idProvincia,
                                                                    estadoTransaccion, pagina, offset, orderBy);
                getTransaccionesWSResponse response = client.getTransaccionesWS(request);

                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
