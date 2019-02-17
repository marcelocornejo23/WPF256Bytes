using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Comprobantes
{
    public class ComprobanteHelper
    {
        #region GetEmpresa
        public static void GetEmpresa(EdlERP.Comprobantes.enComprobante Comprobante)
        {
            Comprobante.EmpresaRazonSocial = System.Configuration.ConfigurationManager.AppSettings["EmpresaRazonSocial"];
            Comprobante.EmpresaNombreFantasia = System.Configuration.ConfigurationManager.AppSettings["EmpresaNombreFantasia"];
            Comprobante.EmpresaDomicilio = System.Configuration.ConfigurationManager.AppSettings["EmpresaDomicilio"];
            Comprobante.EmpresaLocalidad = System.Configuration.ConfigurationManager.AppSettings["EmpresaLocalidad"];
            Comprobante.EmpresaProvincia = System.Configuration.ConfigurationManager.AppSettings["EmpresaProvincia"];
            Comprobante.EmpresaCodigoPostal = System.Configuration.ConfigurationManager.AppSettings["EmpresaCodigoPostal"];
            Comprobante.EmpresaCondicionIva = System.Configuration.ConfigurationManager.AppSettings["EmpresaCondicionIva"];
            Comprobante.EmpresaCUIT = System.Configuration.ConfigurationManager.AppSettings["EmpresaCUIT"];
            Comprobante.EmpresaGLN = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
            Comprobante.EmpresaInscripcionIngresosBrutos = System.Configuration.ConfigurationManager.AppSettings["EmpresaInscripcionIngresosBrutos"];
            Comprobante.EmpresaCondicionIngresosBrutos = System.Configuration.ConfigurationManager.AppSettings["EmpresaCondicionIngresosBrutos"];
            Comprobante.EmpresaFechaInicioActividades = System.Configuration.ConfigurationManager.AppSettings["EmpresaFechaInicioActividades"];
            Comprobante.EmpresaLogoCabecera = Edl256.ImgString.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["EmpresaLogoCabecera"]);
            Comprobante.EmpresaLogoDetalle = Edl256.ImgString.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["EmpresaLogoDetalle"]);
        }
        #endregion
    }
}
