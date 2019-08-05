using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Comprobantes
{
    #region enComprobante
    public class enComprobante : Edl256.cmBaseINot
    {
        public string EmpresaRazonSocial { get; set; }
        public string EmpresaNombreFantasia { get; set; }
        public string EmpresaDomicilio { get; set; }
        public string EmpresaLocalidad { get; set; }
        public string EmpresaProvincia { get; set; }
        public string EmpresaCodigoPostal { get; set; }
        public string EmpresaCondicionIva { get; set; }
        public string EmpresaCUIT { get; set; }
        public string EmpresaGLN { get; set; }
        public string EmpresaAgenteRetencionGcia { get; set; }
        public string EmpresaAgenteRetencionIB { get; set; }
        public string EmpresaCondicionIngresosBrutos { get; set; }
        public string EmpresaInscripcionIngresosBrutos { get; set; }
        public string EmpresaFechaInicioActividades { get; set; }
        public byte[] EmpresaLogoCabecera { get; set; }
        public byte[] EmpresaLogoDetalle { get; set; }
    }
    #endregion
}
