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
                    string noteheader = item.NoteHeader;
                    if (item.PrvNum > 0)
                    {
                        noteheader = "RECIBO PROVISORIO Nº: " + Edl256.Helper.StrZero(item.PrvNum, 8) + " " +
                            Edl256.Helper.DateToDD_MM_YY(item.PrvDate) + "    " + item.NoteHeader;
                    }

                    #region Header
                    EdlERP.Deudores.enDocRecibo Comprobante = new EdlERP.Deudores.enDocRecibo()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        ProvisorioNumero = item.PrvNum,
                        ProvisorioFecha = item.PrvDate,
                        FechaEmision = item.DocDate,
                        EntidadCodigo = item.CustomerID,
                        EntidadRazonSocial = item.CustomerName,
                        EntidadCondicionIva = item.IvaName,
                        EntidadCuit = item.Cuit,
                        EntidadDomicilio = item.Address,
                        EntidadLocalidad = item.CityName,
                        EntidadProvincia = item.ProvinceName,
                        EntidadCodigoPostal = item.PostalCode,
                        ObservacionesCabecera = noteheader,
                        ObservacionesPie = item.NoteFooter,
                        TotalPagado = item.Amount,
                        CajaEfectivo = "Efectivo:",
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    #endregion

                    #region Facturas
                    foreach (EdlERP.Finanzas.dgInvoices factura in item.Invoices.Where(x => x.AmountPag != 0))
                    {
                        Comprobante.TotalCancelado += factura.Doc == "FC" || factura.Doc == "ND" ? factura.AmountPay : factura.AmountPay * -1;
                        EdlERP.Deudores.enReciboFacturas fac = new EdlERP.Deudores.enReciboFacturas()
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
                        EdlERP.Deudores.enReciboValores val = new EdlERP.Deudores.enReciboValores()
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
                        EdlERP.Deudores.enReciboValores val = new EdlERP.Deudores.enReciboValores()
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
                        EdlERP.Deudores.enReciboValores val = new EdlERP.Deudores.enReciboValores()
                        {
                            DocID = item.DocID,
                            Item = items,
                            Tipo = "TRAN",
                            TBankID = valor.TBankID,
                            BankName = valor.BankName,
                            City = valor.Note,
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
                        EdlERP.Deudores.enReciboValores val = new EdlERP.Deudores.enReciboValores()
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
                                EdlERP.Deudores.enReciboRetIngBrutos ret = new EdlERP.Deudores.enReciboRetIngBrutos()
                                {
                                    DocID = item.DocID,
                                    Descripcion = valor.TaxName,
                                    Importe = valor.Amount
                                };
                                Comprobante.RetIngBrutos.Add(ret);
                                break;
                            default:
                                Comprobante.TotalOtrosValores += valor.Amount;
                                EdlERP.Deudores.enReciboOtrosValores val = new EdlERP.Deudores.enReciboOtrosValores()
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
