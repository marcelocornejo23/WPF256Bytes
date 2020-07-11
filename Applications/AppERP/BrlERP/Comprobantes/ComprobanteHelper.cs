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
            Comprobante.EmpresaAgenteRetencionGcia = System.Configuration.ConfigurationManager.AppSettings["EmpresaAgenteRetencionGcia"];
            Comprobante.EmpresaAgenteRetencionIB = System.Configuration.ConfigurationManager.AppSettings["EmpresaAgenteRetencionIB"];
            Comprobante.EmpresaInscripcionIngresosBrutos = System.Configuration.ConfigurationManager.AppSettings["EmpresaInscripcionIngresosBrutos"];
            Comprobante.EmpresaCondicionIngresosBrutos = System.Configuration.ConfigurationManager.AppSettings["EmpresaCondicionIngresosBrutos"];
            Comprobante.EmpresaFechaInicioActividades = System.Configuration.ConfigurationManager.AppSettings["EmpresaFechaInicioActividades"];
            Comprobante.EmpresaLogoCabecera = Brl256.ImgString.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["EmpresaLogoCabecera"]);
            Comprobante.EmpresaLogoDetalle = Brl256.ImgString.StringToByteArray(System.Configuration.ConfigurationManager.AppSettings["EmpresaLogoDetalle"]);
        }
        #endregion

        #region GetDocLet
        public static string GetDocLet(int TaxGroupID, int IvaID)
        {
            string RetVal = "";
            int EmpresaIvaID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["EmpresaIvaID"]);
            if (TaxGroupID == 1)
            {
                switch (EmpresaIvaID)
                {
                    case 1:
                        if (IvaID == 1 || IvaID == 2)
                            RetVal = "A";
                        else
                            RetVal = "C";
                        break;
                    default:
                        RetVal = "C";
                        break;
                }
            }
            else
            {
                switch (IvaID)
                {
                    case 1:
                        if (EmpresaIvaID == 1)
                            RetVal = "A";
                        else
                            RetVal = "B";
                        break;
                    default:
                        RetVal = "C";
                        break;
                }
            }
            return RetVal;
        }
        #endregion
    }
}
