using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security.Tokens;
using System.Text;
using WsConnector.ServiceReference;

namespace WsConnector
{
    public class ServiceClient
    {

        private string EndPointAddr = "";
        private string WsUser = "";
        private string WsPass = "";
        public ServiceClient(string EndPointAddr, string WsUser, string WsPass)
        {

            this.EndPointAddr = EndPointAddr;
            this.WsUser = WsUser;
            this.WsPass = WsPass;
        }

        #region GetClient
        private IWebServicePortTypeChannel GetClient()
        {

            CustomBinding customBinding = (CustomBinding)CreateMultiFactorAuthenticationBinding();

            EndpointAddress endpointAddress = new EndpointAddress(this.EndPointAddr);

            IWebServicePortTypeChannel proxy = ChannelFactory<IWebServicePortTypeChannel>.CreateChannel(customBinding, endpointAddress);
            ServicePointManager.ServerCertificateValidationCallback += new System.Net.Security.RemoteCertificateValidationCallback(customXertificateValidation);
            ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls;//System.Net.SecurityProtocolType.Ssl3;

            ChannelFactory _bankChannel = new ChannelFactory<IWebServicePortTypeChannel>(customBinding, this.EndPointAddr);

            ChannelFactory<IWebServicePortTypeChannel> channelFactory = null;
            IWebServicePortTypeChannel client = null;

            channelFactory = new ChannelFactory<IWebServicePortTypeChannel>(customBinding, endpointAddress);
            channelFactory.Credentials.UserName.UserName = this.WsUser;
            channelFactory.Credentials.UserName.Password = this.WsPass;
            client = channelFactory.CreateChannel();
            return client;
        }

        public static Binding CreateMultiFactorAuthenticationBinding()
        {
            HttpsTransportBindingElement httpTransport = new HttpsTransportBindingElement();
            httpTransport.MaxReceivedMessageSize = int.MaxValue;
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



        #region SendMedicamentos
        public sendMedicamentosResponse SendMedicamentos(medicamentosDTO[] medicamentos, string usr, string pass)
        {
            IWebServicePortTypeChannel client = GetClient();

            try
            {
                sendMedicamentos request = new sendMedicamentos(medicamentos, usr, pass);
                sendMedicamentosResponse response = client.sendMedicamentos(request);
                return response;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region SendCancelacTransac
        public sendCancelacTransaccResponse SendCancelacTransac(long idTransaccion, string usr, string pass)
        {
            IWebServicePortTypeChannel client = GetClient();

            try
            {
                sendCancelacTransacc request = new sendCancelacTransacc(idTransaccion, usr, pass);
                sendCancelacTransaccResponse response = client.sendCancelacTransacc(request);
                return response;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region SendAlertaTransac
        public sendAlertaTransaccResponse SendAlertaTransac(long[] idTransaccion, string usr, string pass)
        {
            IWebServicePortTypeChannel client = GetClient();

            try
            {
                sendAlertaTransacc request = new sendAlertaTransacc(usr, pass, idTransaccion);
                sendAlertaTransaccResponse response = client.sendAlertaTransacc(request);
                return response;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region GetTransaccionesNoConfirmadas
        public getTransaccionesNoConfirmadasResponse getTransaccionesNoConfirmadas(long idTransaccion, string usr, string pass, string GLNInformador, string GLNOrigen, string GLNDestino, string GTIN, long idEvento, string fechaOpeDesde, string fechaOpeHasta, string fechaTranDesde, string fechaTranHasta, string fechaVencimientoDesde, string fechaVencimientoHasta, string nroRemito, string nroFactura, long estadoTransaccion, string lote, string serie)
        {
            IWebServicePortTypeChannel client = GetClient();

            try
            {
                getTransaccionesNoConfirmadas request = new getTransaccionesNoConfirmadas(usr, pass, idTransaccion, GLNInformador, GLNOrigen, GLNDestino, GTIN, 
                    idEvento, fechaOpeDesde, fechaOpeHasta, fechaTranDesde, fechaTranHasta, fechaVencimientoDesde, fechaVencimientoHasta, nroRemito, nroFactura, estadoTransaccion, lote, serie);
                getTransaccionesNoConfirmadasResponse response = client.getTransaccionesNoConfirmadas(request);
                return response;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region SendConfirmaTransac
        public sendConfirmaTransaccResponse sendConfirmaTransac(confirmacionTransaccionDTO[]  confirmacionTransac, string usr, string pass)
        {
            IWebServicePortTypeChannel client = GetClient();

            try
            {
                sendConfirmaTransacc request = new sendConfirmaTransacc(usr, pass, confirmacionTransac);
                sendConfirmaTransaccResponse response = client.sendConfirmaTransacc(request);
                return response;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        #endregion

        #region 13-GetCatalogoElectronicoByGTIN
        public getCatalogoElectronicoByGTINResponse GetCatalogoElectronicoByGTIN(string usr, string pass, string CUIT, string GTIN,
            string Descripcion, string idMonodroga,
            long NumeroPagina = 1, long RenglonesPorPagina = 100)
        {
            IWebServicePortTypeChannel client = GetClient();

            try
            {
                getCatalogoElectronicoByGTIN request = new getCatalogoElectronicoByGTIN(usr, pass,
                    CUIT, GTIN, Descripcion, idMonodroga);
                getCatalogoElectronicoByGTINResponse response = client.getCatalogoElectronicoByGTIN(request);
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