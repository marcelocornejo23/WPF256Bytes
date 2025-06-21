using System;
using System.Collections.Generic;

namespace WebROS.Models
{
    #region enPedido
    public class enPedido
    {
        public int NumeroPedido { get; set; }
        public int CodigoCliente { get; set; }
        public int CodigoFacturacion { get; set; }
        public string CodigoConvenio { get; set; }
        public string CriterioReposicion { get; set; }
        public string TipoPedido { get; set; }
        public int TipoEnvio { get; set; }
        public int CodigoEstado { get; set; }
        public int EstadoPedido { get; set; }
        public int IdMotivoRechazo { get; set; }
        public string DescripcionMotivoRechazo { get; set; }
        public int IdEstadoCliente { get; set; }
        public int NumeroReferencia { get; set; }
        public string NumeroComprobante { get; set; }
        public DateTime FechaEntrega { get; set; }
        public int YaSolicitado { get; set; }
        public List<enPedidoRenglon> Renglones { get; set; }
    }
    #endregion

    #region enPedidoRenglon
    public class enPedidoRenglon
    {
        public int NumeroPedido { get; set; }
        public int NumeroRenglon { get; set; }
        public int CodigoAlfaBeta { get; set; }
        public string CodigoBarras { get; set; }
        public string Troquel { get; set; }
        public decimal PrecioPublico { get; set; }
        public decimal PrecioReferencia { get; set; }
        public string AutorizacionNumero { get; set; }
        public int AutorizacionNumeroRenglon { get; set; }
        public string OfertaNumero { get; set; }
        public string OfertaNumeroCombo { get; set; }
        public string OfertaCodigo { get; set; }
        public int OfertaCantidadFacturar { get; set; }
        public int NumeroReferenciaRenglon { get; set; }
        public decimal PrecioFacturado { get; set; }
        public int CantidadPedida { get; set; }
        public int CantidadFacturada { get; set; }
        public int CantidadEnFalta { get; set; }
        public int CantidadEnConflicto { get; set; }
        public int NumeroReferencia { get; set; }
        public DateTime FechaEntrega { get; set; }
    }
    #endregion
    public class enDocPedido : enPedido
    {
        public List<enPedidoRenglon> Renglones = new List<enPedidoRenglon>();
    }
}