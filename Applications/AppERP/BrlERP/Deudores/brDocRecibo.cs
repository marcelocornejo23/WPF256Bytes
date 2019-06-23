using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Deudores
{
    public class brDocRecibo
    {
        public List<EdlERP.Deudores.enDocRecibo> GetComprobantes(List<EdlERP.Deudores.cmDocPayments> Payments)
        {
            List<EdlERP.Deudores.enDocRecibo> Comprobantes = new List<EdlERP.Deudores.enDocRecibo>();
            try
            {
                foreach (EdlERP.Deudores.cmDocPayments item in Payments)
                {
                    #region Header
                    EdlERP.Deudores.enDocRecibo Comprobante = new EdlERP.Deudores.enDocRecibo()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        ProvisorioNumero=item.PrvNum,
                        ProvisorioFecha=item.PrvDate,
                        FechaEmision = item.DocDate,
                        EntidadCodigo = item.CustomerID,
                        EntidadRazonSocial = item.CustomerName,
                        EntidadCondicionIva = item.IvaName,
                        EntidadCuit = item.Cuit,
                        EntidadDomicilio = item.Address,
                        EntidadLocalidad = item.CityName,
                        EntidadProvincia = item.ProvinceName,
                        EntidadCodigoPostal = item.PostalCode,
                        ObservacionesCabecera = item.NoteHeader,
                        ObservacionesPie = item.NoteFooter,
                        TotalPagado = item.Amount,
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    #endregion

                    #region Facturas
                    foreach (EdlERP.Finanzas.dgInvoices factura in item.Invoices)
                    {
                        Comprobante.TotalCancelado += factura.Doc == "FC" || factura.Doc == "ND" ? factura.AmountPay : factura.AmountPay * -1;
                        EdlERP.Deudores.enReciboFacturas fac = new EdlERP.Deudores.enReciboFacturas()
                        {
                            DocID = item.DocID,
                            Item = factura.Item,
                            Comprobante = factura.Doc,
                            Fecha=factura.DocDate,
                            Importe=factura.AmountPay
                        };
                        Comprobante.Facturas.Add(fac);
                    }
                    #endregion

                    #region Valores
                    int items = 0;
                    foreach (EdlERP.Finanzas.dgChecTBook valor in item.ChecTBook)
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Deudores.enReciboValores val = new EdlERP.Deudores.enReciboValores()
                        {
                            DocID = item.DocID,
                            Item = items,
                            TBankID=valor.TBankID,
                            BankName=valor.BankName,
                            City=valor.City,
                            Numero=valor.CheckNum,
                            Fecha = valor.CheckDate,
                            Importe = valor.Amount
                        };
                        Comprobante.Valores.Add(val);
                    }
                    #endregion

                    Comprobantes.Add(Comprobante);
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
