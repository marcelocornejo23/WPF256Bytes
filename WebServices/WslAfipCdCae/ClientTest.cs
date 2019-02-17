using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security;

namespace WslAfipCdCae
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
                ws = new WebReferenceTest.Service();
                WebReferenceTest.DummyResponse dummy = new WebReferenceTest.DummyResponse();
                dummy = ws.ComprobanteDummy();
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
        private WebReferenceTest.CmpAuthRequest SetClient(bool ReConnect)
        {
            WebReferenceTest.CmpAuthRequest Auth = new WebReferenceTest.CmpAuthRequest();

            try
            {
                WslAfipLogin.enTicket enTA = new WslAfipLogin.enTicket();
                SecureString strPasswordSecureString = new SecureString();
                WslAfipLogin.daTickets oBD = new WslAfipLogin.daTickets();
                enTA = oBD.GetTickets(this.wsBizService, this.wsTesting, this.appUserLog);
                if (ReConnect || DateTime.Now > enTA.ExpDate)
                {
                    WslAfipLogin.ClientTest oBiz = new WslAfipLogin.ClientTest(this.wsBizService, this.wsLogServiceUrl, this.wsCertificatePath, this.appUserLog);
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
        public string GetCae(string Cuit, string Fecha, string CuitCliente, string DocL, string Doc, int DocPto, long DocNum, decimal Amount, string Cae)
        {
            string RetVal = "";
            try
            {
                WebReferenceTest.CmpDatos CmpReq = new WebReferenceTest.CmpDatos();
                CmpReq.CuitEmisor = WslAfipLogin.BaseHelper.ConvertToLong(Cuit);
                CmpReq.PtoVta = DocPto;
                CmpReq.CbteNro = DocNum;
                CmpReq.CbteFch = Fecha;
                CmpReq.ImpTotal = WslAfipLogin.BaseHelper.ConvertDecimalToDouble(Amount, 15, 2);
                CmpReq.CodAutorizacion = Cae;
                CmpReq.DocNroReceptor = CuitCliente;

                WebReferenceTest.CmpResponse objRetVal = new WebReferenceTest.CmpResponse();
                WebReferenceTest.FacModTipoResponse objModTipo = new WebReferenceTest.FacModTipoResponse();
                WebReferenceTest.CbteTipoResponse objCbteTipo = new WebReferenceTest.CbteTipoResponse();
                WebReferenceTest.DocTipoResponse objDocTipo = new WebReferenceTest.DocTipoResponse();
                try
                {
                    WebReferenceTest.CmpAuthRequest Auth = SetClient(false);
                    objModTipo = ws.ComprobantesModalidadConsultar(Auth);
                    CmpReq.CbteModo = objModTipo.ResultGet[0].Cod;
                    objCbteTipo = ws.ComprobantesTipoConsultar(Auth);
                    CmpReq.CbteTipo = GetCbteTipo(DocL, Doc);
                    objDocTipo = ws.DocumentosTipoConsultar(Auth);
                    CmpReq.DocTipoReceptor = objDocTipo.ResultGet[0].Id;
                    objRetVal = ws.ComprobanteConstatar(Auth, CmpReq);
                }
                catch
                {
                    WebReferenceTest.CmpAuthRequest Auth = SetClient(true);
                    objModTipo = ws.ComprobantesModalidadConsultar(Auth);
                    CmpReq.CbteModo = objModTipo.ResultGet[0].Cod;
                    objCbteTipo = ws.ComprobantesTipoConsultar(Auth);
                    CmpReq.CbteTipo = GetCbteTipo(DocL, Doc);
                    objDocTipo = ws.DocumentosTipoConsultar(Auth);
                    CmpReq.DocTipoReceptor = objDocTipo.ResultGet[0].Id;
                    objRetVal = ws.ComprobanteConstatar(Auth, CmpReq);
                }
                if (objRetVal.Errors != null)
                    RetVal = objRetVal.Errors[0].Msg.ToString();
                else
                {
                    RetVal = objRetVal.Resultado;
                    if (objRetVal.Observaciones != null)
                    {
                        RetVal = RetVal == "R" ? "RECHAZADO" : RetVal + Environment.NewLine + Environment.NewLine +
                            objRetVal.Observaciones[0].Msg.ToString().Trim();
                    }
                    if (RetVal == "A")
                    {
                        RetVal = "APROBADO POR AFIP" + Environment.NewLine + Environment.NewLine +
                            "Fecha: " + objRetVal.CmpResp.CbteFch + " PtoVta: " + objRetVal.CmpResp.PtoVta +
                            " Numero: " + objRetVal.CmpResp.CbteNro + Environment.NewLine +
                            "Codigo de Autorizacion: " + objRetVal.CmpResp.CodAutorizacion + Environment.NewLine +
                            "Cuit Emisor: " + objRetVal.CmpResp.CuitEmisor + " Importe: " + objRetVal.CmpResp.ImpTotal;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return RetVal;
        }
        #endregion

        #region GetCbteTipo
        private int GetCbteTipo(string ComprobanteLetra, string Comprobante)
        {
            int RetVal = 0;
            switch (ComprobanteLetra)
            {
                case "A":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = 1;
                            break;
                        case "ND":
                            RetVal = 2;
                            break;
                        case "NC":
                            RetVal = 3;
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
                            RetVal = 6;
                            break;
                        case "ND":
                            RetVal = 7;
                            break;
                        case "NC":
                            RetVal = 8;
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
                            RetVal = 11;
                            break;
                        case "ND":
                            RetVal = 12;
                            break;
                        case "NC":
                            RetVal = 13;
                            break;
                        case "RE":
                            RetVal = 15;
                            break;
                    }
                    break;
            }
            return RetVal;
        }
        #endregion
    }
}