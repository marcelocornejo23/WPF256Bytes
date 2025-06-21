using System.Xml.Serialization;

namespace WebROS.Models
{
    #region SolicitudPedido
    [XmlRoot("SolicitudPedido")]
    public class SolicitudPedido
    {
        public int NumeroPedido { get; set; }
        public int CodigoCliente { get; set; }
        public int CodigoFacturacion { get; set; }
        public string CodigoConvenio { get; set; }
        public string CriterioReposicion { get; set; }
        public string TipoPedido { get; set; }
        public int TipoEnvio { get; set; }
        public SolicitudPedidoRenglones Renglones { get; set; }
    }
    #endregion

    #region SolicitudPedidosRenglones
    public class SolicitudPedidoRenglones
    {
        [XmlElement("Renglon")]
        public SolicitudPedidoRenglon[] Renglon { get; set; }
    }
    #endregion

    #region SolicitudPedidoRenglon
    public class SolicitudPedidoRenglon
    {
        public int NumeroRenglon { get; set; }
        public SolicitudPedidoProducto Producto { get; set; }
        public int Cantidad { get; set; }
        public SolicitudPedidoAutorizacion Autorizacion { get; set; }
        public SolicitudPedidoOferta Oferta { get; set; }
    }
    #endregion

    #region SolicitudPedidoProducto
    public class SolicitudPedidoProducto
    {
        public string Troquel { get; set; }
        public string CodigoBarras { get; set; }
        public int CodigoAlfabeta { get; set; }
        public decimal PrecioPublico { get; set; }
        public decimal PrecioReferencia { get; set; }
    }
    #endregion

    #region SolicitudPedidoAutorizacion
    public class SolicitudPedidoAutorizacion
    {
        public string NumeroAutorizacion { get; set; }
        public int RenglonAutorizacion { get; set; }
    }
    #endregion

    #region SolicitudPedidoOferta
    public class SolicitudPedidoOferta
    {
        public string NumeroOferta { get; set; }
        public int RenglonOferta { get; set; }
        public string NumeroCombo { get; set; }
        public string CodigoLaboratorio { get; set; }
        public string CodigoOferta { get; set; }
        public int CantidadAFacturar { get; set; }
    }
    #endregion

    #region RespuestaPedido
    [XmlRoot("RespuestaPedido")]
    public class RespuestaPedido
    {
        public int NodoPedido { get; set; }
        public int NumeroPedido { get; set; }
        public RespuestaEstadoPedido EstadoPedido { get; set; }
        public int EstadoCliente { get; set; }
        public string NumeroReferencia { get; set; }
        public string NumeroComprobante { get; set; }
        public string FechaEntrega { get; set; }
        public int YaSolicitado { get; set; }
        public RespuestaPedidoRenglones Renglones { get; set; }
    }
    #endregion

    #region RespuestaEstadoPedido
    public class RespuestaEstadoPedido
    {
        public int Codigo { get; set; }
        public int MotivoRechazo { get; set; }
        public string DescripcionRechazo { get; set; }
    }
    #endregion

    #region RespuestaPedidosRenglones
    public class RespuestaPedidoRenglones
    {
        [XmlElement("Renglon")]
        public RespuestaPedidoRenglon[] Renglon { get; set; }
    }
    #endregion

    #region RespuestaPedidoRenglon
    public class RespuestaPedidoRenglon
    {
        public int NumeroRenglon { get; set; }
        public int NumeroReferenciaRenglon { get; set; }
        public RespuestaPedidoProducto Producto { get; set; }
        public decimal PrecioFacturado { get; set; }
        public int CantidadFacturada { get; set; }
        public int CantidadEnFalta { get; set; }
        public int CantidadEnConflicto { get; set; }
        public int MotivoConflicto { get; set; }
        public int NumeroReferencia { get; set; }
        public string FechaEntrega { get; set; }
    }
    #endregion

    #region RespuestaPedidoProducto
    public class RespuestaPedidoProducto
    {
        public string Troquel { get; set; }
        public string CodigoBarras { get; set; }
        public int CodigoAlfabeta { get; set; }
        public string Nombre { get; set; }
    }
    #endregion
}