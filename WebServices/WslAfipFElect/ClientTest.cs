using System;
using System.Collections.Generic;
using System.Net;
using System.Security;

namespace WslAfipFElect
{
    public class ClientTest
    {
        #region Constructor
        private WebReferenceTest.Service ws;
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
        public ClientTest(string wsBizService, string wsLogService, string wsLogServiceUrl, string wsCertificatePath, 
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
                ws = new WebReferenceTest.Service();
                WebReferenceTest.DummyResponse dummy = new WebReferenceTest.DummyResponse();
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
        private WebReferenceTest.FEAuthRequest SetClient(bool ReConnect)
        {
            WebReferenceTest.FEAuthRequest Auth = new WebReferenceTest.FEAuthRequest();
            try
            {
                WslAfipLogin.enTicket enTA = new WslAfipLogin.enTicket();
                SecureString strPasswordSecureString = new SecureString();
                WslAfipLogin.daTickets oBD = new WslAfipLogin.daTickets();
                enTA = oBD.GetTickets(this.wsBizService, this.wsTesting, this.appUserLog);
                if (ReConnect || DateTime.Now > enTA.ExpDate)
                {
                    WslAfipLogin.ClientTest oBiz = new WslAfipLogin.ClientTest(this.wsBizService, this.wsLogServiceUrl, this.wsCertificatePath, this.appUserLog);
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
                WebReferenceTest.FECAERequest FECAERequest = new WebReferenceTest.FECAERequest();
                WebReferenceTest.FECAECabRequest FECabRequest = new WebReferenceTest.FECAECabRequest();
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
                FECAERequest.FeDetReq = new WebReferenceTest.FECAEDetRequest[Facturas.Det.Count];
                for (int i = 0; i < Facturas.Det.Count; i++)
                {
                    WebReferenceTest.FECAEDetRequest item = new WebReferenceTest.FECAEDetRequest();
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
                        if ((Facturas.Cab.FCE & Facturas.Cab.Comprobante != "FC"))
                            item.FchVtoPago = null;
                        else
                            item.FchVtoPago = WslAfipLogin.BaseHelper.DateToYYYYMMDD(Facturas.Det[i].FchVtoPago);
                    }
                    item.MonId = Facturas.Det[i].MonId;
                    item.MonCotiz = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].MonCotiz, 10, 6);
                    item.CanMisMonExt = Facturas.Det[i].CanMisMonExt;
                    item.MonCotizSpecified = true;
                    if (Facturas.Det[i].CbtesAsoc.Count > 0)
                    {
                        item.CbtesAsoc = new WebReferenceTest.CbteAsoc[Facturas.Det[i].CbtesAsoc.Count];
                        for (int j = 0; j < Facturas.Det[i].CbtesAsoc.Count; j++)
                        {
                            item.CbtesAsoc[j] = new WebReferenceTest.CbteAsoc()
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
                        item.Tributos = new WebReferenceTest.Tributo[Facturas.Det[i].Tributos.Count];
                        for (int j = 0; j < Facturas.Det[i].Tributos.Count; j++)
                        {
                            item.Tributos[j] = new WebReferenceTest.Tributo()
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
                        item.Iva = new WebReferenceTest.AlicIva[Facturas.Det[i].Iva.Count];
                        for (int j = 0; j < Facturas.Det[i].Iva.Count; j++)
                        {
                            item.Iva[j] = new WebReferenceTest.AlicIva()
                            {
                                Id = (short)Facturas.Det[i].Iva[j].Id,
                                BaseImp = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Iva[j].BaseImp, 15, 2),
                                Importe = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Facturas.Det[i].Iva[j].Importe, 15, 2)
                            };
                        }
                    }
                    if (Facturas.Det[i].Opcionales.Count > 0)
                    {
                        item.Opcionales = new WebReferenceTest.Opcional[Facturas.Det[i].Opcionales.Count];
                        for (int j = 0; j < Facturas.Det[i].Opcionales.Count; j++)
                        {
                            item.Opcionales[j] = new WebReferenceTest.Opcional()
                            {
                                Id = Facturas.Det[i].Opcionales[j].Id,
                                Valor = Facturas.Det[i].Opcionales[j].Valor
                            };
                        }
                    }
                    if (Facturas.Det[i].Compradores.Count > 0)
                    {
                        item.Compradores = new WebReferenceTest.Comprador[Facturas.Det[i].Compradores.Count];
                        for (int j = 0; j < Facturas.Det[i].Compradores.Count; j++)
                        {
                            item.Compradores[j] = new WebReferenceTest.Comprador()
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
        private void GetWsCae(WebReferenceTest.FECAERequest FECAERequest, enRespuestaCAE RetVal)
        {
            try
            {
                WebReferenceTest.FEAuthRequest Auth = SetClient(false);
                WebReferenceTest.FECAEResponse objRetVal = new WebReferenceTest.FECAEResponse();
                WebReferenceTest.FERecuperaLastCbteResponse LastCbte = ws.FECompUltimoAutorizado(Auth, FECAERequest.FeCabReq.PtoVta, FECAERequest.FeCabReq.CbteTipo);
                FECAERequest.FeDetReq[0].CbteDesde = LastCbte.CbteNro + 1;
                FECAERequest.FeDetReq[0].CbteHasta = LastCbte.CbteNro + 1;
                try
                {
                    objRetVal = ws.FECAESolicitar(Auth, FECAERequest);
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
        //WebReferenceTest.FECompConsultaReq FeCompConsReq = new WebReferenceTest.FECompConsultaReq();
        //FeCompConsReq.CbteNro = 1;
        //        FeCompConsReq.CbteTipo = 8;
        //        FeCompConsReq.PtoVta = 3;
        //        GetWsConsultarCae(FeCompConsReq);
        private string GetWsConsultarCae(WebReferenceTest.FECompConsultaReq FeCompConsReq)
        {
            string RetVal = "";
            try
            {
                WebReferenceTest.FEAuthRequest Auth = SetClient(false);
                WebReferenceTest.FECompConsultaResponse objRetVal = ws.FECompConsultar(Auth, FeCompConsReq);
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
    }
}