using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App256
{
    public class AfipCAE
    {
        #region GetCAE
        public WslAfipFElect.enRespuestaCAE GetCAE(CAE.enEmisor Emisor, CAE.enInvoice Invoice)
        {
            WslAfipFElect.enRespuestaCAE RetVal = new WslAfipFElect.enRespuestaCAE();
            try
            {
                WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                Facturas.Cab.CantReg = 1;
                Facturas.Cab.PtoVta = Emisor.DocPto;
                Brl256.brAfipFCE oBiz = new Brl256.brAfipFCE();
                if (Emisor.FCE)
                {
                    Facturas.Cab.FCE = Invoice.FCE;
                }
                #region TipoComprobante
                Facturas.Cab.CbteTipo = GetCbteTipo(Facturas.Cab.FCE, Invoice.DocLet, Invoice.Doc);
                #endregion

                WslAfipFElect.enFacturaDet Det = new WslAfipFElect.enFacturaDet();
                Det.CbteFch = Invoice.DocDate;
                DateTime FchVtoPago = Det.FchVtoPago;
                Det.FchVtoPago = Invoice.ExpDate;
                Det.FchServDesde = Det.CbteFch;
                Det.FchServHasta = Det.FchVtoPago;
                Det.Concepto = 3;   // productos y servicios
                Det.DocTipo = 80;
                Det.DocNro = Invoice.Cuit;
                Det.CbteDesde = 1;
                Det.CbteHasta = 1;
                Det.ImpTotal = Invoice.Amount;
                Det.ImpTotConc = 0;
                Det.ImpNeto = Invoice.Amount - Invoice.AmountPIBr;
                Det.ImpIVA = 0;
                Det.ImpTrib = Invoice.AmountPIBr;
                Det.ImpOpEx = 0;
                Det.MonId = "PES";
                Det.MonCotiz = (decimal)1;

                #region Revisar PERCEPCION INGRESOS BRUTOS ENTRE RIOS
                if (Invoice.AmountPIBr > 0)
                {
                    WslAfipFElect.enFacturaTributos Trib = new WslAfipFElect.enFacturaTributos();
                    Trib.Id = 7;
                    Trib.Desc = "PERCEPCION INGRESOS BRUTOS ENTRE RIOS";
                    Trib.BaseImp = Invoice.Amount - Invoice.AmountPIBr;
                    Trib.Importe = Invoice.AmountPIBr;
                    Trib.Alic = Math.Round(Trib.Importe * 100 / Trib.BaseImp, 2);
                    Det.Tributos.Add(Trib);
                }
                #endregion

                #region Opcionales
                if (Facturas.Cab.FCE)
                {
                    if (Invoice.Doc == "NC")
                    {
                        if (Invoice.AsocDocNum > 0)
                        {
                            WslAfipFElect.enFacturaCbteAsoc Asoc1 = new WslAfipFElect.enFacturaCbteAsoc();
                            Asoc1.Cuit = Emisor.Cuit;
                            Asoc1.PtoVta = Invoice.AsocDocPto;
                            Asoc1.Nro = Invoice.AsocDocNum;
                            Asoc1.Tipo = Invoice.AsocCbteTipo;
                            Asoc1.CbteFch = Invoice.AsocCbteFch;
                            Det.CbtesAsoc.Add(Asoc1);
                        }
                        Det.FchVtoPago = FchVtoPago;
                        WslAfipFElect.enFacturaOpcionales Opc1 = new WslAfipFElect.enFacturaOpcionales();
                        Opc1.Id = "22";
                        Opc1.Valor = "N";
                        Det.Opcionales.Add(Opc1);
                    }
                    else
                    {
                        WslAfipFElect.enFacturaOpcionales Opc1 = new WslAfipFElect.enFacturaOpcionales();
                        Opc1.Id = "2101";
                        Opc1.Valor = Emisor.Cbu;
                        Det.Opcionales.Add(Opc1);
                        WslAfipFElect.enFacturaOpcionales Opc2 = new WslAfipFElect.enFacturaOpcionales();
                        Opc2.Id = "2102";
                        Opc2.Valor = Emisor.CbuAlias;
                        Det.Opcionales.Add(Opc2);
                    }
                }
                #endregion


                Facturas.Det.Add(Det);

                if (Emisor.Testing)
                {
                    WslAfipFElect.ClientTest clienttest = new WslAfipFElect.ClientTest(
                       System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                       System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                       System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                      Emisor.CertificatePath, Emisor.Testing, Emisor.Cuit, "WS");
                    RetVal = clienttest.GetCae(Facturas);
                }
                else
                {
                    WslAfipFElect.Client client = new WslAfipFElect.Client(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                       Emisor.CertificatePath, Emisor.Testing, Emisor.Cuit, "WS");
                    RetVal = client.GetCae(Facturas);
                }
            }
            catch (Exception ex)
            {
                RetVal.Errores.Add(new WslAfipFElect.enRespuestaError() { Code = "99", Msg = ex.Message });
            }
            return RetVal;
        }
        #endregion

        #region GetCbteTipo
        private int GetCbteTipo(bool FCE, string ComprobanteLetra, string Comprobante)
        {
            int RetVal = 0;
            switch (ComprobanteLetra)
            {
                case "A":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = FCE ? 201 : 1;
                            break;
                        case "ND":
                            RetVal = FCE ? 202 : 2;
                            break;
                        case "NC":
                            RetVal = FCE ? 203 : 3;
                            break;
                        case "RE":
                            RetVal = 4;
                            break;
                        case "VC":
                            RetVal = 5;
                            break;
                    }
                    break;
                case "B":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = FCE ? 206 : 6;
                            break;
                        case "ND":
                            RetVal = FCE ? 207 : 7;
                            break;
                        case "NC":
                            RetVal = FCE ? 208 : 8;
                            break;
                        case "RE":
                            RetVal = 9;
                            break;
                        case "VC":
                            RetVal = 10;
                            break;
                    }
                    break;
                case "C":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = FCE ? 211 : 11;
                            break;
                        case "ND":
                            RetVal = FCE ? 212 : 12;
                            break;
                        case "NC":
                            RetVal = FCE ? 213 : 13;
                            break;
                        case "RE":
                            RetVal = 15;
                            break;
                    }
                    break;
                case "E":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = 19;
                            break;
                        case "ND":
                            RetVal = 20;
                            break;
                        case "NC":
                            RetVal = 21;
                            break;
                    }
                    break;
                case "R":
                    RetVal = 91;
                    break;
            }
            return RetVal;
        }
        #endregion
    }
}
