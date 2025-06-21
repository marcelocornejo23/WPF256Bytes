using System.Xml.Serialization;

namespace WebROS.Models
{
    #region SolicitudConsultaDisponibilidadProductos
    [XmlRoot("SolicitudConsultaDisponibilidadProductos")]
    public class SolicitudConsultaDisponibilidadProductos
    {
        public int CodigoCliente { get; set; }
        public SolicitudConsultaDisponibilidadProductosRenglones Renglones { get; set; }
    }
    #endregion

    #region SolicitudConsultaDisponibilidadProductosRenglones
    public class SolicitudConsultaDisponibilidadProductosRenglones
    {
        [XmlElement("Renglon")]
        public SolicitudConsultaDisponibilidadProductosRenglon[] Renglon { get; set; }
    }
    #endregion

    #region SolicitudConsultaDisponibilidadProductosRenglon
    public class SolicitudConsultaDisponibilidadProductosRenglon
    {
        public SolicitudConsultaDisponibilidadProductosProducto Producto { get; set; }
        public int Cantidad { get; set; }
    }
    #endregion

    #region SolicitudConsultaDisponibilidadProductosProducto
    public class SolicitudConsultaDisponibilidadProductosProducto
    {
        public string Troquel { get; set; }
        public string CodigoBarras { get; set; }
        public int CodigoAlfabeta { get; set; }
    }
    #endregion

    #region RespuestaConsultaDisponibilidadProductos
    [XmlRoot("RespuestaConsultaDisponibilidadProductos")]
    public class RespuestaConsultaDisponibilidadProductos
    {
        public int CodigoCliente { get; set; }
        public int CodigoFacturacion { get; set; }
        public RespuestaConsultaDisponibilidadProductosRenglones Renglones { get; set; }
    }
    #endregion

    #region RespuestaConsultaDisponibilidadProductosRenglones
    public class RespuestaConsultaDisponibilidadProductosRenglones
    {
        [XmlElement("Renglon")]
        public RespuestaConsultaDisponibilidadProductosRenglon[] Renglon { get; set; }
    }
    #endregion

    #region RespuestaConsultaDisponibilidadProductosRenglon
    public class RespuestaConsultaDisponibilidadProductosRenglon
    {
        public RespuestaConsultaDisponibilidadProductosProducto Producto { get; set; }
        public int CantidadDisponible { get; set; }
        public decimal PrecioAFacturar { get; set; }
        public int ConfirmacionDisponibilidad { get; set; }
    }
    #endregion

    #region RespuestaConsultaDisponibilidadProductosProducto
    public class RespuestaConsultaDisponibilidadProductosProducto
    {
        public string Troquel { get; set; }
        public string CodigoBarras { get; set; }
        public int CodigoAlfabeta { get; set; }
        public string Nombre { get; set; }
    }
    #endregion
}