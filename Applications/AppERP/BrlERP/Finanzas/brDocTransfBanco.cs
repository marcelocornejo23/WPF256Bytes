using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Finanzas
{
    public class brDocTransfBanco
    {
        public List<EdlERP.Finanzas.enDocDeposito> GetComprobantes(List<EdlERP.Finanzas.cmDocBankTransfer> Deposits)
        {
            List<EdlERP.Finanzas.enDocDeposito> Comprobantes = new List<EdlERP.Finanzas.enDocDeposito>();
            try
            {
                foreach (EdlERP.Finanzas.cmDocBankTransfer item in Deposits)
                {
                    string cajaEfectivo = "Efectivo:";
                    foreach (EdlERP.Finanzas.dgCashsBook valor in item.CashsBook)
                    {
                        if (valor.Amount > 0)
                        {
                            cajaEfectivo = valor.CashName.TrimEnd() + ":";
                            break;
                        }
                    }

                    #region Header
                    EdlERP.Finanzas.enDocDeposito Comprobante = new EdlERP.Finanzas.enDocDeposito()
                    {
                        DocID = item.DocID,
                        Comprobante = item.DocTyp,
                        ComprobanteLetra = item.DocLet,
                        ComprobantePuntoVenta = item.DocPto,
                        ComprobanteNumero = item.DocNum,
                        FechaEmision = item.DocDate,
                        EntidadCodigo = item.BankID,
                        EntidadRazonSocial = item.BankName,
                        EntidadCondicionIva = item.BankAccount,
                        EntidadCuit = "",
                        EntidadDomicilio = "",
                        EntidadLocalidad = "",
                        EntidadProvincia = "",
                        EntidadCodigoPostal = "",
                        ObservacionesCabecera = item.NoteHeader,
                        ObservacionesPie = item.NoteFooter,
                        TotalDepositado = item.Amount,
                        CajaEfectivo=cajaEfectivo,
                        Anulado = item.StdID == "A" ? true : false
                    };
                    BrlERP.Comprobantes.ComprobanteHelper.GetEmpresa(Comprobante);
                    #endregion

                    #region Valores
                    int items = 0;
                    foreach (EdlERP.Finanzas.dgChecTBook valor in item.ChecTBook.Where(x => x.Amount > 0))
                    {
                        items += 1;
                        Comprobante.TotalValores += valor.Amount;
                        EdlERP.Finanzas.enDepositoValores val = new EdlERP.Finanzas.enDepositoValores()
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
                        EdlERP.Finanzas.enDepositoValores val = new EdlERP.Finanzas.enDepositoValores()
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
                        EdlERP.Finanzas.enDepositoValores val = new EdlERP.Finanzas.enDepositoValores()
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
                        EdlERP.Finanzas.enDepositoValores val = new EdlERP.Finanzas.enDepositoValores()
                        {
                            DocID = item.DocID,
                            Item = items,
                            Tipo = "TRAN",
                            TBankID = valor.TBankID,
                            BankName = valor.BankName,
                            City = "",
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
                        Comprobante.TotalEfectivo += valor.Amount;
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
