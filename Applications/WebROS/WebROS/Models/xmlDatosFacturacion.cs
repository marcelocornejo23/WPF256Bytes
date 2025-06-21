using System.Xml.Serialization;

namespace WebROS.Models
{
    #region SolicitudDatosFacturacion
    [XmlRoot("SolicitudDatosFacturacion")]
    public class SolicitudDatosFacturacion
    {
        public int CodigoCliente { get; set; }
        public int CodigoFacturacion { get; set; }
        public SolicitudDatosFacturacionPedidos Pedidos { get; set; }
    }
    #endregion

    #region SolicitudDatosFacturacionPedidos
    public class SolicitudDatosFacturacionPedidos
    {
        [XmlElement("Pedido")]
        public SolicitudDatosFacturacionPedido[] Pedido { get; set; }
    }
    #endregion

    #region SolicitudDatosFacturacionPedido
    public class SolicitudDatosFacturacionPedido
    {
        public int NumeroPedido { get; set; }
        public int NumeroReferencia { get; set; }
    }
    #endregion

    #region RespuestaDatosFacturacion
    [XmlRoot("RespuestaDatosFacturacion")]
    public class RespuestaDatosFacturacion
    {
        public int CodigoCliente { get; set; }
        public RespuestaDatosFacturacionPedidos Pedidos { get; set; }
    }
    #endregion

    #region RespuestaDatosFacturacionPedidos
    public class RespuestaDatosFacturacionPedidos
    {
        [XmlElement("Pedido")]
        public RespuestaDatosFacturacionPedido[] Pedido { get; set; }
    }
    #endregion

    #region RespuestaDatosFacturacionPedido
    public class RespuestaDatosFacturacionPedido
    {
        public int NodoPedido { get; set; }
        public int NumeroPedido { get; set; }
        public string NumeroReferencia { get; set; }
        public int EstadoPedido { get; set; }
        public RespuestaDatosFacturacionRenglones Renglones { get; set; }
    }
    #endregion

    #region RespuestaDatosFacturacionRenglones
    public class RespuestaDatosFacturacionRenglones
    {
        [XmlElement("Renglon")]
        public RespuestaDatosFacturacionRenglon[] Renglon { get; set; }
    }
    #endregion

    #region RespuestaDatosFacturacionRenglon
    public class RespuestaDatosFacturacionRenglon
    {
        public int NumeroRenglon { get; set; }
        public RespuestaDatosFacturacionProducto Producto { get; set; }
        public RespuestaDatosFacturacionFacturacion Facturacion { get; set; }
    }
    #endregion

    #region RespuestaDatosFacturacionFacturacion
    public class RespuestaDatosFacturacionFacturacion
    {
        public string NumeroComprobante { get; set; }
        public string FechaComprobante { get; set; }
        public int CantidadFacturada { get; set; }
        public decimal PrecioFacturado { get; set; }
        public decimal ImporteTotalRenglon { get; set; }
        public decimal ImporteNetoRenglon { get; set; }
        public int CantidadEnFalta { get; set; }
        public int CantidadEnConflicto { get; set; }
        public int MotivoConflicto { get; set; }
    }
    #endregion

    #region RespuestaDatosFacturacionProducto
    public class RespuestaDatosFacturacionProducto
    {
        public string Troquel { get; set; }
        public string CodigoBarras { get; set; }
        public int CodigoAlfabeta { get; set; }
    }
    #endregion
}