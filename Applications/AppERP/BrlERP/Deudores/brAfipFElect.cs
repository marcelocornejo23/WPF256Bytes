using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brAfipFElect
    {
        #region GetCae
        public string GetCae(EdlERP.Deudores.cmInvoice Invoice, string UserLog)
        {
            string RetVal = "";
            bool AfipAutorizado = false;
            try
            {
                #region Parametros WebService Afip
                BrlERP.brVarParams oPar = new brVarParams();
                List<EdlERP.cmVarParams> ColVarParams = oPar.GetVarParams("WsAfip", UserLog);
                bool wsTesting = ColVarParams.Where(x => x.ParamName == "Testing").First().ParamValue.ToString() == "1" ? true : false;
                string wsCuitEmisor = ColVarParams.Where(x => x.ParamName == "Cuit").First().ParamValue.ToString();
                int wsIvaID = Convert.ToInt32(ColVarParams.Where(x => x.ParamName == "IvaID").First().ParamValue.ToString());
                int wsPtoVta = Convert.ToInt32(ColVarParams.Where(x => x.ParamName == "PtoVta").First().ParamValue.ToString());
                string wsCertificatePath = ColVarParams.Where(x => x.ParamName == "CertificatePath").First().ParamValue.ToString();
                string wsCertificatePathTest = ColVarParams.Where(x => x.ParamName == "CertificatePathTest").First().ParamValue.ToString();
                bool wsAfipFCE = ColVarParams.Where(x => x.ParamName == "FCE").First().ParamValue.ToString() == "1" ? true : false;
                string wsFCECBU = ColVarParams.Where(x => x.ParamName == "FCECBU").First().ParamValue.ToString();
                string wsFCECBUAlias = ColVarParams.Where(x => x.ParamName == "FCECBUAlias").First().ParamValue.ToString();
                oPar = null;
                #endregion

                Invoice.Cai = "";
                Invoice.CaiExp = DateTime.ParseExact("20010101", "yyyyMMdd", null);
                Invoice.DocNum = 0;

                WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                Facturas.Cab.CantReg = 1;
                Facturas.Cab.PtoVta = Invoice.DocPto;
                Facturas.Cab.ComprobanteLetra = Invoice.DocLet;
                Facturas.Cab.Comprobante = Invoice.Doc;
                Invoice.FCE = Invoice.FCE == null ? false : Invoice.FCE;
                Facturas.Cab.CbteTipo = GetCbteTipo((bool)Invoice.FCE, Invoice.DocLet, Invoice.Doc);

                #region TipoComprobante
                //switch (wsIvaID)
                //{
                //    case 1: // Responsable Inscripto
                //        if (Invoice.IvaID < 3)
                //        {
                //            switch (Invoice.Doc)
                //            {
                //                case "FC":
                //                    Facturas.Cab.CbteTipo = 1;
                //                    break;
                //                case "ND":
                //                    Facturas.Cab.CbteTipo = 2;
                //                    break;
                //                case "NC":
                //                    Facturas.Cab.CbteTipo = 3;
                //                    break;
                //                case "RE":
                //                    Facturas.Cab.CbteTipo = 4;
                //                    break;
                //                case "NV":
                //                    Facturas.Cab.CbteTipo = 5;
                //                    break;
                //            }
                //        }
                //        else
                //        {
                //            switch (Invoice.Doc)
                //            {
                //                case "FC":
                //                    Facturas.Cab.CbteTipo = 6;
                //                    break;
                //                case "ND":
                //                    Facturas.Cab.CbteTipo = 7;
                //                    break;
                //                case "NC":
                //                    Facturas.Cab.CbteTipo = 8;
                //                    break;
                //                case "RE":
                //                    Facturas.Cab.CbteTipo = 9;
                //                    break;
                //                case "NV":
                //                    Facturas.Cab.CbteTipo = 10;
                //                    break;
                //            }
                //        }
                //        break;
                //    case 4: // Exento
                //        switch (Invoice.Doc)
                //        {
                //            case "FC":
                //                Facturas.Cab.CbteTipo = 11;
                //                break;
                //            case "ND":
                //                Facturas.Cab.CbteTipo = 12;
                //                break;
                //            case "NC":
                //                Facturas.Cab.CbteTipo = 13;
                //                break;
                //        }
                //        break;
                //}
                #endregion

                WslAfipFElect.enFacturaDet Det = new WslAfipFElect.enFacturaDet();
                Det.CbteFch = Invoice.DocDate;
                DateTime FchVtoPago = Det.FchVtoPago;
                Det.FchVtoPago = Invoice.ExpDate;
                Det.Concepto = Invoice.Concepto;
                if (Invoice.Concepto > 1)
                {
                    Det.FchServDesde = Invoice.PerSerIni;
                    Det.FchServHasta = Invoice.PerSerEnd;
                }
                Det.DocTipo = 80;
                Det.DocNro = Convert.ToInt64(Invoice.Cuit);
                Det.CbteDesde = 1;
                Det.CbteHasta = 1;
                Det.ImpTotal = Invoice.Amount;
                Det.ImpTotConc = Invoice.AmountNGra;
                Det.ImpNeto = Invoice.DocLet == "C" ? Invoice.AmountExen : Invoice.AmountGrav;
                Det.ImpIVA = Invoice.AmountIva;
                Det.ImpTrib = Invoice.AmountOTri + Invoice.AmountPMun + Invoice.AmountPIBr + Invoice.AmountPMun + Invoice.AmountIInt;
                Det.ImpOpEx = Invoice.DocLet == "C" ? 0 : Invoice.AmountExen;
                Det.MonId = "PES";
                Det.MonCotiz = (decimal)1;

                #region Impuestos
                if (Invoice.TaxBook != null)
                {
                    foreach (EdlERP.enTaxBook item in Invoice.TaxBook)
                    {
                        switch (item.TaxTypeID)
                        {
                            case 1: // iva
                                WslAfipFElect.enFacturaIva Iva = new WslAfipFElect.enFacturaIva();
                                Iva.BaseImp = item.AmountGrav;
                                Iva.Importe = item.AmountTax;
                                Iva.Id = item.Tasa == 21 ? 5 : 4;   // 5 21%, 4 10.50%
                                Det.Iva.Add(Iva);
                                break;
                            case 2: // percepcion de iva
                                break;
                            case 3: // percepcion ingresos brutos
                                WslAfipFElect.enFacturaTributos Trib = new WslAfipFElect.enFacturaTributos();
                                Trib.BaseImp = item.AmountGrav;
                                Trib.Importe = item.AmountTax;
                                Trib.Desc = item.TaxName;
                                Trib.Alic = item.Tasa;
                                Trib.Id = 7;
                                Det.Tributos.Add(Trib);
                                break;
                            case 4: // percepcions municipales
                                break;
                            case 5: // impuestos internos
                                break;
                            case 6: // otros tributos
                                break;
                        }
                    }
                }
                #endregion

                #region FCE
                if (wsAfipFCE)
                {
                    if (Invoice.Doc != "FC" & Facturas.Cab.CbteTipo > 200)
                    {
                        if (Invoice.AsocDocNum > 0)
                        {
                            WslAfipFElect.enFacturaCbteAsoc Asoc1 = new WslAfipFElect.enFacturaCbteAsoc();
                            Asoc1.Cuit = wsCuitEmisor;
                            Asoc1.PtoVta = Invoice.AsocDocPto;
                            Asoc1.Nro = Invoice.AsocDocNum;
                            Asoc1.Tipo = Invoice.AsocCbteTipo;
                            Asoc1.CbteFch = Invoice.AsocCbteFch;
                            Det.CbtesAsoc.Add(Asoc1);
                        }
                        Det.FchVtoPago = FchVtoPago;
                        Facturas.Cab.FCE = true;
                        Det.Opcionales.Add(new WslAfipFElect.enFacturaOpcionales()
                        {
                            Id = "22",
                            Valor = "S"
                        });
                    }
                    else
                    {
                        if (Invoice.Doc == "FC")
                        {
                            decimal Amount = Invoice.Amount - Invoice.AmountIva - Invoice.AmountPIBr - Invoice.AmountPIva - Invoice.AmountPMun - Invoice.AmountIInt;
                            Brl256.brAfipFCE oBiz = new Brl256.brAfipFCE();
                            Facturas.Cab.FCE = oBiz.GetValid(Invoice.Cuit, Invoice.DocDate, Amount, UserLog);
                            if (Facturas.Cab.FCE)
                            {
                                List<Edl256.enFCEOpcionales> Opcionales = oBiz.GetOpcionales(UserLog);
                                foreach (Edl256.enFCEOpcionales item in Opcionales)
                                {
                                    Det.Opcionales.Add(new WslAfipFElect.enFacturaOpcionales()
                                    {
                                        Id = item.id,
                                        Valor = item.valor
                                    });
                                }
                            }
                        }
                    }
                }
                #endregion

                #region Opcionales
                if (Facturas.Cab.FCE)
                {
                    if (Invoice.Doc == "FC")
                    {
                        WslAfipFElect.enFacturaOpcionales Opc1 = new WslAfipFElect.enFacturaOpcionales();
                        Opc1.Id = "2101";
                        Opc1.Valor = wsFCECBU;
                        Det.Opcionales.Add(Opc1);
                        WslAfipFElect.enFacturaOpcionales Opc2 = new WslAfipFElect.enFacturaOpcionales();
                        Opc2.Id = "2102";
                        Opc2.Valor = wsFCECBUAlias;
                        Det.Opcionales.Add(Opc2);
                    }
                    else
                    {
                        WslAfipFElect.enFacturaOpcionales Opc1 = new WslAfipFElect.enFacturaOpcionales();
                        Opc1.Id = "22";
                        Opc1.Valor = "S";
                        Det.Opcionales.Add(Opc1);
                    }
                }
                #endregion

                Facturas.Det.Add(Det);

                #region WebService GetCae
                WslAfipFElect.enRespuestaCAE wsRetVal = null;
                if (wsTesting)
                {
                    WslAfipFElect.ClientTest client = new WslAfipFElect.ClientTest(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                        wsCertificatePathTest, wsTesting, wsCuitEmisor, UserLog);
                    wsRetVal = client.GetCae(Facturas);
                }
                else
                {
                    WslAfipFElect.Client client = new WslAfipFElect.Client(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                        wsCertificatePath, wsTesting, wsCuitEmisor, UserLog);
                    wsRetVal = client.GetCae(Facturas);
                }

                if (wsRetVal.Autorizado)
                {
                    Invoice.Cai = wsRetVal.CAE;
                    Invoice.CaiExp = Bdl256.fnHelper.ConvertToYYYYMMDDDateTime(wsRetVal.CAEVto);
                    Invoice.DocNum = wsRetVal.CbteNro;
                    Invoice.CbteTipo = wsRetVal.CbteTipo;
                    AfipAutorizado = true;
                }
                else
                {
                    RetVal = "WEBSERVICE AFIP" + Environment.NewLine + "NO SE PUDO AUTORIZAR ESTE COMPROBANTE│";
                    if (wsRetVal.Errores != null)
                    {
                        if (wsRetVal.Errores.Count > 0)
                        {
                            RetVal += "ERRORES: " + Environment.NewLine + Environment.NewLine;
                            foreach (WslAfipFElect.enRespuestaError err in wsRetVal.Errores)
                            {
                                RetVal += err.Code + " " + err.Msg + Environment.NewLine;
                            }
                        }
                    }
                    if (wsRetVal.Observaciones != null)
                    {
                        if (wsRetVal.Observaciones.Count > 0)
                        {
                            RetVal += "OBSERVACIONES: " + Environment.NewLine + Environment.NewLine;
                            foreach (WslAfipFElect.enRespuestaObs obs in wsRetVal.Observaciones)
                            {
                                RetVal += obs.Obs + Environment.NewLine;
                            }
                        }
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                if (!AfipAutorizado)
                {
                    RetVal = "AFIP - NO SE PUDO AUTORIZAR ESTE COMPROBANTE│";
                }
                RetVal += ex.Message;
            }
            return RetVal;
        }
        #endregion

        #region GetCbteTipo
        public int GetCbteTipo(bool FCE, string ComprobanteLetra, string Comprobante)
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
