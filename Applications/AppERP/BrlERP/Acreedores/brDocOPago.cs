using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Acreedores
{
    public class brDocOPago
    {
        public List<EdlERP.Acreedores.enDocOPago> GetComprobantes(List<EdlERP.Acreedores.cmDocPayments> Payments)
        {
            List<EdlERP.Acreedores.enDocOPago> Comprobantes = new List<EdlERP.Acreedores.enDocOPago>();
            try
            {
                foreach (EdlERP.Acreedores.cmDocPayments item in Payments)
                {
                    #region Header
                    EdlERP.Acreedores.enDocOPago Comprobante = new EdlERP.Acreedores.enDocOPago()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        FechaEmision = item.DocDate,
                        EntidadCodigo = item.SupplierID,
                        EntidadRazonSocial = string.IsNullOrEmpty(item.SuppPayName) ? item.SupplierName : item.SuppPayName,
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
                    foreach (EdlERP.Finanzas.dgInvoices factura in item.Invoices.Where(x => x.AmountPag != 0))
                    {
                        Comprobante.TotalCancelado += factura.Doc == "FC" || factura.Doc == "ND" ? factura.AmountPay : factura.AmountPay * -1;
                        EdlERP.Acreedores.enOPagoFacturas fac = new EdlERP.Acreedores.enOPagoFacturas()
                        {
                            DocID = item.DocID,
                            Item = factura.Item,
                            Comprobante = factura.Doc,
                            Fecha = factura.DocDate,
                            Importe = factura.AmountPag
                        };
                        Comprobante.Facturas.Add(fac);
                    }
                    #endregion

                    #region Valores
                    int items = 0;
                    foreach (EdlERP.Finanzas.dgChecTBook valor in item.ChecTBook.Where(x => x.Amount > 0))
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Acreedores.enOPagoValores val = new EdlERP.Acreedores.enOPagoValores()
                        {
                            DocID = item.DocID,
                            Item = items,
                            Tipo = "CHEQ",
                            TBankID = valor.TBankID,
                            BankName = valor.BankName,
                            City = valor.City,
                            Numero = valor.CheckNum,
                            Fecha = valor.CheckDate,
                            Importe = valor.Amount
                        };
                        Comprobante.Valores.Add(val);
                    }
                    foreach (EdlERP.Finanzas.dgChecPBook valor in item.ChecPBook.Where(x => x.Amount > 0))
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Acreedores.enOPagoValores val = new EdlERP.Acreedores.enOPagoValores()
                        {
                            DocID = item.DocID,
                            Item = items,
                            Tipo = "CHEQ",
                            TBankID = valor.TBankID,
                            BankName = valor.BankName,
                            City = valor.City,
                            Numero = valor.CheckNum,
                            Fecha = valor.CheckDate,
                            Importe = valor.Amount
                        };
                        Comprobante.Valores.Add(val);
                    }
                    foreach (EdlERP.Finanzas.dgTranTBook valor in item.TranTBook.Where(x => x.Amount > 0))
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Acreedores.enOPagoValores val = new EdlERP.Acreedores.enOPagoValores()
                        {
                            DocID = item.DocID,
                            Item = items,
                            Tipo = "TRAN",
                            TBankID = valor.TBankID,
                            BankName = valor.BankName,
                            City = "",
                            Numero = "",
                            Fecha = valor.BankDate,
                            Importe = valor.Amount
                        };
                        Comprobante.Valores.Add(val);
                    }
                    foreach (EdlERP.Finanzas.dgTranPBook valor in item.TranPBook.Where(x => x.Amount > 0))
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Acreedores.enOPagoValores val = new EdlERP.Acreedores.enOPagoValores()
                        {
                            DocID = item.DocID,
                            Item = items,
                            Tipo = "TRAN",
                            TBankID = valor.TBankID,
                            BankName = valor.BankName,
                            City = valor.TTypeName,
                            Numero = "",
                            Fecha = valor.DocDate,
                            Importe = valor.Amount
                        };
                        Comprobante.Valores.Add(val);
                    }
                    #endregion

                    #region Efectivo, Ajuste
                    foreach (EdlERP.Finanzas.dgCashsBook valor in item.CashsBook)
                    {
                        if (valor.CashID == 0)
                        {
                            Comprobante.TotalAjuste = valor.Amount;
                        }
                        else
                        {
                            Comprobante.TotalEfectivo += valor.Amount;
                        }
                    }
                    #endregion

                    #region OtrosValores, RetGanancias, RetIngBrutos
                    foreach (EdlERP.Finanzas.dgTaxesBook valor in item.TaxesBook.Where(x => x.Amount > 0))
                    {
                        switch (valor.TaxTypeID)
                        {
                            case 9:
                                Comprobante.TotalRetGanancias = valor.Amount;
                                break;
                            case 10:
                                Comprobante.TotalRetIngBrutos += valor.Amount;
                                EdlERP.Acreedores.enOPagoRetIngBrutos ret = new EdlERP.Acreedores.enOPagoRetIngBrutos()
                                {
                                    DocID = item.DocID,
                                    Descripcion = valor.TaxName,
                                    Importe = valor.Amount
                                };
                                Comprobante.RetIngBrutos.Add(ret);
                                break;
                            default:
                                Comprobante.TotalOtrosValores += valor.Amount;
                                EdlERP.Acreedores.enOPagoOtrosValores val = new EdlERP.Acreedores.enOPagoOtrosValores()
                                {
                                    DocID = item.DocID,
                                    Descripcion = valor.TaxName,
                                    Importe = valor.Amount
                                };
                                Comprobante.OtrosValores.Add(val);
                                break;
                        }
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
