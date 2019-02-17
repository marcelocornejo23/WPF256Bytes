using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security;

namespace Wsl256.AfipHomo
{
    public class afipFe
    {
        public string GetCae(Afip.enFactura Factura, string UserLog)
        {
            string RetVal = "";
            try
            {
                Wsl256.ar.gov.afip.wsfev1homo.FECAERequest FECAERequest = new ar.gov.afip.wsfev1homo.FECAERequest();
                Wsl256.ar.gov.afip.wsfev1homo.FECAECabRequest FECabRequest = new ar.gov.afip.wsfev1homo.FECAECabRequest();
                FECabRequest.CantReg = Factura.Cab.CantReg;
                FECabRequest.CbteTipo = Factura.Cab.CbteTipo;
                FECabRequest.PtoVta = Factura.Cab.PtoVta;
                FECAERequest.FeCabReq = FECabRequest;
                FECAERequest.FeDetReq = new Wsl256.ar.gov.afip.wsfev1homo.FECAEDetRequest[Factura.Det.Count];
                for (int i = 0; i < Factura.Det.Count; i++)
                {
                    Wsl256.ar.gov.afip.wsfev1homo.FECAEDetRequest item = new ar.gov.afip.wsfev1homo.FECAEDetRequest();
                    item.Concepto = Factura.Det[i].Concepto;
                    item.DocTipo = Factura.Det[i].DocTipo;
                    item.DocNro = Factura.Det[i].DocNro;
                    item.CbteDesde = Factura.Det[i].CbteDesde;
                    item.CbteHasta = Factura.Det[i].CbteHasta;
                    item.CbteFch = Helpers.Base.DateToYYYYMMDD(Factura.Det[i].CbteFch);
                    item.ImpTotal = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].ImpTotal, 15, 2);
                    item.ImpTotConc = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].ImpTotConc, 15, 2);
                    item.ImpNeto = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].ImpNeto, 15, 2);
                    item.ImpOpEx = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].ImpOpEx, 15, 2);
                    item.ImpIVA = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].ImpIVA, 15, 2);
                    item.ImpTrib = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].ImpTrib, 15, 2);
                    item.FchServDesde = Helpers.Base.DateToYYYYMMDD(Factura.Det[i].FchServDesde);
                    item.FchServHasta = Helpers.Base.DateToYYYYMMDD(Factura.Det[i].FchServHasta);
                    if (item.Concepto > 1)
                    {
                        item.FchVtoPago = Helpers.Base.DateToYYYYMMDD(Factura.Det[i].FchVtoPago);
                    }
                    item.MonId = Factura.Det[i].MonId;
                    item.MonCotiz = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].MonCotiz, 10, 6);
                    if (Factura.Det[i].CbtesAsoc.Count > 0)
                    {
                        item.CbtesAsoc = new Wsl256.ar.gov.afip.wsfev1homo.CbteAsoc[Factura.Det[i].CbtesAsoc.Count];
                        for (int j = 0; j < Factura.Det[i].CbtesAsoc.Count; j++)
                        {
                            item.CbtesAsoc[j] = new ar.gov.afip.wsfev1homo.CbteAsoc()
                            {
                                Tipo = Factura.Det[i].CbtesAsoc[j].Tipo,
                                PtoVta = Factura.Det[i].CbtesAsoc[j].PtoVta,
                                Nro = Factura.Det[i].CbtesAsoc[j].Nro,
                                Cuit = Factura.Det[i].CbtesAsoc[j].Cuit
                            };
                        }
                    }
                    if (Factura.Det[i].Tributos.Count > 0)
                    {
                        item.Tributos = new Wsl256.ar.gov.afip.wsfev1homo.Tributo[Factura.Det[i].Tributos.Count];
                        for (int j = 0; j < Factura.Det[i].Tributos.Count; j++)
                        {
                            item.Tributos[j] = new Wsl256.ar.gov.afip.wsfev1homo.Tributo()
                            {
                                Id = (short)Factura.Det[i].Tributos[j].Id,
                                Desc = Factura.Det[i].Tributos[j].Desc,
                                BaseImp = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].Tributos[j].BaseImp, 15, 2),
                                Alic = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].Tributos[j].Alic, 5, 2),
                                Importe = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].Tributos[j].Importe, 15, 2)
                            };
                        }
                    }
                    if (Factura.Det[i].Iva.Count > 0)
                    {
                        item.Iva = new Wsl256.ar.gov.afip.wsfev1homo.AlicIva[Factura.Det[i].Iva.Count];
                        for (int j = 0; j < Factura.Det[i].Iva.Count; j++)
                        {
                            short toto = (short)Factura.Det[i].Iva[j].Id;
                            item.Iva[j] = new Wsl256.ar.gov.afip.wsfev1homo.AlicIva()
                            {
                                Id = (short)Factura.Det[i].Iva[j].Id,
                                BaseImp = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].Iva[j].BaseImp, 15, 2),
                                Importe = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].Iva[j].Importe, 15, 2)
                            };
                        }
                    }
                    if (Factura.Det[i].Opcionales.Count > 0)
                    {
                        item.Opcionales = new Wsl256.ar.gov.afip.wsfev1homo.Opcional[Factura.Det[i].Opcionales.Count];
                        for (int j = 0; j < Factura.Det[i].Opcionales.Count; j++)
                        {
                            item.Opcionales[j] = new Wsl256.ar.gov.afip.wsfev1homo.Opcional()
                            {
                                Id = Factura.Det[i].Opcionales[j].Id,
                                Valor = Factura.Det[i].Opcionales[j].Valor
                            };
                        }
                    }
                    if (Factura.Det[i].Compradores.Count > 0)
                    {
                        item.Compradores = new Wsl256.ar.gov.afip.wsfev1homo.Comprador[Factura.Det[i].Compradores.Count];
                        for (int j = 0; j < Factura.Det[i].Compradores.Count; j++)
                        {
                            item.Compradores[j] = new Wsl256.ar.gov.afip.wsfev1homo.Comprador()
                            {
                                DocNro = Factura.Det[i].Compradores[j].DocNro,
                                DocTipo = Factura.Det[i].Compradores[j].DocTipo,
                                Porcentaje = Helpers.Base.ConvertDecimalToDouble(Factura.Det[i].Compradores[j].Porcentaje, 4, 2)
                            };
                        }
                    }
                    FECAERequest.FeDetReq[i] = item;
                }
                RetVal = getCae(FECAERequest, UserLog);
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return RetVal;
        }

        const string DEFAULT_PROXY = null;
        const string DEFAULT_PROXY_USER = null;
        const string DEFAULT_PROXY_PASSWORD = null;
        private string getCae(Wsl256.ar.gov.afip.wsfev1homo.FECAERequest FECAERequest, string UserLog)
        {
            string RetVal = "";
            try
            {
                Afip.enLoginTicket enTA = new Afip.enLoginTicket();
                string strUrlWsaaWsdl = System.Configuration.ConfigurationManager.AppSettings.Get("AfipUrlwsaahomo");
                string strIdServicioNegocio = System.Configuration.ConfigurationManager.AppSettings.Get("AfipServicewsfe");
                string strRutaCertSigner = System.Configuration.ConfigurationManager.AppSettings.Get("AfipCertificatePath");
                SecureString strPasswordSecureString = new SecureString();
                string strProxy = DEFAULT_PROXY;
                string strProxyUser = DEFAULT_PROXY_USER;
                string strProxyPassword = DEFAULT_PROXY_PASSWORD;

                Wsl256.ar.gov.afip.wsfev1homo.Service ws = new ar.gov.afip.wsfev1homo.Service();
                Wsl256.ar.gov.afip.wsfev1homo.DummyResponse dummy = new ar.gov.afip.wsfev1homo.DummyResponse();
                dummy = ws.FEDummy();
                if (String.IsNullOrEmpty(dummy.AppServer))
                {
                    throw new Exception("NO SE PUDO ESTABLECER LA CONEXION CON EL SERVIDOR DE AFIP");
                }
                Wsl256.Helpers.BDAfip oBD = new Wsl256.Helpers.BDAfip();
                enTA = oBD.GetTicket(strIdServicioNegocio, UserLog);
                if (DateTime.Now > enTA.ExpDate)
                {
                    Wsl256.AfipHomo.LoginTicket oBiz = new Wsl256.AfipHomo.LoginTicket();
                    enTA = oBiz.ObtenerLoginTicketResponse(strIdServicioNegocio, strUrlWsaaWsdl,
                        strRutaCertSigner, strPasswordSecureString, strProxy, strProxyUser, strProxyPassword, UserLog);
                }

                Wsl256.ar.gov.afip.wsfev1homo.FEAuthRequest Auth = new Wsl256.ar.gov.afip.wsfev1homo.FEAuthRequest();
                Auth.Cuit = Helpers.Base.ConvertToLong(System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"));
                Auth.Token = enTA.Token;
                Auth.Sign = enTA.Sign;

                Wsl256.ar.gov.afip.wsfev1homo.FECAEResponse objRetVal = new ar.gov.afip.wsfev1homo.FECAEResponse();
                Wsl256.ar.gov.afip.wsfev1homo.FERecuperaLastCbteResponse LastCbte = ws.FECompUltimoAutorizado(Auth, FECAERequest.FeCabReq.PtoVta, FECAERequest.FeCabReq.CbteTipo);
                FECAERequest.FeDetReq[0].CbteDesde = LastCbte.CbteNro + 1;
                FECAERequest.FeDetReq[0].CbteHasta = LastCbte.CbteNro + 1;
                try
                {
                    objRetVal = ws.FECAESolicitar(Auth, FECAERequest);
                }
                catch
                {
                    Wsl256.AfipHomo.LoginTicket oBiz = new Wsl256.AfipHomo.LoginTicket();
                    enTA = oBiz.ObtenerLoginTicketResponse(strIdServicioNegocio, strUrlWsaaWsdl,
                        strRutaCertSigner, strPasswordSecureString, strProxy, strProxyUser, strProxyPassword, UserLog);
                    Auth.Token = enTA.Token;
                    Auth.Sign = enTA.Sign;
                    objRetVal = ws.FECAESolicitar(Auth, FECAERequest);
                }
                RetVal = "CBTE TIPO: " + FECAERequest.FeCabReq.CbteTipo.ToString() + 
                    " PTO.DE.VTA: " + FECAERequest.FeCabReq.PtoVta.ToString() +
                    " CBTE NRO: " + FECAERequest.FeDetReq[0].CbteDesde.ToString()+
                    Environment.NewLine;
                if (objRetVal.Errors != null)
                {
                    for (int i = 0; i < objRetVal.Errors.Length; i++)
                    {
                        RetVal = RetVal + "CODIGO: " + objRetVal.Errors[i].Code + 
                            " MENSAJE: " + objRetVal.Errors[i].Msg + Environment.NewLine;
                    }
                }
                else
                {
                    for (int i = 0; i < objRetVal.FeDetResp.Length; i++)
                    {
                        RetVal= RetVal + "RESULTADO: " + objRetVal.FeDetResp[i].Resultado +
                            " CAE: " + objRetVal.FeDetResp[i].CAE +
                            " CAEVTO: " + objRetVal.FeDetResp[i].CAEFchVto + Environment.NewLine;
                        for (int j = 0; j < objRetVal.FeDetResp[i].Observaciones.Length; j++)
                        {
                            RetVal = RetVal + objRetVal.FeDetResp[i].Observaciones[j].Msg + Environment.NewLine;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
    }
}
