using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Ventas
{
    #region enRemitoDesProd
    public class enRemitoDesProd : Edl256.cmBaseINot
    {
        public int DocID { get; set; }
        public int Item { get; set; }
        public int ProductID { get; set; }
        public string Producto { get; set; }
        public string Laboratorio { get; set; }
        public string Obs { get; set; }
        public string Lote { get; set; }
        public string Vto { get; set; }
        public int Cantidad { get; set; }
        public string Serie { get; set; }
    }
    #endregion

    #region enRemitoCabecera
    public class enRemitoCabecera : EdlERP.Comprobantes.enComprobante
    {
        public int DocID { get; set; }
        public int ComprobanteConcepto { get; set; }
        public int ComprobanteCopia { get; set; }
        public string ComprobanteLetra { get; set; }
        public int ComprobanteCodigo { get; set; }
        public string Comprobante { get; set; }
        public int ComprobantePuntoVenta { get; set; }
        public int ComprobanteNumero { get; set; }
        public string ComprobanteCodigoBarras { get; set; }
        public DateTime FechaEmision { get; set; }
        public int AgenteCodigo { get; set; }
        public string Agente { get; set; }
        public string AgenteGln { get; set; }
        public string AgenteDomicilio { get; set; }
        public string AgenteLocalidad { get; set; }
        public string AgenteProvincia { get; set; }
        public string AgenteCodigoPostal { get; set; }
        public int EntidadCodigo { get; set; }
        public string EntidadCuit { get; set; }
        public string Entidad { get; set; }
        public string EntidadLocalidad { get; set; }
        public string EntidadProvincia { get; set; }
        public string EntidadTipo { get; set; }
        public string Transporte { get; set; }
        public string ObservacionesCabecera { get; set; }
        public string ObservacionesPie { get; set; }
        public string CAE { get; set; }
        public DateTime CAEFechaVencimiento { get; set; }
        public string CAECodificado { get; set; }
        public string CAECodigoBarras { get; set; }
        public int DetalleTipo { get; set; }
        public string ObsAdicionales1 { get; set; }
        public string ObsAdicionales2 { get; set; }
        public string ObsAdicionales3 { get; set; }
        public string ObsAdicionales4 { get; set; }
        public string ObsAdicionales5 { get; set; }
        public string ObsAdicionales6 { get; set; }
        public bool Anulado { get; set; }
    }
    #endregion

    #region enDocRemito
    public class enDocRemito: enRemitoCabecera
    {
        public List<enRemitoDesProd> Productos = new List<enRemitoDesProd>();
    }
    #endregion

    #region enRemitos
    public class enRemitos 
    {
        public List<EdlDRO.Ventas.enRemitoCabecera> Cabecera = new List<EdlDRO.Ventas.enRemitoCabecera>();
        public List<enRemitoDesProd> Productos = new List<enRemitoDesProd>();
    }
    #endregion
}
