using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Contabilidad
{
    #region enDocRetencion
    public class enDocRetencion : EdlERP.Comprobantes.enComprobante
    {
        public int DocID { get; set; }
        public int ComprobanteCopia { get; set; }
        public string ComprobanteDescripcion { get; set; }
        public string Comprobante { get; set; }
        public int ComprobantePunto { get; set; }
        public int ComprobanteNumero { get; set; }
        public DateTime ComprobanteFecha { get; set; }
        public int OrdenPagoPunto { get; set; }
        public int OrdenPagoNumero { get; set; }

        public int BeneficiarioCodigo { get; set; }
        public string BeneficiarioCondicionIva { get; set; }
        public string BeneficiarioCuit { get; set; }
        public string BeneficiarioRazonSocial { get; set; }
        public string BeneficiarioDomicilio { get; set; }
        public string BeneficiarioLocalidad { get; set; }
        public string BeneficiarioProvincia { get; set; }

        public string ConceptoPago { get; set; }
        public decimal MinimoImponible { get; set; }
        public decimal TasAplicada { get; set; }
        public decimal Coeficiente { get; set; }
        public decimal PagosAcumulados { get; set; }
        public decimal PagoActual { get; set; }
        public decimal SujetoRetencion { get; set; }
        public decimal RetencionesAplicadas { get; set; }
        public decimal Retencion { get; set; }
        public bool AutoRetencion { get; set; }
        public bool Anulado { get; set; }
    }
    #endregion
}
