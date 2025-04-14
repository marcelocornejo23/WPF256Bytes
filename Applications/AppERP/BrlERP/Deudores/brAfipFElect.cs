using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Afip
{
    public class brFacElect
    {
        #region Autorizar
        public string Autorizar(EdlERP.Deudores.cmInvoice Invoice,
            List<EdlERP.cmVarParams> wsAfipParams,
            Edl256.Srv.Service Service,
            bool AfipTesting, string UserLog)
        {
            string RetVal = "";
            try
            {
                if (Service.ServiceID == 0)
                {
                    EdlERP.Afip.enFCERespuesta Respuesta = GetCae(Invoice, wsAfipParams, AfipTesting, UserLog);
                    if (!Respuesta.Autorizado || string.IsNullOrEmpty(Respuesta.CAE.Trim()))
                    {
                        RetVal = "NO SE OBTUVO EL CAE PARA ESTE COMPROBANTE│";
                    }
                    else
                    {
                        Invoice.Cai = Respuesta.CAE;
                        Invoice.CaiExp = Bdl256.fnHelper.ConvertToYYYYMMDDDateTime(Respuesta.CAEVto);
                        Invoice.DocPto = Respuesta.PtoVta;
                        Invoice.DocNum = Respuesta.CbteNro;
                        Invoice.CbteTipo = Respuesta.CbteTipo;
                        Invoice.Autorizado = true;
                    }
                }
                else
                {
                    #region Servicio
                    Edl256.Srv.ServiceLog SrvLog = new Edl256.Srv.ServiceLog();
                    SrvLog.ServiceID = Service.ServiceID;
                    SrvLog.Params = (String.IsNullOrEmpty(Invoice.DocSource) ? "" : Invoice.DocSource + Environment.NewLine) +
                        "CLIENTE: " + Bdl256.fnHelper.StrZero(Invoice.CustomerID, 5) + Environment.NewLine +
                        "CUIT: " + Invoice.Cuit + " IVA: " + Bdl256.fnHelper.StrZero(Invoice.IvaID, 2) + Environment.NewLine +
                        "FECHA: " + Invoice.DocDate.ToShortDateString() + Environment.NewLine +
                        "IMPORTE PERIB: " + Invoice.AmountPIBr.ToString("##,###,###.00;;#") + Environment.NewLine +
                        "IMPORTE TOTAL: " + Invoice.Amount.ToString("##,###,###.00;;#");
                    SrvLog.Msg = "";
                    SrvLog.Response = "";
                    SrvLog.ProcOk = true;

                    EdlERP.Afip.enFCERespuesta Respuesta = GetCae(Invoice, wsAfipParams, AfipTesting, UserLog);

                    if (Respuesta.Autorizado)
                    {
                        if (string.IsNullOrEmpty(Respuesta.CAE.Trim()))
                        {
                            SrvLog.ProcOk = false;
                            SrvLog.Response = "NO SE OBTUVO EL CAE PARA ESTE COMPROBANTE│";
                        }
                        else
                        {
                            Invoice.Cai = Respuesta.CAE;
                            Invoice.CaiExp = Bdl256.fnHelper.ConvertToYYYYMMDDDateTime(Respuesta.CAEVto);
                            Invoice.DocPto = Respuesta.PtoVta;
                            Invoice.DocNum = Respuesta.CbteNro;
                            Invoice.CbteTipo = Respuesta.CbteTipo;
                            SrvLog.Response = "CAE: " + Invoice.Cai + Environment.NewLine +
                                "CAEVTO: " + Respuesta.CAEVto + Environment.NewLine +
                                "PTOVTA: " + Bdl256.fnHelper.StrZero(Invoice.DocPto, 5) + Environment.NewLine +
                                "CBTENRO: " + Bdl256.fnHelper.StrZero(Invoice.DocNum, 8) + Environment.NewLine +
                                "CBTETIPO: " + Bdl256.fnHelper.StrZero(Invoice.CbteTipo, 3);
                        }
                    }
                    else
                    {
                        SrvLog.ProcOk = false;
                    }
                    if (!String.IsNullOrEmpty(Respuesta.Errores))
                    {
                        SrvLog.Response = "ERRORES: " + Environment.NewLine;
                        SrvLog.Response += Environment.NewLine + Respuesta.Errores;
                    }
                    if (!String.IsNullOrEmpty(Respuesta.Observaciones))
                    {
                        SrvLog.Response = SrvLog.Response + "OBSERVACIONES: " + Environment.NewLine;
                        SrvLog.Response += Environment.NewLine + Respuesta.Observaciones;
                    }
                    if (!SrvLog.ProcOk & !String.IsNullOrEmpty(SrvLog.Response))
                    {
                        RetVal = SrvLog.Response;
                    }
                    Brl256.Srv.brServices oBiz = new Brl256.Srv.brServices();
                    if (!String.IsNullOrEmpty(SrvLog.Response))
                    {
                        SrvLog.Response = SrvLog.Response.Replace("│", "");
                    }
                    oBiz.UpdServiceLog(Service, SrvLog, UserLog);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetCae
        private EdlERP.Afip.enFCERespuesta GetCae(EdlERP.Deudores.cmInvoice Invoice,
            List<EdlERP.cmVarParams> wsAfipParams,
            bool AfipTesting, string UserLog)
        {
            EdlERP.Afip.enFCERespuesta RetVal = new EdlERP.Afip.enFCERespuesta();
            bool AfipAutorizado = false;
            try
            {
                #region Parametros WebService Afip
                bool wsTesting = wsAfipParams.Where(x => x.ParamName == "Testing").First().ParamValue.ToString() == "1" ? true : false;
                string wsCuitEmisor = wsAfipParams.Where(x => x.ParamName == "Cuit").First().ParamValue.ToString();
                int wsIvaID = Convert.ToInt32(wsAfipParams.Where(x => x.ParamName == "IvaID").First().ParamValue.ToString());
                int wsPtoVta = Convert.ToInt32(wsAfipParams.Where(x => x.ParamName == "PtoVta").First().ParamValue.ToString());
                string wsCertificatePath = wsAfipParams.Where(x => x.ParamName == "CertificatePath").First().ParamValue.ToString();
                string wsCertificatePathTest = wsAfipParams.Where(x => x.ParamName == "CertificatePathTest").First().ParamValue.ToString();
                bool wsAfipFCE = wsAfipParams.Where(x => x.ParamName == "FCE").First().ParamValue.ToString() == "1" ? true : false;
                string wsFCECBU = wsAfipParams.Where(x => x.ParamName == "FCECBU").First().ParamValue.ToString();
                string wsFCECBUAlias = wsAfipParams.Where(x => x.ParamName == "FCECBUAlias").First().ParamValue.ToString();
                string wsFCESistema = wsAfipParams.Where(x => x.ParamName == "FCESistema").First().ParamValue.ToString();
                #endregion

                #region Varios
                Invoice.Cai = "";
                Invoice.CaiExp = DateTime.ParseExact("20010101", "yyyyMMdd", null);
                Invoice.DocNum = 0;

                WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                Facturas.Cab.CantReg = 1;
                Facturas.Cab.PtoVta = Invoice.DocPto;
                Facturas.Cab.ComprobanteLetra = Invoice.DocLet;
                Facturas.Cab.Comprobante = Invoice.Doc;
                Invoice.FCE = Invoice.FCE == null ? false : Invoice.FCE;
                Facturas.Cab.FCE = (bool)Invoice.FCE;
                Facturas.Cab.CbteTipo = GetCbteTipo((bool)Invoice.FCE, Invoice.DocLet, Invoice.Doc);

                WslAfipFElect.enFacturaDet Det = new WslAfipFElect.enFacturaDet();
                Det.CbteFch = Invoice.DocDate;
                DateTime FchVtoPago = Det.FchVtoPago;
                Det.FchVtoPago = Invoice.DueDate;
                Det.Concepto = Invoice.Concepto;
                if (Invoice.Concepto > 1)
                {
                    Det.FchServDesde = Invoice.PerSerIni;
                    Det.FchServHasta = Invoice.PerSerEnd;
                }
                Det.DocTipo = 80;
                Det.DocNro = Convert.ToInt64(Invoice.Cuit);
                Det.CondicionIvaReceptorId=Invoice.IvaID;
                Det.CbteDesde = 1;
                Det.CbteHasta = 1;
                Det.ImpTotal = Invoice.Amount;
                Det.ImpTotConc = Invoice.DocLet == "C" ? 0 : Invoice.AmountNGra;
                Det.ImpNeto = Invoice.DocLet == "C" ? Invoice.AmountExen + Invoice.AmountNGra : Invoice.AmountGrav;
                Det.ImpIVA = Invoice.AmountIva;
                Det.ImpTrib = Invoice.AmountOTri + Invoice.AmountPMun + Invoice.AmountPIBr + Invoice.AmountPMun + Invoice.AmountIInt;
                Det.ImpOpEx = Invoice.DocLet == "C" ? 0 : Invoice.AmountExen;
                Det.MonId = "PES";
                Det.MonCotiz = (decimal)1;
                Det.CanMisMonExt = "N";
                #endregion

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

                #region CbteAsoc
                if (Invoice.Doc != "FC" & Invoice.AsocDocNum > 0)
                {
                    WslAfipFElect.enFacturaCbteAsoc Asoc1 = new WslAfipFElect.enFacturaCbteAsoc();
                    Asoc1.Cuit = wsCuitEmisor;
                    Asoc1.PtoVta = Invoice.AsocDocPto;
                    Asoc1.Nro = Invoice.AsocDocNum;
                    Asoc1.Tipo = Invoice.AsocCbteTipo;
                    Asoc1.CbteFch = Invoice.AsocCbteFch;
                    Det.CbtesAsoc.Add(Asoc1);
                    if(Asoc1.Tipo>200 & !(bool)Invoice.FCE)
                    {
                        Invoice.FCE = true;
                        Facturas.Cab.FCE = (bool)Invoice.FCE;
                        Facturas.Cab.CbteTipo = GetCbteTipo((bool)Invoice.FCE, Invoice.DocLet, Invoice.Doc);
                    }
                    if (Invoice.CbtesAsoc.Count > 0)
                    {
                        foreach (EdlERP.Deudores.enCbteAsoc item in Invoice.CbtesAsoc.Where(x => x.DocNum != Invoice.AsocDocNum))
                        {
                            WslAfipFElect.enFacturaCbteAsoc Asoc = new WslAfipFElect.enFacturaCbteAsoc();
                            Asoc.Cuit = wsCuitEmisor;
                            Asoc.PtoVta = item.DocPto;
                            Asoc.Nro = item.DocNum;
                            Asoc.Tipo = item.CbteTipo;
                            Asoc.CbteFch = item.CbteFch;
                            Det.CbtesAsoc.Add(Asoc);
                        }
                    }
                }
                #endregion

                #region FCE
                if (wsAfipFCE)
                {
                    if (Invoice.Doc != "FC" & Facturas.Cab.CbteTipo > 200)
                    {
                        Det.FchVtoPago = FchVtoPago;
                        Facturas.Cab.FCE = true;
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
                        WslAfipFElect.enFacturaOpcionales Opc3 = new WslAfipFElect.enFacturaOpcionales();
                        Opc3.Id = "27";
                        Opc3.Valor = wsFCESistema;
                        Det.Opcionales.Add(Opc3);
                    }
                    else
                    {
                        WslAfipFElect.enFacturaOpcionales Opc1 = new WslAfipFElect.enFacturaOpcionales();
                        Opc1.Id = "22";
                        Opc1.Valor = "N";
                        Det.Opcionales.Add(Opc1);
                    }
                }
                #endregion

                Facturas.Det.Add(Det);

                #region WebService GetCae
                WslAfipFElect.enRespuestaCAE wsRetVal = null;
                if (AfipTesting)
                {
                    EdlERP.Afip.enFCETesting oCAE = GetFCETesting(Invoice.Doc, UserLog);
                    wsRetVal = new WslAfipFElect.enRespuestaCAE();
                    wsRetVal.CAE = oCAE.CAE;
                    wsRetVal.CAEVto = oCAE.CAEVto;
                    wsRetVal.CbteNro = oCAE.CbteNro;
                    wsRetVal.CbteTipo = Facturas.Cab.CbteTipo;
                    RetVal.PtoVta = oCAE.PtoVta;
                    AfipAutorizado = true;
                }
                else
                {
                    if (wsTesting)
                    {
                        WslAfipFElect.ClientTest client = new WslAfipFElect.ClientTest(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                            System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                            System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                            wsCertificatePathTest, wsTesting, wsCuitEmisor, UserLog);
                        wsRetVal = client.GetCae(Facturas);
                        RetVal.PtoVta = wsRetVal.PtoVta;
                        AfipAutorizado = wsRetVal.Autorizado;
                    }
                    else
                    {
                        WslAfipFElect.Client client = new WslAfipFElect.Client(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                            System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                            System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                            wsCertificatePath, wsTesting, wsCuitEmisor, UserLog);
                        wsRetVal = client.GetCae(Facturas);
                        RetVal.PtoVta = wsRetVal.PtoVta;
                        AfipAutorizado = wsRetVal.Autorizado;
                    }
                }

                if (AfipAutorizado)
                {
                    RetVal.CAE = wsRetVal.CAE;
                    RetVal.CAEVto = wsRetVal.CAEVto;
                    RetVal.CbteNro = wsRetVal.CbteNro;
                    RetVal.CbteTipo = wsRetVal.CbteTipo;
                    RetVal.Autorizado = true;
                    AfipAutorizado = true;
                }
                else
                {
                    RetVal.Errores = "WEBSERVICE AFIP" + Environment.NewLine + "NO SE PUDO AUTORIZAR ESTE COMPROBANTE│";
                    if (wsRetVal.Errores != null)
                    {
                        if (wsRetVal.Errores.Count > 0)
                        {
                            RetVal.Errores += "ERRORES: " + Environment.NewLine + Environment.NewLine;
                            foreach (WslAfipFElect.enRespuestaError err in wsRetVal.Errores)
                            {
                                RetVal.Errores += err.Code + " " + err.Msg + Environment.NewLine;
                            }
                        }
                    }
                    if (wsRetVal.Observaciones != null)
                    {
                        if (wsRetVal.Observaciones.Count > 0)
                        {
                            RetVal.Observaciones += "OBSERVACIONES: " + Environment.NewLine + Environment.NewLine;
                            foreach (WslAfipFElect.enRespuestaObs obs in wsRetVal.Observaciones)
                            {
                                RetVal.Observaciones += obs.Obs + Environment.NewLine;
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
                    RetVal.Errores = "AFIP - NO SE PUDO AUTORIZAR ESTE COMPROBANTE│";
                }
                RetVal.Errores += ex.Message;
            }
            finally
            {
                RetVal.Autorizado = AfipAutorizado;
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

        #region GetFCETesting
        private EdlERP.Afip.enFCETesting GetFCETesting(string Doc, string UserLog)
        {
            EdlERP.Afip.enFCETesting oEntity = new EdlERP.Afip.enFCETesting();
            DalERP.Afip.daFacElect oDal = new DalERP.Afip.daFacElect();
            try
            {
                DataTable dt = oDal.GetFCETesting(Doc, UserLog);
                if (dt.Rows.Count == 1)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.PtoVta = Bdl256.fnHelper.ConvertToInt32(dr["PtoVta"]);
                    oEntity.CbteNro = Bdl256.fnHelper.ConvertToInt32(dr["CbteNro"]);
                    oEntity.CAE = dr["CAE"].ToString().Trim();
                    oEntity.CAEVto = dr["CAEVto"].ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}
