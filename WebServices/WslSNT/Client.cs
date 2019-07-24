using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security.Tokens;
using System.Net;
using Microsoft.Web.Services3.Security.Tokens;
using System.Net.Security;

namespace WslSNT
{
    public class Client
    {
        #region Constructor
        private WebReference.IWebService ws;
        private string WsUrl = "";
        private string WsUser = "";
        private string WsPass = "";
        private string User = "";
        private string Pass = "";
        public Client(string WsUrl, string WsUser, string WsPass, string User, string Pass)
        {
            try
            {
                this.WsUrl = WsUrl;
                this.WsUser = WsUser;
                this.WsPass = WsPass;
                this.User = User;
                this.Pass = Pass;
                SetClient();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region SetClient
        private void SetClient()
        {
            ws = new WebReference.IWebService();
            ws.Url = this.WsUrl;
            UsernameToken token = new UsernameToken(this.WsUser, this.WsPass, PasswordOption.SendPlainText);
            //ws.SetClientCredential<UsernameToken>(token);
            //ws.SetPolicy(new Helpers.UsernameTokenPolicy());
            ServicePointManager.ServerCertificateValidationCallback += new RemoteCertificateValidationCallback(ValidateServerCertificate);
        }
        private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
        #endregion

        #region CancelTransac
        public string CancelTransac(long idTransaccion)
        {
            //wsSNT.Client client = new wsSNT.Client(
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
            //    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
            //MessageBox.Show(client.CancelTransac(idTransaccion));

            string RetVal = "";
            try
            {
                WebReference.webServiceResult Result = ws.sendCancelacTransacc(idTransaccion, true, this.User, this.Pass);
                string strRespuesta = Result.errores != null ? Result.errores[0]._d_error : "Transaccion Aprobada Nº: " + Result.codigoTransaccion.ToString();
                RetVal = "ME CONECTE RE BIEN AL SISTEMA NACIONAL DE TRAZABILIDAD" + Environment.NewLine + Environment.NewLine +
                    "WEBREFERENCE" + Environment.NewLine + Environment.NewLine + strRespuesta;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
