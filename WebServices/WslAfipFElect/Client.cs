using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace WslAfipFElect
{
    public class Client
    {
        #region Constructor
        private WebReference.Service ws;
        private string wsBizService = "";
        private string wsLogService = "";
        private string wsLogServiceUrl = "";
        private string wsCertificatePath = "";
        private bool wsTesting = true;
        private string Cuit = "";
        private string appUserLog = "";
        private string proxy;
        private string proxyuser;
        private string proxypass;
        public Client(string wsBizService, string wsLogService, string wsLogServiceUrl, string wsCertificatePath,
            bool wsTesting, string Cuit, string AppUserLog,
            string Proxy = null, string ProxyUser = null, string ProxyPass = null)
        {
            try
            {
                this.wsBizService = wsBizService;
                this.wsLogService = wsLogService;
                this.wsLogServiceUrl = wsLogServiceUrl;
                this.wsCertificatePath = wsCertificatePath;
                this.wsTesting = wsTesting;
                this.Cuit = Cuit;
                this.appUserLog = AppUserLog;
                this.proxy = Proxy;
                this.proxyuser = ProxyUser;
                this.proxypass = ProxyPass;
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ws = new WebReference.Service();
                WebReference.DummyResponse dummy = new WebReference.DummyResponse();
                dummy = ws.FEDummy();
                if (String.IsNullOrEmpty(dummy.AppServer))
                {
                    throw new Exception("NO SE PUDO ESTABLECER LA CONEXION CON EL SERVIDOR DE AFIP");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetClient
        private WebReference.FEAuthRequest SetClient(bool ReConnect)
        {
            WebReference.FEAuthRequest Auth = new WebReference.FEAuthRequest();
            try
            {
                WslAfipLogin.enTicket enTA = new WslAfipLogin.enTicket();
                SecureString strPasswordSecureString = new SecureString();
                WslAfipLogin.daTickets oBD = new WslAfipLogin.daTickets();
                enTA = oBD.GetTickets(this.wsBizService, this.wsTesting, this.appUserLog);
                if (ReConnect || DateTime.Now > enTA.ExpDate)
                {
                    WslAfipLogin.Client oBiz = new WslAfipLogin.Client(this.wsBizService, this.wsLogServiceUrl, this.wsCertificatePath, this.appUserLog);
                    //WslAfipLogin.Service oBiz = new WslAfipLogin.Service(this.wsBizService, this.wsLogServiceUrl, this.wsCertificatePath, this.appUserLog);
                    enTA = oBiz.GetTicket(strPasswordSecureString, this.proxy, this.proxyuser, this.proxypass);
                }
                Auth.Cuit = WslAfipLogin.BaseHelper.ConvertToLong(this.Cuit);
                Auth.Token = enTA.Token;
                Auth.Sign = enTA.Sign;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Auth;
        }
        #endregion

        #region GetCae
        public enRespuestaCAE GetCae(enFacturas Facturas)
        {
            enRespuestaCAE RetVal = new enRespuestaCAE();
            RetVal.Autorizado = false;
            try
            {
                WebReference.FECAERequest FECAERequest = new WebReference.FECAERequest();
                WebReference.FECAECabRequest FECabRequest = new WebReference.FECAECabRequest();
                FECabRequest.CantReg = Facturas.Cab.CantReg;
                if (Facturas.Cab.CbteTipo == 0)
                {
                    FECabRequest.CbteTipo = GetCbteTipo(Facturas.Cab.FCE, Facturas.Cab.ComprobanteLetra, Facturas.Cab.Comprobante);
                }
                else
                {
                    FECabRequest.CbteTipo = Facturas.Cab.CbteTipo;
                }
                FECabRequest.PtoVta = Facturas.Cab.PtoVta;
                FECAERequest.FeCabReq = FECabRequest;
                FECAERequest.FeDetReq = new WebReference.FECAEDetRequest[Facturas.Det.Count];
                for (int i = 0; i < Facturas.Det.Count; i++)
                {
                    WebReference.FECAEDetRequest item = new WebReference.FECAEDetRequest();
                    item.CondicionIVAReceptorId = Facturas.Det[i].CondicionIvaReceptorId;
                    item.CondicionIVAReceptorIdSpecified = true;
                    item.Concepto = Facturas.Det[i].Concepto;
                    item.DocTipo = Facturas.Det[i].DocTipo;
                    item.DocNro = Facturas.Det[i].DocNro;
                    item.CbteDesde = Facturas.Det[i].CbteDesde;
                    item.CbteHasta = Facturas.Det[i].CbteHasta;
                    item.CbteFch = WslAfipLogin.BaseHelper.DateToYYYYMMDD(Facturas.Det[i].CbteFch);
                    item.ImpTotal = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].ImpTotal, 15, 2);
                    item.ImpTotConc = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].ImpTotConc, 15, 2);
                    item.ImpNeto = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].ImpNeto, 15, 2);
                    item.ImpOpEx = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].ImpOpEx, 15, 2);
                    item.ImpIVA = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].ImpIVA, 15, 2);
                    item.ImpTrib = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].ImpTrib, 15, 2);
                    if (item.Concepto > 1)
                    {
                        item.FchServDesde = WslAfipLogin.BaseHelper.DateToYYYYMMDD(Facturas.Det[i].FchServDesde);
                        item.FchServHasta = WslAfipLogin.BaseHelper.DateToYYYYMMDD(Facturas.Det[i].FchServHasta);
                    }
                    if (item.Concepto > 1 || Facturas.Cab.FCE)
                    {
                        //ASI DEBE SER EN FacEClip
                        if ((Facturas.Cab.FCE && Facturas.Cab.Comprobante != "FC"))
                            item.FchVtoPago = null;
                        else
                        {
                            item.FchVtoPago = WslAfipLogin.BaseHelper.DateToYYYYMMDD(Facturas.Det[i].FchVtoPago);
                        }
                    }
                    item.MonId = Facturas.Det[i].MonId;
                    item.MonCotiz = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].MonCotiz, 10, 6);
                    item.CanMisMonExt = Facturas.Det[i].CanMisMonExt;
                    item.MonCotizSpecified = true;
                    if (Facturas.Det[i].CbtesAsoc.Count > 0)
                    {
                        item.CbtesAsoc = new WebReference.CbteAsoc[Facturas.Det[i].CbtesAsoc.Count];
                        for (int j = 0; j < Facturas.Det[i].CbtesAsoc.Count; j++)
                        {
                            item.CbtesAsoc[j] = new WebReference.CbteAsoc()
                            {
                                Tipo = Facturas.Det[i].CbtesAsoc[j].Tipo,
                                PtoVta = Facturas.Det[i].CbtesAsoc[j].PtoVta,
                                Nro = Facturas.Det[i].CbtesAsoc[j].Nro,
                                Cuit = Facturas.Det[i].CbtesAsoc[j].Cuit,
                                CbteFch = WslAfipLogin.BaseHelper.DateToYYYYMMDD(Facturas.Det[i].CbtesAsoc[j].CbteFch),
                            };
                        }
                    }
                    if (Facturas.Det[i].Tributos.Count > 0)
                    {
                        item.Tributos = new WebReference.Tributo[Facturas.Det[i].Tributos.Count];
                        for (int j = 0; j < Facturas.Det[i].Tributos.Count; j++)
                        {
                            item.Tributos[j] = new WebReference.Tributo()
                            {
                                Id = (short)Facturas.Det[i].Tributos[j].Id,
                                Desc = Facturas.Det[i].Tributos[j].Desc,
                                BaseImp = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Tributos[j].BaseImp, 15, 2),
                                Alic = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Tributos[j].Alic, 5, 2),
                                Importe = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Tributos[j].Importe, 15, 2)
                            };
                        }
                    }
                    if (Facturas.Det[i].Iva.Count > 0)
                    {
                        item.Iva = new WebReference.AlicIva[Facturas.Det[i].Iva.Count];
                        for (int j = 0; j < Facturas.Det[i].Iva.Count; j++)
                        {
                            item.Iva[j] = new WebReference.AlicIva()
                            {
                                Id = (short)Facturas.Det[i].Iva[j].Id,
                                BaseImp = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Iva[j].BaseImp, 15, 2),
                                Importe = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Iva[j].Importe, 15, 2)
                            };
                        }
                    }
                    if (Facturas.Det[i].Opcionales.Count > 0)
                    {
                        item.Opcionales = new WebReference.Opcional[Facturas.Det[i].Opcionales.Count];
                        for (int j = 0; j < Facturas.Det[i].Opcionales.Count; j++)
                        {
                            item.Opcionales[j] = new WebReference.Opcional()
                            {
                                Id = Facturas.Det[i].Opcionales[j].Id,
                                Valor = Facturas.Det[i].Opcionales[j].Valor
                            };
                        }
                    }
                    if (Facturas.Det[i].Compradores.Count > 0)
                    {
                        item.Compradores = new WebReference.Comprador[Facturas.Det[i].Compradores.Count];
                        for (int j = 0; j < Facturas.Det[i].Compradores.Count; j++)
                        {
                            item.Compradores[j] = new WebReference.Comprador()
                            {
                                DocNro = Facturas.Det[i].Compradores[j].DocNro,
                                DocTipo = Facturas.Det[i].Compradores[j].DocTipo,
                                Porcentaje = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Compradores[j].Porcentaje, 4, 2)
                            };
                        }
                    }
                    FECAERequest.FeDetReq[i] = item;
                }
                GetWsCae(FECAERequest, RetVal);
            }
            catch (Exception ex)
            {
                RetVal.WSError = true;
                RetVal.Errores.Add(new enRespuestaError() { Code = "99", Msg = ex.Message });
            }
            return RetVal;
        }

        #region GetWsCae
        private void GetWsCae(WebReference.FECAERequest FECAERequest, enRespuestaCAE RetVal)
        {
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                WebReference.FECAEResponse objRetVal = new WebReference.FECAEResponse();
                WebReference.FERecuperaLastCbteResponse LastCbte = ws.FECompUltimoAutorizado(Auth, FECAERequest.FeCabReq.PtoVta, FECAERequest.FeCabReq.CbteTipo);
                FECAERequest.FeDetReq[0].CbteDesde = LastCbte.CbteNro + 1;
                FECAERequest.FeDetReq[0].CbteHasta = LastCbte.CbteNro + 1;
                try
                {
                    var serxml = new System.Xml.Serialization.XmlSerializer(FECAERequest.GetType());
                    var ms = new MemoryStream();
                    serxml.Serialize(ms, FECAERequest);
                    string xml = Encoding.UTF8.GetString(ms.ToArray());
                    objRetVal = ws.FECAESolicitar(Auth, FECAERequest);
                    string XmlResponse = SerializeObjectToXML(objRetVal);
                    if (objRetVal.Errors != null)
                    {
                        throw new Exception(objRetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    objRetVal = ws.FECAESolicitar(Auth, FECAERequest);
                }
                RetVal.PtoVta = Convert.ToInt32(FECAERequest.FeCabReq.PtoVta.ToString());
                RetVal.CbteTipo = Convert.ToInt32(FECAERequest.FeCabReq.CbteTipo.ToString());
                RetVal.CbteNro = Convert.ToInt32(FECAERequest.FeDetReq[0].CbteDesde.ToString());
                if (objRetVal.Errors != null)
                {
                    for (int i = 0; i < objRetVal.Errors.Length; i++)
                    {
                        RetVal.Errores.Add(new enRespuestaError()
                        {
                            Code = objRetVal.Errors[i].Code.ToString(),
                            Msg = objRetVal.Errors[i].Msg.ToString()
                        });
                    }
                }
                else
                {
                    for (int i = 0; i < objRetVal.FeDetResp.Length; i++)
                    {
                        RetVal.CAE = objRetVal.FeDetResp[i].CAE.ToString();
                        RetVal.CAEVto = objRetVal.FeDetResp[i].CAEFchVto.ToString();
                        RetVal.Autorizado = string.IsNullOrEmpty(RetVal.CAE) ? false : true;
                        if (objRetVal.FeDetResp[i].Observaciones != null)
                        {
                            for (int j = 0; j < objRetVal.FeDetResp[i].Observaciones.Length; j++)
                            {
                                RetVal.Observaciones.Add(new enRespuestaObs()
                                {
                                    Obs = objRetVal.FeDetResp[i].Observaciones[j].Msg.ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                RetVal.WSError = true;
                RetVal.Errores.Add(new enRespuestaError() { Code = "99", Msg = ex.Message });
            }
        }
        #endregion

        #region GetWsConsultarCae
        //WebReference.FECompConsultaReq FeCompConsReq = new WebReference.FECompConsultaReq();
        //FeCompConsReq.CbteNro = 1;
        //        FeCompConsReq.CbteTipo = 8;
        //        FeCompConsReq.PtoVta = 3;
        //        GetWsConsultarCae(FeCompConsReq);
        private string GetWsConsultarCae(WebReference.FECompConsultaReq FeCompConsReq)
        {
            string RetVal = "";
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                WebReference.FECompConsultaResponse objRetVal = ws.FECompConsultar(Auth, FeCompConsReq);
                string CAE = objRetVal.ResultGet.CodAutorizacion;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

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

        #region UpdParameters
        public string UpdParameters()
        {
            string RetVal = "SE ACTUALIZARON LOS SIGUIENTES DATOS" +
                Environment.NewLine + Environment.NewLine;
            try
            {
                List<WslInt.enCbteTipo> ColCbteTipos = UpdTiposdeCbtes();
                RetVal = RetVal + "Coleccion de Comprobantes" + Environment.NewLine;
                List<WslInt.enConceptoTipo> ColConceptoTipos = UpdTiposdeConceptos();
                RetVal = RetVal + "Coleccion de Conceptos" + Environment.NewLine;
                List<WslInt.enDocTipo> ColDocTipos = UpdTiposdeDocumentos();
                RetVal = RetVal + "Coleccion de Documentos" + Environment.NewLine;
                List<WslInt.enIvaTipo> ColIvaTipos = UpdTiposdeIva();
                RetVal = RetVal + "Coleccion de Tipos de Iva" + Environment.NewLine;
                List<WslInt.enMoneda> ColMonedas = UpdTiposdeMonedas();
                RetVal = RetVal + "Coleccion de Monedas" + Environment.NewLine;
                List<WslInt.enOpcionalTipo> ColOpcionales = UpdTiposdeOpcionales();
                RetVal = RetVal + "Coleccion de Opcionales" + Environment.NewLine;
                List<WslInt.enPaisTipo> ColPaises = UpdPaises();
                RetVal = RetVal + "Coleccion de Paises" + Environment.NewLine;
                List<WslInt.enPtoVenta> ColPtosVenta = UpdPtosVenta();
                RetVal = RetVal + "Coleccion de Paises" + Environment.NewLine;
                List<WslInt.enTributoTipo> ColTributos = UpdTributos();
                RetVal = RetVal + "Coleccion de Tributos" + Environment.NewLine + Environment.NewLine;

                string FchCotiz = DateTime.Now.ToShortDateString();
                decimal Cotizacion = GetCotizacion("DOL", FchCotiz);
                RetVal = RetVal + "Cotizacion Dolar Estadounidense: " + Cotizacion.ToString() + Environment.NewLine;
                Cotizacion = GetCotizacion("007", FchCotiz);
                RetVal = RetVal + "Cotizacion Florines Holandeses: " + Cotizacion.ToString() + Environment.NewLine;
                Cotizacion = GetCotizacion("021", FchCotiz);
                RetVal = RetVal + "Cotizacion Libras Esterlinas: " + Cotizacion.ToString() + Environment.NewLine;
                Cotizacion = GetCotizacion("016", FchCotiz);
                RetVal = RetVal + "Cotizacion Coronas Suecas: " + Cotizacion.ToString() + Environment.NewLine;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetCotizacion
        private decimal GetCotizacion(string MonId, string FchCotiz)
        {
            decimal RetVal = 0;
            try
            {
                WebReference.FECotizacionResponse RetObj = GetWsCotizacion(MonId, FchCotiz);
                if (RetObj.ResultGet != null)
                {
                    RetVal = WslAfipLogin.BaseHelper.ConvertToDecimal(RetObj.ResultGet.MonCotiz);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #region GetWsCotizacion
        private WebReference.FECotizacionResponse GetWsCotizacion(string MonId, string FchCotiz)
        {
            WebReference.FECotizacionResponse RetVal = new WebReference.FECotizacionResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetCotizacion(Auth, MonId, FchCotiz);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetCotizacion(Auth, MonId, FchCotiz);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdTiposdeCbtes
        private List<WslInt.enCbteTipo> UpdTiposdeCbtes()
        {
            List<WslInt.enCbteTipo> RetVal = new List<WslInt.enCbteTipo>();
            try
            {
                WebReference.CbteTipoResponse RetObj = GetWsTiposdeCbtes();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.CbteTipo item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enCbteTipo()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                            FchDesde = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchDesde),
                            FchHasta = WslAfipLogin.BaseHelper.ConvertYYYYMMDDendToDateTime(item.FchHasta)
                        });
                    }
                    WslInt.daCbteTipos oDal = new WslInt.daCbteTipos();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsTiposdeCbtes
        private WebReference.CbteTipoResponse GetWsTiposdeCbtes()
        {
            WebReference.CbteTipoResponse RetVal = new WebReference.CbteTipoResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposCbte(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposCbte(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdTiposdeConceptos
        private List<WslInt.enConceptoTipo> UpdTiposdeConceptos()
        {
            List<WslInt.enConceptoTipo> RetVal = new List<WslInt.enConceptoTipo>();
            try
            {
                WebReference.ConceptoTipoResponse RetObj = GetWsTiposdeConceptos();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.ConceptoTipo item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enConceptoTipo()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                            FchDesde = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchDesde),
                            FchHasta = WslAfipLogin.BaseHelper.ConvertYYYYMMDDendToDateTime(item.FchHasta)
                        });
                    }
                    WslInt.daConceptoTipos oDal = new WslInt.daConceptoTipos();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsTiposdeConceptos
        private WebReference.ConceptoTipoResponse GetWsTiposdeConceptos()
        {
            WebReference.ConceptoTipoResponse RetVal = new WebReference.ConceptoTipoResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposConcepto(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposConcepto(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdTiposdeDocumentos
        private List<WslInt.enDocTipo> UpdTiposdeDocumentos()
        {
            List<WslInt.enDocTipo> RetVal = new List<WslInt.enDocTipo>();
            try
            {
                WebReference.DocTipoResponse RetObj = GetWsTiposdeDocumentos();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.DocTipo item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enDocTipo()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                            FchDesde = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchDesde),
                            FchHasta = WslAfipLogin.BaseHelper.ConvertYYYYMMDDendToDateTime(item.FchHasta)
                        });
                    }
                    WslInt.daDocTipos oDal = new WslInt.daDocTipos();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsTiposdeDocumentos
        private WebReference.DocTipoResponse GetWsTiposdeDocumentos()
        {
            WebReference.DocTipoResponse RetVal = new WebReference.DocTipoResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposDoc(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposDoc(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdTiposdeIva
        private List<WslInt.enIvaTipo> UpdTiposdeIva()
        {
            List<WslInt.enIvaTipo> RetVal = new List<WslInt.enIvaTipo>();
            try
            {
                WebReference.IvaTipoResponse RetObj = GetWsTiposdeIva();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.IvaTipo item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enIvaTipo()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                            FchDesde = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchDesde),
                            FchHasta = WslAfipLogin.BaseHelper.ConvertYYYYMMDDendToDateTime(item.FchHasta)
                        });
                    }
                    WslInt.daIvaTipos oDal = new WslInt.daIvaTipos();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsTiposdeIva
        private WebReference.IvaTipoResponse GetWsTiposdeIva()
        {
            WebReference.IvaTipoResponse RetVal = new WebReference.IvaTipoResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposIva(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposIva(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdTiposdeMonedas
        private List<WslInt.enMoneda> UpdTiposdeMonedas()
        {
            List<WslInt.enMoneda> RetVal = new List<WslInt.enMoneda>();
            try
            {
                WebReference.MonedaResponse RetObj = GetWsTiposdeMonedas();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.Moneda item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enMoneda()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                            FchDesde = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchDesde),
                            FchHasta = WslAfipLogin.BaseHelper.ConvertYYYYMMDDendToDateTime(item.FchHasta)
                        });
                    }
                    WslInt.daMonedas oDal = new WslInt.daMonedas();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsTiposdeMonedas
        private WebReference.MonedaResponse GetWsTiposdeMonedas()
        {
            WebReference.MonedaResponse RetVal = new WebReference.MonedaResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposMonedas(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposMonedas(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdTiposdeOpcionales
        private List<WslInt.enOpcionalTipo> UpdTiposdeOpcionales()
        {
            List<WslInt.enOpcionalTipo> RetVal = new List<WslInt.enOpcionalTipo>();
            try
            {
                WebReference.OpcionalTipoResponse RetObj = GetWsTiposdeOpcionales();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.OpcionalTipo item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enOpcionalTipo()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                            FchDesde = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchDesde),
                            FchHasta = WslAfipLogin.BaseHelper.ConvertYYYYMMDDendToDateTime(item.FchHasta)
                        });
                    }
                    WslInt.daOpcionalTipos oDal = new WslInt.daOpcionalTipos();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsTiposdeOpcionales
        private WebReference.OpcionalTipoResponse GetWsTiposdeOpcionales()
        {
            WebReference.OpcionalTipoResponse RetVal = new WebReference.OpcionalTipoResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposOpcional(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposOpcional(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdPaises
        private List<WslInt.enPaisTipo> UpdPaises()
        {
            List<WslInt.enPaisTipo> RetVal = new List<WslInt.enPaisTipo>();
            try
            {
                WebReference.FEPaisResponse RetObj = GetWsPaises();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.PaisTipo item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enPaisTipo()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                        });
                    }
                    WslInt.daPaises oDal = new WslInt.daPaises();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsPaises
        private WebReference.FEPaisResponse GetWsPaises()
        {
            WebReference.FEPaisResponse RetVal = new WebReference.FEPaisResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposPaises(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposPaises(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdPtosVenta
        private List<WslInt.enPtoVenta> UpdPtosVenta()
        {
            List<WslInt.enPtoVenta> RetVal = new List<WslInt.enPtoVenta>();
            try
            {
                WebReference.FEPtoVentaResponse RetObj = GetWsPtosVenta();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.PtoVenta item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enPtoVenta()
                        {
                            Nro = item.Nro,
                            FchBaja = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchBaja),
                            Bloqueado = item.Bloqueado,
                            EmisionTipo = item.EmisionTipo
                        });
                    }
                    WslInt.daPtosVenta oDal = new WslInt.daPtosVenta();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsPtosVenta
        private WebReference.FEPtoVentaResponse GetWsPtosVenta()
        {
            WebReference.FEPtoVentaResponse RetVal = new WebReference.FEPtoVentaResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetPtosVenta(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetPtosVenta(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region UpdTributos
        private List<WslInt.enTributoTipo> UpdTributos()
        {
            List<WslInt.enTributoTipo> RetVal = new List<WslInt.enTributoTipo>();
            try
            {
                WebReference.FETributoResponse RetObj = GetWsTributos();
                if (RetObj.ResultGet != null)
                {
                    foreach (WebReference.TributoTipo item in RetObj.ResultGet)
                    {
                        RetVal.Add(new WslInt.enTributoTipo()
                        {
                            Id = item.Id,
                            Desc = item.Desc,
                            FchDesde = WslAfipLogin.BaseHelper.ConvertYYYYMMDDToDateTime(item.FchDesde),
                            FchHasta = WslAfipLogin.BaseHelper.ConvertYYYYMMDDendToDateTime(item.FchHasta)
                        });
                    }
                    WslInt.daTributos oDal = new WslInt.daTributos();
                    oDal.UpdData(RetVal, appUserLog);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }

        #region GetWsTributos
        private WebReference.FETributoResponse GetWsTributos()
        {
            WebReference.FETributoResponse RetVal = new WebReference.FETributoResponse();
            try
            {
                WebReference.FEAuthRequest Auth = SetClient(false);
                try
                {
                    RetVal = ws.FEParamGetTiposTributos(Auth);
                    if (RetVal.Errors != null)
                    {
                        if (!RetVal.Errors[0].Msg.ToLower().Contains("sin resultados"))
                            throw new Exception(RetVal.Errors[0].Msg);
                    }
                }
                catch
                {
                    Auth = SetClient(true);
                    RetVal = ws.FEParamGetTiposTributos(Auth);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #endregion

        #region SerializeObjectToXML
        public static string SerializeObjectToXML(object obj)
        {
            try
            {
                string xmlText;
                Type objectType = obj.GetType();
                XmlSerializer xmlSerializer = new XmlSerializer(objectType);
                System.IO.MemoryStream memoryStream = new MemoryStream();
                using (XmlTextWriter xmlTextWriter =
                    new XmlTextWriter(memoryStream, Encoding.UTF8) { Formatting = System.Xml.Formatting.Indented })
                {
                    xmlSerializer.Serialize(xmlTextWriter, obj);
                    memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
                    xmlText = new UTF8Encoding().GetString(memoryStream.ToArray());
                    memoryStream.Dispose();
                    xmlText = xmlText.Replace("utf-8", "ISO-8859-1");
                    return xmlText;
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.Write(e.ToString());
                return null;
            }
        }
        #endregion
    }
}
