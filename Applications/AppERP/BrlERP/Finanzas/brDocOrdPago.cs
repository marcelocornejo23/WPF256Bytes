using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Finanzas
{
    public class brDocOrdPago
    {
        public List<EdlERP.Finanzas.enDocOrdPago> GetComprobantes(List<EdlERP.Finanzas.cmDocPaymentsVar> Payments)
        {
            List<EdlERP.Finanzas.enDocOrdPago> Comprobantes = new List<EdlERP.Finanzas.enDocOrdPago>();
            try
            {
                foreach (EdlERP.Finanzas.cmDocPaymentsVar item in Payments)
                {
                    string cajaEfectivo = "Efectivo:";
                    foreach (EdlERP.Finanzas.dgCashsBook valor in item.CashsBook)
                    {
                        if (valor.CashID != 0 & valor.Amount > 0)
                        {
                            cajaEfectivo = valor.CashName.TrimEnd() + ":";
                            break;
                        }
                    }

                    #region Header
                    EdlERP.Finanzas.enDocOrdPago Comprobante = new EdlERP.Finanzas.enDocOrdPago()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        FechaEmision = item.DocDate,
                        EntidadCodigo = 0,
                        EntidadRazonSocial = item.Description,
                        EntidadCondicionIva = "",
                        EntidadCuit = "",
                        EntidadDomicilio = "",
                        EntidadLocalidad = "",
                        EntidadProvincia = "",
                        EntidadCodigoPostal = "",
                        ObservacionesCabecera = item.NoteHeader,
                        ObservacionesPie = item.NoteFooter,
                        TotalPagado = item.Amount,
                        CajaEfectivo = cajaEfectivo,
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    #endregion

                    #region Cuentas
                    foreach (EdlERP.Finanzas.dgExpenses cuenta in item.Expenses.Where(x => x.Amount != 0))
                    {
                        Comprobante.TotalCancelado += cuenta.Amount;
                        EdlERP.Finanzas.enOrdPagoCuentas cta = new EdlERP.Finanzas.enOrdPagoCuentas()
                        {
                            DocID = item.DocID,
                            Descripcion = cuenta.AccountName,
                            Importe = cuenta.Amount
                        };
                        Comprobante.Cuentas.Add(cta);
                    }
                    #endregion

                    #region Valores
                    int items = 0;
                    foreach (EdlERP.Finanzas.dgChecTBook valor in item.ChecTBook.Where(x => x.Amount > 0))
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Finanzas.enOrdPagoValores val = new EdlERP.Finanzas.enOrdPagoValores()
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
                    foreach (EdlERP.Finanzas.dgChecPBook valor in item.ChecPBook.Where(x => x.CheckNum != ""))
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Finanzas.enOrdPagoValores val = new EdlERP.Finanzas.enOrdPagoValores()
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
                        EdlERP.Finanzas.enOrdPagoValores val = new EdlERP.Finanzas.enOrdPagoValores()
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
                        EdlERP.Finanzas.enOrdPagoValores val = new EdlERP.Finanzas.enOrdPagoValores()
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

                    #region Efectivo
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
