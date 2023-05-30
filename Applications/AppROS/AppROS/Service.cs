using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel.Channels;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace AppROS
{
    //public class Service
    //{
    //    private long renglonesporpagina = 100;

    //    #region Constructor
    //    private IWebServicePortTypeChannel client;
    //    private string WsUrl = "";
    //    private string WsUser = "";
    //    private string WsPass = "";
    //    public string User = "";
    //    public string Pass = "";
    //    public Service(string WsUrl, string WsUser, string WsPass, string User, string Pass)
    //    {
    //        try
    //        {
    //            this.WsUrl = WsUrl;
    //            this.WsUser = WsUser;
    //            this.WsPass = WsPass;
    //            this.User = User;
    //            this.Pass = Pass;
    //            client = SetService();
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region SetService
    //    private IWebServicePortTypeChannel SetService()
    //    {
    //        CustomBinding customBinding = (CustomBinding)CreateMultiFactorAuthenticationBinding();
    //        EndpointAddress endpointAddress = new EndpointAddress(this.WsUrl);
    //        IWebServicePortTypeChannel proxy = ChannelFactory<IWebServicePortTypeChannel>.CreateChannel(customBinding, endpointAddress);
    //        ServicePointManager.ServerCertificateValidationCallback += new System.Net.Security.RemoteCertificateValidationCallback(customXertificateValidation);
    //        ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3;
    //        ChannelFactory _bankChannel = new ChannelFactory<IWebServicePortTypeChannel>(customBinding, this.WsUrl);
    //        ChannelFactory<IWebServicePortTypeChannel> channelFactory = null;
    //        IWebServicePortTypeChannel client = null;
    //        channelFactory = new ChannelFactory<IWebServicePortTypeChannel>(customBinding, endpointAddress);
    //        channelFactory.Credentials.UserName.UserName = this.WsUser;
    //        channelFactory.Credentials.UserName.Password = this.WsPass;
    //        client = channelFactory.CreateChannel();
    //        return client;
    //    }

    //    private static Binding CreateMultiFactorAuthenticationBinding()
    //    {
    //        HttpsTransportBindingElement httpTransport = new HttpsTransportBindingElement();
    //        httpTransport.MaxReceivedMessageSize = int.MaxValue;
    //        CustomBinding binding = new CustomBinding();
    //        binding.Name = "myCustomBinding";
    //        binding.SendTimeout = new TimeSpan(0, 5, 0);
    //        TransportSecurityBindingElement messageSecurity = TransportSecurityBindingElement.CreateUserNameOverTransportBindingElement();
    //        messageSecurity.IncludeTimestamp = false;
    //        messageSecurity.MessageSecurityVersion = MessageSecurityVersion.WSSecurity11WSTrust13WSSecureConversation13WSSecurityPolicy12;
    //        messageSecurity.SecurityHeaderLayout = SecurityHeaderLayout.Strict;
    //        messageSecurity.SetKeyDerivation(false);
    //        TextMessageEncodingBindingElement Quota = new TextMessageEncodingBindingElement(MessageVersion.Soap11, System.Text.Encoding.UTF8);
    //        Quota.ReaderQuotas.MaxDepth = 32;
    //        Quota.ReaderQuotas.MaxStringContentLength = Int32.MaxValue;
    //        Quota.ReaderQuotas.MaxBytesPerRead = Int32.MaxValue;
    //        Quota.ReaderQuotas.MaxArrayLength = Int32.MaxValue;
    //        Quota.ReaderQuotas.MaxNameTableCharCount = 16384;
    //        binding.Elements.Add(Quota);
    //        binding.Elements.Add(messageSecurity);
    //        binding.Elements.Add(httpTransport);
    //        return binding;
    //    }


    //    private static bool customXertificateValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
    //    {
    //        if (true)
    //        {
    //            return true;
    //        }
    //    }
    //    #endregion


    //    #region 01-SendCancelacTransacc
    //    public sendCancelacTransaccResponse SendCancelacTransacc(long idTransaccion)
    //    {
    //        try
    //        {
    //            sendCancelacTransacc request = new sendCancelacTransacc(idTransaccion, this.User, this.Pass);
    //            sendCancelacTransaccResponse response = client.sendCancelacTransacc(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 02-SendMedicamentosDHSerie
    //    public sendMedicamentosDHSerieResponse SendMedicamentosDHSerie(medicamentosDTODHSerie[] medicamentos)
    //    {
    //        try
    //        {
    //            sendMedicamentosDHSerie request = new sendMedicamentosDHSerie(medicamentos, this.User, this.Pass);
    //            sendMedicamentosDHSerieResponse response = client.sendMedicamentosDHSerie(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 03-SendMedicamentos
    //    public sendMedicamentosResponse SendMedicamentos(medicamentosDTO[] medicamentos)
    //    {
    //        try
    //        {
    //            sendMedicamentos request = new sendMedicamentos(medicamentos, this.User, this.Pass);
    //            sendMedicamentosResponse response = client.sendMedicamentos(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 04-SendMedicamentosFraccion
    //    //Por el momento este método está en desuso.Utilizar SendMedicamentos dado que no se informan actualmente fraccionamiento de productos. 
    //    public sendMedicamentosFraccionResponse SendMedicamentosFraccion(medicamentosDTOFraccion[] medicamentos)
    //    {
    //        try
    //        {
    //            sendMedicamentosFraccion request = new sendMedicamentosFraccion(medicamentos, this.User, this.Pass);
    //            sendMedicamentosFraccionResponse response = client.sendMedicamentosFraccion(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 05-SendConfirmaTransac
    //    public sendConfirmaTransaccResponse SendConfirmaTransac(confirmacionTransaccionDTO[] confirmacionTransac)
    //    {
    //        try
    //        {
    //            sendConfirmaTransacc request = new sendConfirmaTransacc(this.User, this.Pass, confirmacionTransac);
    //            sendConfirmaTransaccResponse response = client.sendConfirmaTransacc(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 06-SendAlertaTransac
    //    public sendAlertaTransaccResponse SendAlertaTransac(long[] idTransaccion)
    //    {
    //        try
    //        {
    //            sendAlertaTransacc request = new sendAlertaTransacc(this.User, this.Pass, idTransaccion);
    //            sendAlertaTransaccResponse response = client.sendAlertaTransacc(request);
    //            return response;
    //        }
    //        catch (Exception e)
    //        {
    //            throw e;
    //        }
    //    }
    //    #endregion

    //    #region 07-GetTransaccionesNoConfirmadas
    //    public getTransaccionesNoConfirmadasResponse GetTransaccionesNoConfirmadas(long idTransaccion,
    //        string GLNInformador, string GLNOrigen, string GLNDestino, string GTIN, long idEvento,
    //        string FechaOpeDesde, string FechaOpeHasta, string FechaTranDesde, string FechaTranHasta,
    //        string FechaVencimientoDesde, string FechaVencimientoHasta, string nroRemito, string nroFactura,
    //        long estadoTransaccion, string lote, string Serie,
    //        long NumeroPagina = 1, long RenglonesPorPagina = -1)
    //    {
    //        try
    //        {
    //            RenglonesPorPagina = RenglonesPorPagina == -1 ? renglonesporpagina : RenglonesPorPagina;
    //            getTransaccionesNoConfirmadas request = new getTransaccionesNoConfirmadas(this.User, this.Pass, idTransaccion,
    //                GLNInformador, GLNOrigen, GLNDestino, GTIN, idEvento,
    //                FechaOpeDesde, FechaOpeHasta, FechaTranDesde, FechaTranHasta, FechaVencimientoDesde, FechaVencimientoHasta,
    //                nroRemito, nroFactura, estadoTransaccion, lote, Serie,
    //                NumeroPagina, RenglonesPorPagina);
    //            getTransaccionesNoConfirmadasResponse response = client.getTransaccionesNoConfirmadas(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 08-GetConsultaStock
    //    public getConsultaStockResponse GetConsultaStock(string GTIN, string GLN, string NombreMedicamento,
    //        long CantidadUnidadesMedicamnto, string PresentacionMedicamento, string Lote,
    //        string Serie, long NumeroPagina = -1, long RenglonesPorPagina = -1)
    //    {
    //        try
    //        {
    //            RenglonesPorPagina = RenglonesPorPagina == -1 ? renglonesporpagina : RenglonesPorPagina;
    //            getConsultaStock request = new getConsultaStock(this.User, this.Pass, GTIN, GLN, NombreMedicamento,
    //                CantidadUnidadesMedicamnto, PresentacionMedicamento, Lote, Serie,
    //                NumeroPagina, RenglonesPorPagina);
    //            getConsultaStockResponse response = client.getConsultaStock(request);
    //            return response;
    //        }
    //        catch (Exception e)
    //        {
    //            throw e;
    //        }
    //    }
    //    #endregion

    //    #region 09-SendCancelacTransaccParcial
    //    public sendCancelacTransaccParcialResponse SendCancelacTransaccParcial(long idTransaccion, string GTIN, string Serie)
    //    {
    //        try
    //        {
    //            sendCancelacTransaccParcial request = new sendCancelacTransaccParcial(idTransaccion, this.User, this.Pass,
    //                GTIN, Serie);
    //            sendCancelacTransaccParcialResponse response = client.sendCancelacTransaccParcial(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 10-GetEnviosPropiosAlertados
    //    public getEnviosPropiosAlertadosResponse GetEnviosPropiosAlertados(long idTransaccion,
    //        string GLNInformador, string GLNOrigen, string GLNDestino, string GTIN, long idEvento,
    //        string FechaOpeDesde, string FechaOpeHasta, string FechaTranDesde, string FechaTranHasta,
    //        string FechaVencimientoDesde, string FechaVencimientoHasta, string nroRemito, string nroFactura,
    //        long NumeroPagina = 1, long RenglonesPorPagina = -1)
    //    {
    //        try
    //        {
    //            RenglonesPorPagina = RenglonesPorPagina == -1 ? renglonesporpagina : RenglonesPorPagina;
    //            getEnviosPropiosAlertados request = new getEnviosPropiosAlertados(this.User, this.Pass, idTransaccion,
    //                GLNInformador, GLNOrigen, GLNDestino, GTIN, idEvento,
    //                FechaOpeDesde, FechaOpeHasta, FechaTranDesde, FechaTranHasta, FechaVencimientoDesde, FechaVencimientoHasta,
    //                NumeroPagina, RenglonesPorPagina);
    //            getEnviosPropiosAlertadosResponse response = client.getEnviosPropiosAlertados(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 11-GetTransaccionesWS
    //    public getTransaccionesWSResponse GetTransaccionesWS(long idTransaccion,
    //        string GLNOrigen, string GLNDestino, string GTIN, long idEvento,
    //        string FechaOpeDesde, string FechaOpeHasta, string FechaTranDesde, string FechaTranHasta,
    //        string FechaVencimientoDesde, string FechaVencimientoHasta, string nroRemito, string nroFactura,
    //        long estadoTransaccion, long NumeroPagina = 1, long idPrograma = -1)
    //    {
    //        try
    //        {
    //            getTransaccionesWS request = new getTransaccionesWS(this.User, this.Pass, idTransaccion,
    //                GLNOrigen, GLNDestino, GTIN, idEvento,
    //                FechaOpeDesde, FechaOpeHasta, FechaTranDesde, FechaTranHasta, FechaVencimientoDesde, FechaVencimientoHasta,
    //                nroRemito, nroFactura, estadoTransaccion, NumeroPagina, idPrograma);
    //            getTransaccionesWSResponse response = client.getTransaccionesWS(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 12-GetCatalogoElectronicoByGLN
    //    public getCatalogoElectronicoByGLNResponse GetCatalogoElectronicoByGLN(string GLN, string CUIT,
    //        string Descripcion, long idProvincia, long idTipoAgente,
    //        long NumeroPagina = 1, long RenglonesPorPagina = -1)
    //    {
    //        try
    //        {
    //            string arg9 = "";
    //            RenglonesPorPagina = RenglonesPorPagina == -1 ? renglonesporpagina : RenglonesPorPagina;
    //            getCatalogoElectronicoByGLN request = new getCatalogoElectronicoByGLN(this.User, this.Pass,
    //                GLN, CUIT, Descripcion, idProvincia, idTipoAgente,
    //                NumeroPagina, RenglonesPorPagina, arg9);
    //            getCatalogoElectronicoByGLNResponse response = client.getCatalogoElectronicoByGLN(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 13-GetCatalogoElectronicoByGTIN
    //    public getCatalogoElectronicoByGTINResponse GetCatalogoElectronicoByGTIN(string CUIT, string GTIN,
    //        string Descripcion, string idMonodroga,
    //        long NumeroPagina = 1, long RenglonesPorPagina = -1)
    //    {
    //        try
    //        {
    //            RenglonesPorPagina = RenglonesPorPagina == -1 ? renglonesporpagina : RenglonesPorPagina;
    //            getCatalogoElectronicoByGTIN request = new getCatalogoElectronicoByGTIN(this.User, this.Pass,
    //                CUIT, GTIN, Descripcion, idMonodroga,
    //                NumeroPagina, RenglonesPorPagina);
    //            getCatalogoElectronicoByGTINResponse response = client.getCatalogoElectronicoByGTIN(request);
    //            return response;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    #endregion

    //    #region 14-SendAsignarNroAutorizacion
    //    public sendAsignarNroAutorizacionResponse SendAsignarNroAutorizacion(string GTIN,
    //        string Serie, string Autorizacion)
    //    {
    //        try
    //        {
    //            sendAsignarNroAutorizacion request = new sendAsignarNroAutorizacion(this.User, this.Pass,
    //                GTIN, Serie, Autorizacion);
    //            sendAsignarNroAutorizacionResponse response = client.sendAsignarNroAutorizacion(request);
    //            return response;
    //        }
    //        catch (Exception e)
    //        {
    //            throw e;
    //        }
    //    }
    //    #endregion

    //    #region 15-GetConsultaNumeroAutorizacion
    //    public getConsultaNumeroAutorizacionResponse getConsultaNumeroAutorizacion(string GTIN, string Serie)
    //    {
    //        try
    //        {
    //            getConsultaNumeroAutorizacion request = new getConsultaNumeroAutorizacion(this.User, this.Pass,
    //                GTIN, Serie);
    //            getConsultaNumeroAutorizacionResponse response = client.getConsultaNumeroAutorizacion(request);
    //            return response;
    //        }
    //        catch (Exception e)
    //        {
    //            throw e;
    //        }
    //    }
    //    #endregion
    //}
}
