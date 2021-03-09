using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Contabilidad
{
    public class brDocRetencion
    {
        public List<EdlERP.Contabilidad.enDocRetencion> GetComprobantes(List<EdlERP.Acreedores.cmDocPayments> Payments)
        {
            List<EdlERP.Contabilidad.enDocRetencion> Comprobantes = new List<EdlERP.Contabilidad.enDocRetencion>();
            try
            {
                foreach (EdlERP.Acreedores.cmDocPayments item in Payments)
                {
                    foreach (EdlERP.cmRetPasGanancias retencion in item.RetGanancias)
                    {
                        EdlERP.Contabilidad.enDocRetencion Comprobante = new EdlERP.Contabilidad.enDocRetencion()
                        {
                            DocID = retencion.DocID,
                            Comprobante = "RG",
                            ComprobanteDescripcion = retencion.Comprobante,
                            ComprobantePunto = retencion.DocPto,
                            ComprobanteNumero = retencion.DocNum,
                            ComprobanteFecha = retencion.DocDate,
                            OrdenPagoPunto=retencion.PayPto,
                            OrdenPagoNumero=retencion.PayNum,
                            BeneficiarioCodigo = retencion.SupplierID,
                            BeneficiarioRazonSocial = retencion.SupplierName,
                            BeneficiarioCondicionIva = retencion.IvaName,
                            BeneficiarioCuit = retencion.Cuit,
                            BeneficiarioDomicilio = retencion.AddressStreet,
                            BeneficiarioLocalidad = retencion.CityName,
                            BeneficiarioProvincia = retencion.ProvCode,
                            ConceptoPago=retencion.GciaTypeName,
                            MinimoImponible=retencion.MinimoNoImponible,
                            TasAplicada=retencion.Tasa,
                            Coeficiente=0,
                            PagosAcumulados=retencion.AmountPayM,
                            PagoActual=retencion.AmountPay,
                            SujetoRetencion=Math.Round(retencion.AmountRet*100/retencion.Tasa,2),
                            RetencionesAplicadas=retencion.AmountRetM,
                            Retencion=retencion.AmountRet,
                            AutoRetencion=retencion.AutoRetencion
                        };
                        BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                        Comprobantes.Add(Comprobante);
                    }
                    foreach (EdlERP.cmRetPasIngBrutos retencion in item.RetIngBrutos)
                    {
                        EdlERP.Contabilidad.enDocRetencion Comprobante = new EdlERP.Contabilidad.enDocRetencion()
                        {
                            DocID = retencion.DocID,
                            Comprobante = "RI",
                            ComprobanteDescripcion = retencion.Comprobante,
                            ComprobantePunto = retencion.DocPto,
                            ComprobanteNumero = retencion.DocNum,
                            ComprobanteFecha = retencion.DocDate,
                            OrdenPagoPunto = retencion.PayPto,
                            OrdenPagoNumero = retencion.PayNum,
                            BeneficiarioCodigo = retencion.SupplierID,
                            BeneficiarioRazonSocial = retencion.SupplierName,
                            BeneficiarioCondicionIva = retencion.IvaName,
                            BeneficiarioCuit = retencion.Cuit,
                            BeneficiarioDomicilio = retencion.AddressStreet,
                            BeneficiarioLocalidad = retencion.CityName,
                            BeneficiarioProvincia = retencion.ProvCode,
                            ConceptoPago = retencion.IngBTypeName,
                            MinimoImponible = retencion.Minimo,
                            TasAplicada = retencion.Tasa,
                            Coeficiente = 0,
                            PagosAcumulados = 0,
                            PagoActual = retencion.AmountPay,
                            SujetoRetencion = retencion.AmountPay,
                            RetencionesAplicadas = 0,
                            Retencion = retencion.AmountRet
                        };
                        BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                        Comprobantes.Add(Comprobante);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Comprobantes;
        }
    }
}
